using System.Collections;
using UnityEngine;

public class GhoulBoss : Entity 
{
    [Header("Configuration Ghoul")]
    public Animator animator;
    public Transform player;
    public SpriteRenderer spriteRenderer;
    public Rigidbody2D rb;

    [Header("Configuration Arène (Spawn Zones)")]
    public float arenaMinX = -8f;
    public float arenaMaxX = 8f;
    public float arenaMinY = -4f;
    public float arenaMaxY = 4f;

    [Header("Stats & Mouvement")]
    public float attackRange = 2.5f;
    public float attackCooldown = 2.0f;
    
    [Header("Phase 1")]
    public float speedP1 = 2f;
    public float spellCooldownP1 = 5f;

    [Header("Phase 2")]
    public float speedP2 = 4.5f;
    public float spellCooldownP2 = 3f;
    public int multiSpellCount = 6;
    public float phaseTwoSpeedMulti = 1.5f; // Multiplicateur de vitesse en P2

    [Header("Attaques Spéciales")]
    public GameObject spellPrefab; // Le prefab du sort

    [Header("Effets Visuels (Hit & Death)")]
    public Color hitFlashColor = Color.red; 
    public float fadeOutDuration = 1.5f;    

    // États Internes
    private bool isPhaseTwo = false;
    private bool isInvincible = false; // Durant la transition
    private bool isDead = false;
    private bool isAttacking = false; // Bloque le mouvement si vrai
    
    private float lastAttackTime;
    private float lastSpellTime;
    private Vector2 wanderTarget; // Pour la P2
    private Coroutine flashCoroutine;
    private Color defaultColor;

    protected void Start() 
    {
        base.Start(); 
        
        if (!animator) animator = GetComponent<Animator>();
        if (!rb) rb = GetComponent<Rigidbody2D>();
        if (!spriteRenderer) spriteRenderer = GetComponent<SpriteRenderer>();
        
        // Sauvegarde couleur
        if (spriteRenderer) defaultColor = spriteRenderer.color;
        
        if(rb) {
            rb.gravityScale = 0f; 
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }

        transform.localScale = new Vector3(8, 8, 1);
        PickNewWanderTarget();
    }

    public override void Update() 
    {
        if (isDead) return; 
        // Note: isInvincible sert ici de "isInTransition" aussi
        if (isInvincible) return; 
        if (player == null) return;

        float dist = Vector2.Distance(transform.position, player.position);

        // 1. Gestion du Regard (Flip X)
        if (!isAttacking)
        {
            float direction = (player.position.x > transform.position.x) ? 1f : -1f;
            // On inverse le scale X selon la direction (ou spriteRenderer.flipX selon tes prefs)
            if (player.position.x > transform.position.x) spriteRenderer.flipX = false;
            else spriteRenderer.flipX = true;
        }

        // 2. IA de Combat
        float currentSpeed = isPhaseTwo ? speedP2 : speedP1;
        float currentSpellCD = isPhaseTwo ? spellCooldownP2 : spellCooldownP1;

        if (!isAttacking)
        {
            // A. Attaque Mêlée
            if (dist <= attackRange && Time.time >= lastAttackTime + attackCooldown)
            {
                StartCoroutine(PerformMeleeAttack());
            }
            // B. Attaque Spell (Cast)
            else if (Time.time >= lastSpellTime + currentSpellCD)
            {
                StartCoroutine(PerformCastAttack());
            }
            // C. Mouvement
            else
            {
                animator.SetBool("Walk", true);

                if (!isPhaseTwo)
                {
                    // Phase 1 : Chasing simple
                    MoveTowards(player.position, currentSpeed);
                }
                else
                {
                    // Phase 2 : Mouvement libre + Charge si proche
                    if (dist < 5f) 
                    {
                        MoveTowards(player.position, currentSpeed);
                    }
                    else
                    {
                        MoveTowards(wanderTarget, currentSpeed);
                        if (Vector2.Distance(transform.position, wanderTarget) < 0.5f)
                        {
                            PickNewWanderTarget();
                        }
                    }
                }
            }
        }
    }

    // ===================================================================================
    // DÉGÂTS & PHASE 2
    // ===================================================================================

    public override void dealDammage(int damage) 
    {
        if (isDead || isInvincible) return;
        
        base.dealDammage(damage); 

        // Flash rouge
        if (spriteRenderer && gameObject.activeInHierarchy && pv > 0) {
            if (flashCoroutine != null) StopCoroutine(flashCoroutine);
            flashCoroutine = StartCoroutine(HitFlashRoutine());
        }

        // Trigger Phase 2 (50% HP)
        if (!isPhaseTwo && pv <= pv_max * 0.5f) 
        {
            StartCoroutine(PhaseTwoTransitionSequence());
        }

        if (pv <= 0 && !isDead) Die();
    }

    IEnumerator HitFlashRoutine() {
        spriteRenderer.color = hitFlashColor; 
        yield return new WaitForSeconds(0.1f); 
        spriteRenderer.color = defaultColor;   
    }

