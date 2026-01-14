//Sobieszuk Adam - 2026

using System.Collections;
using UnityEngine;

public class GhoulBoss : Entity 
{
    [Header("Configuration Ghoul")]
    public Animator animator;
    public SpriteRenderer spriteRenderer;
    public Rigidbody2D rb;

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
    // MODIF DEMANDÉE : Hauteur du spawn du sort au-dessus du joueur
    public float spellSpawnHeight = 3.5f; 

    [Header("Effets Visuels")]
    public Color hitFlashColor = Color.red; 
    public float fadeOutDuration = 1.5f;    

    // États Internes
    private bool isPhaseTwo = false;
    private bool isInvincible = false;
    private bool isDead = false;
    private bool isAttacking = false; 
    
    private float lastAttackTime;
    private float lastSpellTime;
    private Vector2 wanderTarget;
    private Coroutine flashCoroutine;
    private Color defaultColor;

    // Gestion Animation
    private string currentAnimState;
    const string ANIM_IDLE = "Idle";
    const string ANIM_WALK = "Walk";
    const string ANIM_ATTACK = "Attack";
    const string ANIM_CAST = "Cast";
    const string ANIM_DEATH = "Death";

    protected void Start() 
    {
        base.Start(); 
        
        // Initialisation des composants
        if (!animator) animator = GetComponent<Animator>();
        if (!rb) rb = GetComponent<Rigidbody2D>();
        if (!spriteRenderer) spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer) defaultColor = spriteRenderer.color;
        
        if(rb) {
            rb.gravityScale = 0f; 
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            // Kinematic évite que le boss soit poussé par les coups
            rb.bodyType = RigidbodyType2D.Kinematic; 
        }

        isInvincible = false;
        
