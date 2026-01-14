//Sobieszuk Adam - 2026

using System.Collections;
using UnityEngine;

public class DarkKnightController : Entity 
{
    [Header("Configuration VITALES")]
    public Animator animator;
    public SpriteRenderer spriteRenderer;
    public Rigidbody2D rb;

    [Header("Réglages Attaque")]
    public float attackDuration = 1.2f; 
    public float hitDelay = 0.5f;       
    public float attackRange = 2.5f; 
    public int dammage = 15;
    private float cutOffTime = 0.2f; // Fluidité fin d'anim

    [Header("Mouvement")]
    public float moveSpeed = 4.0f; 
    public float detectionRange = 15f;

    [Header("Phase 2 & Effets")]
    public GameObject shieldVfxObject; 
    public GameObject electricZonePrefab;
    public int shieldSortingOffset = 1;
    [Range(0f, 1f)] public float shieldModeOpacity = 0.5f;   
    public float electricAttackCooldown = 8.0f;
    public int transitionLightningCount = 12; 
    public float transitionSpawnRate = 0.15f; 
    public Vector2 shieldDurationRange = new Vector2(3f, 6f); 
    public Vector2 shieldCooldownRange = new Vector2(5f, 10f); 
    public float phaseTwoSpeedMulti = 1.3f; 
    public float phaseTwoAnimSpeed = 1.2f; 
    public Color hitFlashColor = Color.red; 
    public float fadeOutDuration = 1.5f; 

    [Header("Arène")]
    public float arenaMinX = -8f; public float arenaMaxX = 8f;
    public float arenaMinY = -4f; public float arenaMaxY = 4f;

    // Etats
    private bool isPhaseTwo = false, isShieldActive = false, isInvincibleAnimation = false, isDead = false, isAttacking = false, isInTransition = false;
    private float lastAttackTime, attackSafetyTimer;
    private Coroutine shieldRoutine, flashCoroutine;
    private Color defaultColor;
    private string currentAnimState;

    // Noms Anims
    const string ANIM_IDLE = "Idle";
    const string ANIM_RUN = "Run"; 
    const string ANIM_ATTACK1 = "Attack1";
    const string ANIM_ATTACK2 = "Attack2";
    const string ANIM_IDLE_SHIELD = "Idle_Shield";
    const string ANIM_DEATH = "Death";

    protected void Start() {
        base.Start(); 
        if(!animator) animator = GetComponent<Animator>();
        if(!rb) rb = GetComponent<Rigidbody2D>();
        if(!spriteRenderer) spriteRenderer = GetComponent<SpriteRenderer>();
        if(spriteRenderer) defaultColor = spriteRenderer.color;
        
        if(rb) { rb.gravityScale = 0f; rb.constraints = RigidbodyConstraints2D.FreezeRotation; rb.bodyType = RigidbodyType2D.Kinematic; }
        
        if(shieldVfxObject) {
            shieldVfxObject.SetActive(false);
            Renderer[] rs = shieldVfxObject.GetComponentsInChildren<Renderer>();
            foreach(Renderer r in rs) r.sortingOrder = (spriteRenderer ? spriteRenderer.sortingOrder + 1 : 10);
        }
        transform.localScale = new Vector3(6f, 6f, 1);
    }

    public override void Update() {
        if (isDead) return;
        if (isAttacking) {
            if (Time.time > attackSafetyTimer) ForceResetState();
            return; 
        }
        if (isInTransition) return; 

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p == null) { ChangeAnimationState(ANIM_IDLE); return; }

        float dist = Vector2.Distance(transform.position, p.transform.position);
        
        if (!isAttacking) {
            float dirX = (p.transform.position.x > transform.position.x) ? 1f : -1f;
            transform.localScale = new Vector3(dirX * 6f, 6f, 1);
        }