    IEnumerator PhaseTwoTransitionSequence() {
        Debug.Log("BOSS: TRANSITION PHASE 2");
        isPhaseTwo = true;
        isInvincible = true; // Devient invincible
        isAttacking = false; // Reset attack state
        rb.linearVelocity = Vector2.zero; 
        
        animator.SetBool("Walk", false);
        animator.Play("Cast"); // Animation de rage/transformation

        // Pluie de sorts décorative durant la transition
        for (int i = 0; i < 10; i++) {
            SpawnSpellRandomly();
            yield return new WaitForSeconds(0.15f);
        }
        
        yield return new WaitForSeconds(1.0f); 

        // Fin transition
        isInvincible = false;
        // On booste un peu la vitesse si voulu, ou géré par les variables speedP2
    }

    // ===================================================================================
    // ATTAQUES (COROUTINES)
    // ===================================================================================

    IEnumerator PerformMeleeAttack() {
        isAttacking = true;
        rb.linearVelocity = Vector2.zero; 
        animator.SetBool("Walk", false);
        animator.Play("Attack"); // Assure-toi que le nom est exact dans l'Animator
        
        // On attend la fin de l'anim (ou on laisse l'Animation Event gérer les dégâts)
        // Ici je mets un délai de sécurité pour débloquer l'état "isAttacking"
        yield return new WaitForSeconds(1.0f); 
        
        lastAttackTime = Time.time;
        isAttacking = false;
    }

    IEnumerator PerformCastAttack() {
        isAttacking = true;
        rb.linearVelocity = Vector2.zero;
        animator.SetBool("Walk", false);
        animator.Play("Cast");
        
        // Le spawn du sort se fera via l'Animation Event "AE_SpawnSpell"
        // Délai de sécurité
        yield return new WaitForSeconds(1.0f);

        lastSpellTime = Time.time;
        isAttacking = false;
    }

    // ===================================================================================
    // ANIMATION EVENTS (Requis pour la synchro)
    // ===================================================================================

    // À mettre sur l'animation "Cast" à la frame précise du lancer
    public void AE_SpawnSpell()
    {
        if (!isPhaseTwo)
        {
            // P1 : Spawn exactement sur le joueur
            Instantiate(spellPrefab, player.position, Quaternion.identity);
        }
        else
        {
            // P2 : Multiples spells aléatoires
            for (int i = 0; i < multiSpellCount; i++)
            {
                SpawnSpellRandomly();
            }
        }
    }

    // À mettre sur l'animation "Attack" au moment de l'impact (Optionnel si tu veux être précis)
    public void AE_MeleeHit()
    {
        if(Vector2.Distance(transform.position, player.position) <= attackRange)
        {
            // Applique les dégâts au joueur (si le joueur a une classe Entity)
            if(player.GetComponent<Entity>())
                 player.GetComponent<Entity>().dealDammage(15);
        }
    }

    // À mettre à la fin de l'animation "Death"
    public void AE_EndDeath()
    {
        StartCoroutine(DeathFadeOut());
    }

    // ===================================================================================
    // OUTILS & MORT
    // ===================================================================================

    void MoveTowards(Vector2 target, float spd)
    {
        Vector2 dir = (target - (Vector2)transform.position).normalized;
        rb.linearVelocity = dir * spd;
    }

    void PickNewWanderTarget()
    {
        float x = Random.Range(arenaMinX, arenaMaxX);
        float y = Random.Range(arenaMinY, arenaMaxY);
        wanderTarget = new Vector2(x, y);
    }

    void SpawnSpellRandomly()
    {
        float x = Random.Range(arenaMinX, arenaMaxX);
        float y = Random.Range(arenaMinY, arenaMaxY);
        Instantiate(spellPrefab, new Vector3(x, y, 0), Quaternion.identity);
    }

    void Die() {
        isDead = true;
        rb.linearVelocity = Vector2.zero;
        GetComponent<Collider2D>().enabled = false; // Désactive les collisions
        if(flashCoroutine != null) StopCoroutine(flashCoroutine);
        spriteRenderer.color = defaultColor; // Reset couleur

        animator.Play("Death");
        // Le fade out sera lancé par l'event AE_EndDeath, ou par sécurité ici :
        // StartCoroutine(DeathFadeOut()); 
    }

    IEnumerator DeathFadeOut() {
        // Optionnel : attendre un peu avant de fade
        // yield return new WaitForSeconds(0.5f);

        float elapsed = 0f;
        Color startColor = spriteRenderer.color;
        
        while (elapsed < fadeOutDuration) {
            elapsed += Time.deltaTime;
            float newAlpha = Mathf.Lerp(1f, 0f, elapsed / fadeOutDuration);
            spriteRenderer.color = new Color(startColor.r, startColor.g, startColor.b, newAlpha);
            yield return null; 
        }

        // LootBag comme sur le Dark Knight
        if(GetComponent<LootBag>()) GetComponent<LootBag>().InstantiateLoot(transform.position);
        
        Destroy(gameObject);
    }

    void OnDrawGizmosSelected() {
        Gizmos.color = Color.magenta; // Couleur différente du Dark Knight
        Vector3 center = new Vector3((arenaMinX + arenaMaxX) / 2, (arenaMinY + arenaMaxY) / 2, 0);
        Vector3 size = new Vector3(Mathf.Abs(arenaMaxX - arenaMinX), Mathf.Abs(arenaMaxY - arenaMinY), 1);
        Gizmos.DrawWireCube(center, size);
        
        // Range d'attaque
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}