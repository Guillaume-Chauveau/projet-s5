// Sobieszuk Adam - 2026

using System.Collections;
using UnityEngine;

public class GhoulBoss : Entity 
{
    [Header("Configuration Ghoul")]
    public Animator animator;
    public SpriteRenderer spriteRenderer;
    public Rigidbody2D rb;
    
    // Changement : On garde une référence au Script Player, pas juste au Transform
    [SerializeField] private Player player;

    [Header("Configuration Arène")]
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
    
    [Header("Attaques Spéciales")]
    public GameObject spellPrefab;

    [Header("Effets Visuels")]
    public Color hitFlashColor = Color.red; 
    public float fadeOutDuration = 1.5f;    

    // États Internes
    private bool isPhaseTwo = false;
    private bool isInvincible = false;
    private bool isDead = false;
    private bool isAttacking = false; // Bloque les mouvements pendant une attaque
    
    private float lastAttackTime;
    private float lastSpellTime;
    private Vector2 wanderTarget;
    private Coroutine flashCoroutine;
    private Color defaultColor;

    // Gestion Animation via Play()
    private string currentAnimState;
    const string ANIM_IDLE = "Idle";
    const string ANIM_WALK = "Walk";
    const string ANIM_ATTACK = "Attack";
    const string ANIM_CAST = "Cast";
    const string ANIM_DEATH = "Death";

    [Header("TP")]
    public GameObject tp_object; 


    protected void Start() 
    {
        base.Start(); 
        
        // Initialisation des composants si non assignés
        if (!animator) animator = GetComponent<Animator>();
        if (!rb) rb = GetComponent<Rigidbody2D>();
        if (!spriteRenderer) spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer) defaultColor = spriteRenderer.color;
        
        if(rb) {
            rb.gravityScale = 0f; 
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }

        // Note : J'utilise ici un scale fixe de 8 comme dans ton code précédent, 
        // mais tu pourrais vouloir utiliser une variable publique.
        transform.localScale = new Vector3(8, 8, 1);
        
        PickNewWanderTarget();

