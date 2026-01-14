// Sobieszuk Adam - 2026

using System.Collections;
using UnityEngine;

public class DarkKnightController : Entity 
{
    [Header("Configuration Dark Knight")]
    public Animator animator;
    public SpriteRenderer spriteRenderer;
    public Rigidbody2D rb;

    // Changement : On garde une référence au Script Player, pas juste au Transform
    [SerializeField] private Player player;

    [Header("Apparence")]
    public float spriteScale = 6.0f; 

    [Header("Configuration Arène (Spawn Zones)")]
    public float arenaMinX = -8f;
    public float arenaMaxX = 8f;
    public float arenaMinY = -4f;
    public float arenaMaxY = 4f;

    [Header("Stats & Mouvement")]
    public float attackRange = 2.0f;
    public float detectionRange = 10f;
    public int dammage = 15;

    [Header("Phase 2 : Bouclier & Transparence")]
    public GameObject shieldVfxObject; 
    
    // --- REGLAGE VISUEL SHIELD & OPACITÉ ---
    public int shieldSortingOffset = 1;      // 1 = DEVANT le boss
    [Range(0f, 1f)]
    public float shieldModeOpacity = 0.5f;   // 0.5 = 50% transparent quand bouclier actif
    // ---------------------------------------

    public Vector2 shieldDurationRange = new Vector2(3f, 6f); 
    public Vector2 shieldCooldownRange = new Vector2(5f, 10f); 
    public float phaseTwoSpeedMulti = 1.3f; 
    public float phaseTwoAnimSpeed = 1.2f;  

    [Header("Attaques Spéciales")]
    public GameObject electricZonePrefab; 
    public float electricAttackCooldown = 8.0f;

    [Header("Transition Phase 2 (Orage)")]
    public int transitionLightningCount = 12; 
    public float transitionSpawnRate = 0.15f; 

    [Header("Effets Visuels (Hit & Death)")]
    public Color hitFlashColor = Color.red; 
    public float fadeOutDuration = 1.5f;    

    // États Internes
    private bool isPhaseTwo = false;
    private bool isShieldActive = false;      
    private bool isInvincibleAnimation = false; 
    private bool isDead = false;
    private bool isAttacking = false;
    private bool isInTransition = false;      
    
    private float lastAttackTime;
    private Coroutine shieldRoutine;
    private Coroutine flashCoroutine;
    private Color defaultColor;

    [Header("TP")]
    public GameObject tp_object; 

    protected void Start() 
    {
        base.Start(); 
        
        if (!animator) animator = GetComponent<Animator>();
        if (!rb) rb = GetComponent<Rigidbody2D>();
        
        // On sauvegarde la couleur initiale
        if (spriteRenderer) defaultColor = spriteRenderer.color;
        
        if(rb) {
            rb.gravityScale = 0f; 
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }

        // --- CONFIGURATION VISUELLE DU SHIELD ---
        if (shieldVfxObject) 
        {
            shieldVfxObject.SetActive(false); 
            shieldVfxObject.transform.localPosition = Vector3.zero; // Collé au boss

            Renderer[] allRenderers = shieldVfxObject.GetComponentsInChildren<Renderer>();

            if (spriteRenderer != null)
            {
                foreach(Renderer r in allRenderers)
                {
                    r.sortingLayerName = spriteRenderer.sortingLayerName;
                    // Offset positif (+1) pour s'afficher DEVANT le boss
                    r.sortingOrder = spriteRenderer.sortingOrder + shieldSortingOffset;
                }
            }
        }
        // ---------------------------------------

        transform.localScale = new Vector3(spriteScale, spriteScale, 1);

        // RECHERCHE INITIALE DU PLAYER
        FindPlayerReference();
    }