        transform.localScale = new Vector3(8, 8, 1);
        PickNewWanderTarget();
    }

    public override void Update() 
    {
        if (isDead) return;
        
        // Sécurité blocage : si on attaque, on attend, mais on reset la vélocité
        if (isAttacking) { if(rb) rb.linearVelocity = Vector2.zero; return; }

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p == null) { ChangeAnimationState(ANIM_IDLE); return; }

        float dist = Vector2.Distance(transform.position, p.transform.position);
        float currentSpellCD = isPhaseTwo ? spellCooldownP2 : spellCooldownP1;
        float currentSpeed = isPhaseTwo ? speedP2 : speedP1;

        // IA DECISION
        if (dist <= attackRange && Time.time >= lastAttackTime + attackCooldown) {
            StartCoroutine(PerformMeleeAttack());
        }
        else if (Time.time >= lastSpellTime + currentSpellCD) {
            StartCoroutine(PerformCastAttack());
        }
        else {
            // Mouvement
            if (!isPhaseTwo) MoveTowards(p.transform.position, currentSpeed);
            else {
                if (dist < 5f) MoveTowards(p.transform.position, currentSpeed);
                else {
                    MoveTowards(wanderTarget, currentSpeed);
                    if (Vector2.Distance(transform.position, wanderTarget) < 0.5f) PickNewWanderTarget();
                }
            }
        }
    }

    void ChangeAnimationState(string newState) {
        if (currentAnimState == newState) return;
        animator.Play(newState);
        currentAnimState = newState;
    }

    void MoveTowards(Vector2 target, float spd) {
        // Déplacement fiable sans physique complexe
        transform.position = Vector2.MoveTowards(transform.position, target, spd * Time.deltaTime);
        
        ChangeAnimationState(ANIM_WALK);
        
        // Orientation
        Vector2 dir = (target - (Vector2)transform.position).normalized;
        if (dir.x < -0.1f) spriteRenderer.flipX = false; 
        else if (dir.x > 0.1f) spriteRenderer.flipX = true;
    }

    void PickNewWanderTarget() {
        wanderTarget = new Vector2(Random.Range(arenaMinX, arenaMaxX), Random.Range(arenaMinY, arenaMaxY));
    }

    // --- ATTAQUES ---

    IEnumerator PerformMeleeAttack() {
        isAttacking = true; lastAttackTime = Time.time;
        ChangeAnimationState(ANIM_ATTACK); 
        
        yield return new WaitForSeconds(0.8f); // Délai Animation
        
        isAttacking = false; ChangeAnimationState(ANIM_IDLE); 
    }

    IEnumerator PerformCastAttack() {
        isAttacking = true; lastSpellTime = Time.time;
        ChangeAnimationState(ANIM_CAST); 
        
        yield return new WaitForSeconds(1.0f); // Délai Animation
        
        isAttacking = false; ChangeAnimationState(ANIM_IDLE);
    }

    // --- EVENTS ANIMATIONS ---
    // (A placer sur les frames précises de l'animator)

    public void AE_SpawnSpell()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p == null && !isPhaseTwo) return;

        if (!isPhaseTwo) {
            // MODIFICATION : Spawn au-dessus du joueur (+ spellSpawnHeight)
            if (p != null) {
                Vector3 spawnPos = p.transform.position + new Vector3(0, spellSpawnHeight, 0);
                Instantiate(spellPrefab, spawnPos, Quaternion.identity);
            }
        }
        else {
            for (int i = 0; i < multiSpellCount; i++) SpawnSpellRandomly();
        }
    }

    public void AE_MeleeHit()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p == null) return;

        // Hitbox simple basée sur la distance
        if(Vector2.Distance(transform.position, p.transform.position) <= attackRange + 1.5f) {
            Player script = p.GetComponent<Player>();
            // Sécurité parent
            if (script == null) script = p.GetComponentInParent<Player>();
            
            if (script != null) script.dealDammage(15);
        }
    }

    public void AE_EndDeath() { StartCoroutine(DeathFadeOut()); }

    // --- DEGATS REÇUS (Système identique au Dark Knight) ---

    public override void dealDammage(int damage) 
    {
        // Debug pour confirmer que la connexion est faite
        Debug.Log($"GHOUL BOSS : Hit reçu ! ({damage})");

        if (isDead) return;
        if (isInvincible) return; // Si Phase 2 transition en cours
        
        base.dealDammage(damage); 
        
        // Flash Hit
        if (spriteRenderer && gameObject.activeInHierarchy && pv > 0) {
            if (flashCoroutine != null) StopCoroutine(flashCoroutine);
            flashCoroutine = StartCoroutine(HitFlashRoutine());
        }

        // Trigger Phase 2 (50% HP)
        if (!isPhaseTwo && pv <= pv_max * 0.5f) {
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
        isPhaseTwo = true; isInvincible = true; isAttacking = false; 
        ChangeAnimationState(ANIM_CAST); 
        
        for (int i = 0; i < 10; i++) {
            SpawnSpellRandomly(); 
            yield return new WaitForSeconds(0.15f);
        }
        yield return new WaitForSeconds(1.0f); 
        
        isInvincible = false; ChangeAnimationState(ANIM_IDLE); 
    }

    void SpawnSpellRandomly() {
        float x = Random.Range(arenaMinX, arenaMaxX);
        float y = Random.Range(arenaMinY, arenaMaxY);
        Instantiate(spellPrefab, new Vector3(x, y, 0), Quaternion.identity);
    }

    void Die() {
        isDead = true; 
        GetComponent<Collider2D>().enabled = false; 
        if(flashCoroutine != null) StopCoroutine(flashCoroutine);
        spriteRenderer.color = defaultColor; 
        ChangeAnimationState(ANIM_DEATH);
    }

    IEnumerator DeathFadeOut() {
        float elapsed = 0f; Color startColor = spriteRenderer.color;
        while (elapsed < fadeOutDuration) {
            elapsed += Time.deltaTime; float newAlpha = Mathf.Lerp(1f, 0f, elapsed / fadeOutDuration);
            spriteRenderer.color = new Color(startColor.r, startColor.g, startColor.b, newAlpha);
            yield return null; 
        }
        if(GetComponent<LootBag>()) GetComponent<LootBag>().InstantiateLoot(transform.position);
        Destroy(gameObject);
    }

    void OnDrawGizmosSelected() {
        Gizmos.color = Color.red; 
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}