        // RECHERCHE INITIALE DU PLAYER
        FindPlayerReference();
    }

    public override void Update() 
    {
        // Sécurités
        if (isDead) {
            rb.linearVelocity = Vector2.zero;
            return; 
        }

        // Si on est invincible (transition) ou en train d'attaquer, on ne bouge pas
        if (isInvincible || isAttacking) {
            rb.linearVelocity = Vector2.zero;
            return; 
        }

        // SECURITE : Recherche continue du joueur
        if (player == null) {
            FindPlayerReference();
            if (player == null) return;
        }

        // --- IA & LOGIQUE ---
        float dist = Vector2.Distance(transform.position, player.transform.position);
        float currentSpeed = isPhaseTwo ? speedP2 : speedP1;
        float currentSpellCD = isPhaseTwo ? spellCooldownP2 : spellCooldownP1;

        // 1. Attaque Mêlée
        if (dist <= attackRange && Time.time >= lastAttackTime + attackCooldown)
        {
            StartCoroutine(PerformMeleeAttack());
        }
        // 2. Attaque Spell (Cast)
        else if (Time.time >= lastSpellTime + currentSpellCD)
        {
            StartCoroutine(PerformCastAttack());
        }
        // 3. Mouvement
        else
        {
            if (!isPhaseTwo)
            {
                // Phase 1 : Chasing (Suit le joueur)
                MoveTowards(player.transform.position, currentSpeed);
            }
            else
            {
                // Phase 2 : Mouvement libre + Charge si proche
                if (dist < 5f) 
                    MoveTowards(player.transform.position, currentSpeed);
                else
                {
                    MoveTowards(wanderTarget, currentSpeed);
                    if (Vector2.Distance(transform.position, wanderTarget) < 0.5f)
                        PickNewWanderTarget();
                }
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
    // GESTION ANIMATION (PLAY)
    // ===================================================================================

    void ChangeAnimationState(string newState)
    {
        // Si l'animation est déjà en cours, on ne fait rien (évite le reset/stuttering)
        if (currentAnimState == newState) return;

        // Joue l'animation
        animator.Play(newState);

        // Met à jour l'état courant
        currentAnimState = newState;
    }

    // ===================================================================================
    // MOUVEMENTS & FLIP (CORRIGÉ)
    // ===================================================================================

    void MoveTowards(Vector2 target, float spd)
    {
        Vector2 dir = (target - (Vector2)transform.position).normalized;
        rb.linearVelocity = dir * spd;

        // Lance l'animation de marche
        ChangeAnimationState(ANIM_WALK);

        // GESTION DU FLIP (INVERSÉE)
        // Si dir.x est négatif (gauche) -> Flip False (ou True selon ton sprite de base)
        if (dir.x < -0.1f) 
        {
            spriteRenderer.flipX = false; 
        }
        else if (dir.x > 0.1f) 
        {
            spriteRenderer.flipX = true;
        }
    }

    void PickNewWanderTarget()
    {
        float x = Random.Range(arenaMinX, arenaMaxX);
        float y = Random.Range(arenaMinY, arenaMaxY);
        wanderTarget = new Vector2(x, y);
    }

    // ===================================================================================
    // ATTAQUES (COROUTINES)
    // ===================================================================================

    IEnumerator PerformMeleeAttack() {
        isAttacking = true;
        rb.linearVelocity = Vector2.zero; 
        
        ChangeAnimationState(ANIM_ATTACK); 
        
        // Attente approximative de la durée de l'anim
        yield return new WaitForSeconds(0.8f); 
        
        lastAttackTime = Time.time;
        
        // Reset pour permettre de rejouer Walk au prochain update
        currentAnimState = ""; 
        isAttacking = false;
        ChangeAnimationState(ANIM_IDLE); 
    }

    IEnumerator PerformCastAttack() {
        isAttacking = true;
        rb.linearVelocity = Vector2.zero;

        ChangeAnimationState(ANIM_CAST); 
        
        // Attente pour laisser l'anim se faire
        yield return new WaitForSeconds(1.0f);

        lastSpellTime = Time.time;

        // Reset
        currentAnimState = ""; 
        isAttacking = false;
        ChangeAnimationState(ANIM_IDLE);
    }

    // ===================================================================================
    // ANIMATION EVENTS (FONCTIONS APPELÉES PAR L'ANIMATOR)
    // ===================================================================================

    // Event sur anim "Cast"
    public void AE_SpawnSpell()
    {
        if (player == null) return; // Sécurité

        if (!isPhaseTwo) Instantiate(spellPrefab, player.transform.position, Quaternion.identity);
        else 
        {
            for (int i = 0; i < multiSpellCount; i++) SpawnSpellRandomly();
        }
    }

    // Event sur anim "Attack"
    public void AE_MeleeHit()
    {
        if (player == null) return; // Sécurité

        if(Vector2.Distance(transform.position, player.transform.position) <= attackRange)
        {
            player.dealDammage(15);
        }
    }

    // Event sur la fin de l'anim "Death"
    public void AE_EndDeath()
    {
        StartCoroutine(DeathFadeOut());
    }

    // ===================================================================================
    // DÉGÂTS, TRANSITION & MORT
    // ===================================================================================

    public override void dealDammage(int damage) 
    {
        if (isDead || isInvincible) return;
        
        base.dealDammage(damage); 

        // Gestion du Flash Hit
        if (spriteRenderer && gameObject.activeInHierarchy && pv > 0) {
            if (flashCoroutine != null) StopCoroutine(flashCoroutine);
            flashCoroutine = StartCoroutine(HitFlashRoutine());
        }

        // Trigger Phase 2 (si 50% HP)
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
        isPhaseTwo = true;
        isInvincible = true; 
        isAttacking = false; 
        rb.linearVelocity = Vector2.zero; 
        
        ChangeAnimationState(ANIM_CAST); // Anim de rage

        // Effets visuels
        for (int i = 0; i < 10; i++) {
            SpawnSpellRandomly();
            yield return new WaitForSeconds(0.15f);
        }
        
        yield return new WaitForSeconds(1.0f); 

        isInvincible = false;
        currentAnimState = ""; // Reset pour débloquer le mouvement
    }

    void SpawnSpellRandomly()
    {
        float x = Random.Range(arenaMinX, arenaMaxX);
        float y = Random.Range(arenaMinY, arenaMaxY);
        Instantiate(spellPrefab, new Vector3(x, y, 0), Quaternion.identity);
    }

    public override void death()
    {
        Die();
    }

    void Die() {
        isDead = true;
        rb.linearVelocity = Vector2.zero;
        GetComponent<Collider2D>().enabled = false; 
        if(flashCoroutine != null) StopCoroutine(flashCoroutine);
        spriteRenderer.color = defaultColor; 

        ChangeAnimationState(ANIM_DEATH);

        tp_object.SetActive(true);
    }

    IEnumerator DeathFadeOut() {
        float elapsed = 0f;
        Color startColor = spriteRenderer.color;
        while (elapsed < fadeOutDuration) {
            elapsed += Time.deltaTime;
            float newAlpha = Mathf.Lerp(1f, 0f, elapsed / fadeOutDuration);
            spriteRenderer.color = new Color(startColor.r, startColor.g, startColor.b, newAlpha);
            yield return null; 
        }
        if(GetComponent<LootBag>()) GetComponent<LootBag>().InstantiateLoot(transform.position);
        Destroy(gameObject);
    }

    void OnDrawGizmosSelected() {
        Gizmos.color = Color.magenta;
        Vector3 center = new Vector3((arenaMinX + arenaMaxX) / 2, (arenaMinY + arenaMaxY) / 2, 0);
        Vector3 size = new Vector3(Mathf.Abs(arenaMaxX - arenaMinX), Mathf.Abs(arenaMaxY - arenaMinY), 1);
        Gizmos.DrawWireCube(center, size);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}