    public override void Update() 
    {
        if (isDead || isInTransition) return; 

        // SECURITE : Recherche continue du joueur
        if (player == null) {
            FindPlayerReference();
            if (player == null) return;
        }

        float dist = Vector2.Distance(transform.position, player.transform.position);

        // 1. Gestion du Regard
        if (!isAttacking)
        {
            float direction = (player.transform.position.x > transform.position.x) ? 1f : -1f;
            transform.localScale = new Vector3(direction * spriteScale, spriteScale, 1);
        }

        // 2. IA de Combat
        if (!isAttacking)
        {
            if (Time.time >= lastAttackTime + 2.0f && dist <= attackRange)
            {
                StartCoroutine(PerformMeleeAttack());
            }
            else if (Time.time >= lastAttackTime + electricAttackCooldown && dist < detectionRange)
            {
                StartCoroutine(PerformElectricZoneAttack());
            }
            else if (dist > attackRange)
            {
                // Mouvement vers le joueur
                Vector2 target = player.transform.position;
                
                // CORRECTION PHYSIQUE : Il faut normaliser le vecteur direction
                // Sinon le boss va super vite quand il est loin
                Vector2 dir = (target - (Vector2)rb.position).normalized;
                
                rb.linearVelocity = dir * speed;
                animator.Play("Run");
            }
            else
            {
                rb.linearVelocity = Vector2.zero;
                animator.Play("Idle");
            }
        }
    }

    // Fonction utilitaire pour trouver le joueur
    void FindPlayerReference() {
        GameObject playerGO = GameObject.FindGameObjectWithTag("Player");
        if (playerGO != null) {
            player = playerGO.GetComponent<Player>();
        }
    }

    // ===================================================================================
    // OUTIL DE TRANSPARENCE
    // ===================================================================================
    
    // Fonction pour changer l'opacité du boss proprement
    void SetBossAlpha(float alpha)
    {
        if (spriteRenderer)
        {
            Color tempColor = spriteRenderer.color;
            tempColor.a = alpha;
            spriteRenderer.color = tempColor;
        }
    }

    // ===================================================================================
    // DÉGÂTS & PHASE 2
    // ===================================================================================

    public override void dealDammage(int damage) 
    {
        if (isDead) return;
        
        // Si invincible, pas de dégâts et PAS de flash rouge (car déjà transparent/bleu)
        if (isShieldActive || isInvincibleAnimation || isInTransition) return; 

        base.dealDammage(damage); 

        // Flash rouge seulement si touchable
        if (spriteRenderer && gameObject.activeInHierarchy && pv > 0) {
            if (flashCoroutine != null) StopCoroutine(flashCoroutine);
            flashCoroutine = StartCoroutine(HitFlashRoutine());
        }

        if (!isPhaseTwo && pv <= pv_max * 0.5f) StartCoroutine(PhaseTwoTransitionSequence());
        if (pv <= 0 && !isDead) Die();
    }

    IEnumerator HitFlashRoutine() {
        // Attention : on remet l'alpha à 1 temporairement pour le flash rouge
        spriteRenderer.color = hitFlashColor; 
        yield return new WaitForSeconds(0.1f); 
        spriteRenderer.color = defaultColor;   
    }

    // --- TRANSITION P2 AVEC TRANSPARENCE ---
    IEnumerator PhaseTwoTransitionSequence() {
        isPhaseTwo = true;
        isInTransition = true; 
        isAttacking = false;
        rb.linearVelocity = Vector2.zero; 
        
        animator.Play("Idle_Shield");
        
        // ACTIVE SHIELD + TRANSPARENCE
        if (shieldVfxObject) shieldVfxObject.SetActive(true);
        SetBossAlpha(shieldModeOpacity); // Boss devient transparent
        isShieldActive = true; 

        for (int i = 0; i < transitionLightningCount; i++) {
            SpawnZoneRandomlyInArena();
            yield return new WaitForSeconds(transitionSpawnRate);
        }
        yield return new WaitForSeconds(0.5f); 

        speed *= phaseTwoSpeedMulti;
        animator.speed = phaseTwoAnimSpeed;

        // DESACTIVE SHIELD + RETOUR OPACITÉ
        if (shieldVfxObject) shieldVfxObject.SetActive(false);
        SetBossAlpha(1.0f); // Retour à la normale
        isShieldActive = false;
        
        isInTransition = false;
        animator.Play("Idle");

        if (shieldRoutine == null) shieldRoutine = StartCoroutine(RandomShieldRoutine());
    }