        if (Time.time >= lastAttackTime + electricAttackCooldown && dist < detectionRange) {
            StartCoroutine(PerformElectricZoneAttack());
        }
        else if (dist <= attackRange && Time.time >= lastAttackTime + 2.0f) {
            StartCoroutine(PerformMeleeAttack());
        }
        else {
            transform.position = Vector2.MoveTowards(transform.position, p.transform.position, moveSpeed * Time.deltaTime);
            ChangeAnimationState(ANIM_RUN);
        }
    }

    void ForceResetState() { isAttacking = false; isInTransition = false; isInvincibleAnimation = false; ChangeAnimationState(ANIM_IDLE); }
    void ChangeAnimationState(string s) { if (currentAnimState == s) return; animator.Play(s); currentAnimState = s; }

    // --- LE CŒUR DU PROBLEME REGLE ICI ---
    IEnumerator PerformMeleeAttack() {
        isAttacking = true; lastAttackTime = Time.time;
        attackSafetyTimer = Time.time + attackDuration + 1.0f;

        ChangeAnimationState((Random.value > 0.5f) ? ANIM_ATTACK1 : ANIM_ATTACK2);
        yield return new WaitForSeconds(hitDelay);

        // HITBOX ET APPLICATION ROBUSTE DES DEGATS
        float dir = transform.localScale.x > 0 ? 1f : -1f;
        Vector2 center = (Vector2)transform.position + (Vector2.right * dir * 1.5f);
        Collider2D[] hits = Physics2D.OverlapCircleAll(center, attackRange);
        
        foreach(var hit in hits) {
            if(hit.CompareTag("Player")) {
                // 1. Cherche sur l'objet touché
                Player p = hit.GetComponent<Player>();
                // 2. Si pas trouvé, cherche sur le PARENT (C'est ça qui manquait souvent !)
                if (p == null) p = hit.GetComponentInParent<Player>();

                if (p != null) {
                    try { p.dealDammage(dammage); Debug.Log("DARK KNIGHT IMPACT !"); }
                    catch { Debug.LogError("Erreur dealDammage Player"); }
                }
            }
        }

        float wait = Mathf.Max(0f, (attackDuration - hitDelay) - cutOffTime);
        if (wait > 0) yield return new WaitForSeconds(wait);
        
        isAttacking = false; ChangeAnimationState(ANIM_IDLE);
    }

    // (Le reste du code reste identique à la version précédente, je le compresse pour la lisibilité)
    IEnumerator PerformElectricZoneAttack() {
        isAttacking = true; lastAttackTime = Time.time; isInvincibleAnimation = true; attackSafetyTimer = Time.time + 10f;
        ChangeAnimationState(ANIM_IDLE_SHIELD); if(shieldVfxObject) shieldVfxObject.SetActive(true); SetBossAlpha(shieldModeOpacity); isShieldActive = true;
        for(int i=0; i<12; i++) { SpawnZone(); yield return new WaitForSeconds(0.15f); }
        yield return new WaitForSeconds(0.5f);
        if(shieldVfxObject) shieldVfxObject.SetActive(false); SetBossAlpha(1f); isShieldActive = false; isInvincibleAnimation = false; isAttacking = false; ChangeAnimationState(ANIM_IDLE);
    }
    public override void dealDammage(int d) {
        if(isDead || isShieldActive || isInvincibleAnimation || isInTransition) return;
        base.dealDammage(d);
        if(spriteRenderer && gameObject.activeInHierarchy && pv > 0) { if(flashCoroutine!=null) StopCoroutine(flashCoroutine); flashCoroutine = StartCoroutine(HitFlash()); }
        if(!isPhaseTwo && pv <= pv_max * 0.5f) StartCoroutine(PhaseTwo());
        if(pv <= 0 && !isDead) Die();
    }
    IEnumerator PhaseTwo() {
        isPhaseTwo = true; isInTransition = true; isAttacking = false; ChangeAnimationState(ANIM_IDLE_SHIELD);
        if(shieldVfxObject) shieldVfxObject.SetActive(true); SetBossAlpha(shieldModeOpacity); isShieldActive = true;
        yield return new WaitForSeconds(2f); moveSpeed *= phaseTwoSpeedMulti; animator.speed = phaseTwoAnimSpeed;
        if(shieldVfxObject) shieldVfxObject.SetActive(false); SetBossAlpha(1f); isShieldActive = false; isInTransition = false; ChangeAnimationState(ANIM_IDLE);
        if(shieldRoutine == null) shieldRoutine = StartCoroutine(RandShield());
    }
    IEnumerator RandShield() { while(!isDead) { yield return new WaitForSeconds(Random.Range(5f, 10f)); if(isDead) break; isShieldActive=true; if(shieldVfxObject) shieldVfxObject.SetActive(true); SetBossAlpha(shieldModeOpacity); yield return new WaitForSeconds(Random.Range(3f, 6f)); isShieldActive=false; if(shieldVfxObject) shieldVfxObject.SetActive(false); SetBossAlpha(1f); } }
    IEnumerator HitFlash() { spriteRenderer.color = hitFlashColor; yield return new WaitForSeconds(0.1f); spriteRenderer.color = defaultColor; }
    void SetBossAlpha(float a) { if(spriteRenderer) { Color c = spriteRenderer.color; c.a = a; spriteRenderer.color = c; } }
    void SpawnZone() { if(electricZonePrefab) Instantiate(electricZonePrefab, new Vector3(Random.Range(arenaMinX, arenaMaxX), Random.Range(arenaMinY, arenaMaxY), 0), Quaternion.identity); }
    void Die() { isDead = true; if(shieldVfxObject) shieldVfxObject.SetActive(false); SetBossAlpha(1f); StartCoroutine(DeathSeq()); }
    IEnumerator DeathSeq() { ChangeAnimationState(ANIM_DEATH); yield return new WaitForSeconds(1f); float e=0; Color s=spriteRenderer.color; while(e<fadeOutDuration){ e+=Time.deltaTime; spriteRenderer.color = new Color(s.r,s.g,s.b, Mathf.Lerp(1f,0f,e/fadeOutDuration)); yield return null; } if(GetComponent<LootBag>()) GetComponent<LootBag>().InstantiateLoot(transform.position); Destroy(gameObject); }
    void OnDrawGizmosSelected() { Gizmos.color = Color.green; Gizmos.DrawWireCube(new Vector3((arenaMinX+arenaMaxX)/2, (arenaMinY+arenaMaxY)/2), new Vector3(Mathf.Abs(arenaMaxX-arenaMinX), Mathf.Abs(arenaMaxY-arenaMinY))); Gizmos.color = Color.red; Gizmos.DrawWireSphere((Vector2)transform.position + (Vector2.right * (transform.localScale.x>0?1:-1) * 1.5f), attackRange); }
}