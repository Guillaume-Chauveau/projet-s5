//Sobieszuk Adam - 2026

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MiniBossController : Entity {

    [Header("Configuration VITALES")]
    public Animator animator;
    public SpriteRenderer spriteRenderer;

    [Header("Réglages Sprite")]
    public bool spriteFacesRightByDefault = true; 

    [Header("Mouvement Standard")]
    public float moveSpeed = 4.0f; 
    public float stopDistance = 1.8f; 

    [Header("Combat & Phase 2")]
    public float attackCooldown = 1.5f; 
    public float dashRange = 6.0f; 
    public float jumpRange = 9.0f; 
    public int contactDamage = 10; 
    
    private bool isPhaseTwo = false;
    private float originalMoveSpeed;
    private float originalCooldown;

    [Header("Dégâts Attaques")]
    public int attackDamage = 10;
    
    [Header("CONFIGURATION HITBOX")]
    public float slashRadius = 2.5f;         
    public float slashDistanceOffset = 2.5f; 
    public float slashHeightOffset = 1.0f;   
    public LayerMask playerLayer;            

    [Header("VFX Slash (Phase 2)")]
    public GameObject slashVfxUp;       
    public GameObject slashVfxDown;     
    public float slashSpawnOffset = 2.0f; 

    [Header("Effets Spéciaux")]
    public GameObject deathParticlesPrefab;
    public float particleOffsetY = 0.5f; 

    // Etats internes
    private bool isAttacking = false;
    private bool isDead = false;
    private bool isInvincible = false; 
    private float lastAttackTime;
    private float lastContactDamageTime; 
    private bool useSlashUpNext = true; 

    private Rigidbody2D rb;
    private Collider2D col;
    private Coroutine flashCoroutine;
    private Coroutine electricVisualCoroutine; 
    private Color defaultColor = Color.white;

    protected void Start() {
        if (gameObject.CompareTag("Player")) {
            this.enabled = false; 
            return;
        }
        base.Start();
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        if (!animator) animator = GetComponent<Animator>();
        if (!spriteRenderer) spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer) defaultColor = spriteRenderer.color;
        
        originalMoveSpeed = moveSpeed;
        originalCooldown = attackCooldown;

        if (rb) {
            rb.bodyType = RigidbodyType2D.Dynamic; 
            rb.gravityScale = 0f;                  
            rb.constraints = RigidbodyConstraints2D.FreezeRotation; 
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous; 
        }
    }

    // GESTION PHYSIQUE (MOUVEMENT)
    void FixedUpdate() {
        if (isDead || isAttacking) {
            // Si on attaque ou mort, on stop net
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // On cherche le joueur localement pour la physique
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p == null) {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        float distance = Vector2.Distance(rb.position, p.transform.position);

        // Si on n'est pas en cooldown d'attaque, ou si on est loin, on bouge
        // On laisse une petite marge (stopDistance) pour ne pas coller le joueur
        if (distance > stopDistance) {
            Vector2 newPos = Vector2.MoveTowards(rb.position, p.transform.position, moveSpeed * Time.fixedDeltaTime);
            rb.MovePosition(newPos);
            
            // On joue l'anim seulement si on bouge vraiment
            if(animator) animator.Play("Walk");
        } else {
            rb.linearVelocity = Vector2.zero;
            if(animator) animator.Play("Idle");
        }
    }

    // GESTION LOGIQUE (DECISION D'ATTAQUE)
    public override void Update() {
        if (isDead) return;
        
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p == null) return;

        // Gestion du regard (Flip)
        bool isPlayerToTheRight = p.transform.position.x > transform.position.x;
        if (spriteFacesRightByDefault) spriteRenderer.flipX = !isPlayerToTheRight;
        else spriteRenderer.flipX = isPlayerToTheRight;

        float distance = Vector2.Distance(transform.position, p.transform.position);

        // Si on peut attaquer (Cooldown fini + Pas déjà en attaque)
        if (!isAttacking && Time.time >= lastAttackTime + attackCooldown) {
            
            float rng = Random.value;

            // Priorité 1 : Corps à corps
            if (distance <= stopDistance + 1.5f) {
                StartCoroutine(PerformSlashAttack(p.transform));
            }
            // Priorité 2 : Dash (Moyenne distance)
            else if (distance <= dashRange) {
                if(isPhaseTwo || rng > 0.4f) StartCoroutine(PerformDashAttack(p.transform));
            }
            // Priorité 3 : Saut (Longue distance)
            else if (distance >= jumpRange || (isPhaseTwo && rng > 0.6f)) {
                StartCoroutine(PerformJumpAttack(p.transform));
            }
        }
    }

    // --- HITBOX AREA (DÉGÂTS) ---
    void PerformAreaDamage(int dmg, float rangeMultiplier = 1.0f) {
        bool lookingRight = spriteFacesRightByDefault ? !spriteRenderer.flipX : spriteRenderer.flipX;
        Vector2 facingDir = lookingRight ? Vector2.right : Vector2.left;
        
        Vector2 center = (Vector2)transform.position + (facingDir * slashDistanceOffset * rangeMultiplier) + new Vector2(0f, slashHeightOffset);
        float finalRadius = slashRadius * rangeMultiplier;

        Collider2D[] hits = Physics2D.OverlapCircleAll(center, finalRadius, playerLayer);

        foreach (Collider2D hit in hits) {
            // ICI : On utilise bien dealDammage sur le script Player
            Player target = hit.GetComponent<Player>();
            if (target != null) {
                Debug.Log($"MiniBoss frappe {target.name} pour {dmg}");
                target.dealDammage(dmg);
            }
        }
    }

    // --- DEGATS CONTACT ---
    private void OnCollisionStay2D(Collision2D collision) {
        if (isDead) return;
        if (collision.gameObject.CompareTag("Player")) {
            if (Time.time >= lastContactDamageTime + 0.5f) {
                Player target = collision.gameObject.GetComponent<Player>();
                if (target != null) {
                    lastContactDamageTime = Time.time;
                    int dmg = isPhaseTwo ? contactDamage * 2 : contactDamage;
                    target.dealDammage(dmg);
                }
            }
        }
    }

    // --- ATTAQUES ---
    IEnumerator PerformSlashAttack(Transform target) {
        isAttacking = true; 
        lastAttackTime = Time.time; 
        rb.linearVelocity = Vector2.zero; // Stop net pour frapper

        float animSpeed = isPhaseTwo ? 1.5f : 1.0f;
        if(animator) animator.speed = animSpeed;

        // VFX P2
        if (isPhaseTwo && target != null) {
            GameObject selectedVFX = useSlashUpNext ? slashVfxUp : slashVfxDown; 
            useSlashUpNext = !useSlashUpNext; 
            if (selectedVFX != null) {
                Vector2 direction = (target.position.x > transform.position.x) ? Vector2.right : Vector2.left;
                Vector3 spawnPos = transform.position + (Vector3)(direction * slashSpawnOffset);
                Instantiate(selectedVFX, spawnPos, Quaternion.identity);
            }
        }

        yield return PlayAnimRoutine("Attack");
        
        if(animator) animator.speed = 1.0f; 
        PerformAreaDamage(attackDamage); 
        isAttacking = false;
    }

    IEnumerator PerformDashAttack(Transform target) {
        isAttacking = true; 
        lastAttackTime = Time.time;
        rb.linearVelocity = Vector2.zero;
        if(animator) animator.Play("Idle"); 
        
        spriteRenderer.color = Color.cyan; 
        yield return new WaitForSeconds(isPhaseTwo ? 0.2f : 0.4f);
        spriteRenderer.color = defaultColor;

        if (target == null) { isAttacking = false; yield break; }

        Vector2 direction = (target.position - transform.position).normalized;
        float dashSpeed = isPhaseTwo ? 35f : 20f; 
        float dashDuration = isPhaseTwo ? 0.2f : 0.3f; 
        float elapsed = 0f;

        if(animator) animator.Play("Dash_Attack");

        // Mouvement manuel du dash via Velocity
        while(elapsed < dashDuration) {
            rb.linearVelocity = direction * dashSpeed;
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        rb.linearVelocity = Vector2.zero;
        PerformAreaDamage(Mathf.RoundToInt(attackDamage * 1.5f), 1.5f);
        yield return new WaitForSeconds(0.2f); 
        isAttacking = false;
    }

    IEnumerator PerformJumpAttack(Transform target) {
        isAttacking = true; 
        lastAttackTime = Time.time; 
        isInvincible = true; 
        rb.linearVelocity = Vector2.zero;

        int jumpCount = isPhaseTwo ? 3 : 1; 
        float speedMult = isPhaseTwo ? 2.0f : 1.0f;

        for (int i = 0; i < jumpCount; i++) {
            if (target == null) break;
            if(animator) animator.Play("Jump");
            
            Vector2 offset = Vector2.zero;
            if (isPhaseTwo && i < jumpCount - 1) offset = Random.insideUnitCircle * 3.0f;
            Vector3 targetPos = target.position + (Vector3)offset;

            yield return new WaitForSeconds(0.2f / speedMult); 
            
            if(col) col.enabled = false;
            float flightTime = 0.4f / speedMult; 
            float elapsed = 0; 
            Vector3 startPos = transform.position;

            while(elapsed < flightTime) {
                transform.position = Vector3.Lerp(startPos, targetPos, elapsed / flightTime);
                elapsed += Time.deltaTime;
                yield return null;
            }
            transform.position = targetPos; 
            if(col) col.enabled = true;
            
            if (i == jumpCount - 1) {
                if(animator) animator.Play("Attack"); 
                PerformAreaDamage(attackDamage);
                yield return new WaitForSeconds(0.5f);
            } else {
                yield return new WaitForSeconds(0.1f);
            }
        }
        isInvincible = false; 
        isAttacking = false;
    }

    // --- LE RESTE EST STANDARD (VIE, PHASE 2, MORT) ---
    public override void dealDammage(int dammage) {
        if (isInvincible || isDead) return;
        pv -= dammage;
        if (spriteRenderer && gameObject.activeInHierarchy && !isPhaseTwo) {
            if (flashCoroutine != null) StopCoroutine(flashCoroutine);
            flashCoroutine = StartCoroutine(HitFlash());
        }
        if (!isPhaseTwo && pv <= (pv_max * 0.5f)) StartCoroutine(ActivatePhaseTwo());
        if (pv <= 0) { pv = 0; if(!isDead) StartCoroutine(DeathSequence()); }
    }

    IEnumerator ActivatePhaseTwo() {
        isPhaseTwo = true; isInvincible = true; isAttacking = true; rb.linearVelocity = Vector2.zero;
        for(int i=0; i<5; i++) { spriteRenderer.color = Color.yellow; yield return new WaitForSeconds(0.1f); spriteRenderer.color = Color.black; yield return new WaitForSeconds(0.1f); }
        moveSpeed = originalMoveSpeed * 1.8f; attackCooldown = originalCooldown * 0.4f;
        electricVisualCoroutine = StartCoroutine(ElectricVisualEffect());
        isInvincible = false; isAttacking = false;
    }
    IEnumerator ElectricVisualEffect() { while(!isDead) { spriteRenderer.color = new Color(1f, 1f, 0.6f); yield return new WaitForSeconds(0.05f); spriteRenderer.color = Color.white; yield return new WaitForSeconds(0.05f); } }
    IEnumerator HitFlash() { spriteRenderer.color = Color.white; yield return new WaitForSeconds(0.1f); spriteRenderer.color = Color.red; yield return new WaitForSeconds(0.1f); spriteRenderer.color = defaultColor; }
    IEnumerator DeathSequence() {
        isDead = true; isAttacking = false; if(rb) { rb.linearVelocity = Vector2.zero; rb.gravityScale = 0f; rb.simulated = false; } if(col) col.enabled = false;
        if(animator) { animator.Play("Death"); yield return new WaitForSeconds(0.5f); animator.enabled = false; }
        float fadeDuration = 2.0f; float elapsed = 0f;
        while(elapsed < fadeDuration) { elapsed += Time.deltaTime; float alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration); if(spriteRenderer) spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, alpha); yield return null; }
        if(GetComponent<LootBag>()) GetComponent<LootBag>().InstantiateLoot(transform.position); Destroy(gameObject);
    }
    IEnumerator PlayAnimRoutine(string stateName) {
        if(animator) { animator.Play(stateName, 0, 0f); yield return new WaitForFixedUpdate(); AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(0); float duration = info.length; if (duration < 0.1f) duration = 0.5f; yield return new WaitForSeconds(duration); } else { yield return new WaitForSeconds(0.5f); }
    }
    void OnDrawGizmos() {
        Gizmos.color = Color.yellow; 
        if (spriteRenderer != null) {
            bool lookingRight = spriteFacesRightByDefault ? !spriteRenderer.flipX : spriteRenderer.flipX;
            Vector2 facingDir = lookingRight ? Vector2.right : Vector2.left;
            Vector2 center = (Vector2)transform.position + (facingDir * slashDistanceOffset) + new Vector2(0f, slashHeightOffset);
            Gizmos.DrawWireSphere(center, slashRadius); Gizmos.color = Color.grey; Gizmos.DrawLine(transform.position, center);
        }
    }
}