    // --- RANDOM SHIELD AVEC TRANSPARENCE ---
    IEnumerator RandomShieldRoutine() {
        while (!isDead) {
            float waitTime = Random.Range(shieldCooldownRange.x, shieldCooldownRange.y);
            yield return new WaitForSeconds(waitTime);
            if(isDead) break;
            
            // ON
            isShieldActive = true;
            if (shieldVfxObject) shieldVfxObject.SetActive(true);
            SetBossAlpha(shieldModeOpacity); // Transparent

            float activeDuration = Random.Range(shieldDurationRange.x, shieldDurationRange.y);
            yield return new WaitForSeconds(activeDuration);
            
            // OFF
            isShieldActive = false;
            if (shieldVfxObject) shieldVfxObject.SetActive(false);
            SetBossAlpha(1.0f); // Opaque
        }
    }

    // ===================================================================================
    // ATTAQUES
    // ===================================================================================

    IEnumerator PerformMeleeAttack() {
        isAttacking = true;
        
        // APPLICATION DES DEGATS SECURISEE
        if (player != null) {
            player.dealDammage(dammage);
        }

        lastAttackTime = Time.time;
        rb.linearVelocity = Vector2.zero; 
        string animName = (Random.value > 0.5f) ? "Attack1" : "Attack2";
        animator.Play(animName);
        yield return new WaitForSeconds(0.8f / animator.speed); 
        isAttacking = false;
    }

    public override void death()
    {
        DeathSequenceWithFade();
    }

    // --- ATTAQUE ELECTRIQUE AVEC TRANSPARENCE ---
    IEnumerator PerformElectricZoneAttack() {
        isAttacking = true;
        lastAttackTime = Time.time; 
        rb.linearVelocity = Vector2.zero;
        
        isInvincibleAnimation = true; 
        animator.Play("Idle_Shield");
        
        // ON
        if (shieldVfxObject) shieldVfxObject.SetActive(true);
        SetBossAlpha(shieldModeOpacity); // Transparent
        isShieldActive = true; 

        for (int i = 0; i < transitionLightningCount; i++) {
            SpawnZoneRandomlyInArena();
            yield return new WaitForSeconds(transitionSpawnRate);
        }
        
        yield return new WaitForSeconds(0.5f);
        
        // OFF
        if (shieldVfxObject) shieldVfxObject.SetActive(false);
        SetBossAlpha(1.0f); // Opaque
        isShieldActive = false;
        isInvincibleAnimation = false;
        
        isAttacking = false;
    }

    // ===================================================================================
    // OUTILS & MORT
    // ===================================================================================

    void SpawnZoneRandomlyInArena() {
        if (electricZonePrefab == null) return;
        float randomX = Random.Range(arenaMinX, arenaMaxX);
        float randomY = Random.Range(arenaMinY, arenaMaxY);
        Instantiate(electricZonePrefab, new Vector3(randomX, randomY, 0), Quaternion.identity);
    }

    void Die() {
        isDead = true;
        rb.linearVelocity = Vector2.zero;
        if (shieldVfxObject) shieldVfxObject.SetActive(false);
        
        // Reset visuel avant de mourir
        SetBossAlpha(1.0f); 
        if(flashCoroutine != null) StopCoroutine(flashCoroutine);
        
        StartCoroutine(DeathSequenceWithFade());
    }

    IEnumerator DeathSequenceWithFade() {
        animator.Play("Death");
        yield return new WaitForSeconds(1.0f);
        float elapsed = 0f;
        Color startColor = spriteRenderer.color;
        
        while (elapsed < fadeOutDuration) {
            elapsed += Time.deltaTime;
            float newAlpha = Mathf.Lerp(1f, 0f, elapsed / fadeOutDuration);
            spriteRenderer.color = new Color(startColor.r, startColor.g, startColor.b, newAlpha);
            yield return null; 
        }
        if(GetComponent<LootBag>()) GetComponent<LootBag>().InstantiateLoot(transform.position);
        tp_object.SetActive(true);
        Destroy(gameObject);
    }

    void OnDrawGizmosSelected() {
        Gizmos.color = Color.green;
        Vector3 center = new Vector3((arenaMinX + arenaMaxX) / 2, (arenaMinY + arenaMaxY) / 2, 0);
        Vector3 size = new Vector3(Mathf.Abs(arenaMaxX - arenaMinX), Mathf.Abs(arenaMaxY - arenaMinY), 1);
        Gizmos.DrawWireCube(center, size);
    }
}