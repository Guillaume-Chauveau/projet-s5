using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MiniBossController : Entity {

    [Header("Configuration VITALES")]
    public Animator animator;
    public Transform player;
    public SpriteRenderer spriteRenderer;

    [Header("Réglages Sprite")]
    public bool spriteFacesRightByDefault = true; 

    [Header("Mouvement")]
    public float moveSpeed = 4.0f; 
    public float stopDistance = 1.8f; 

    [Header("Combat")]
    public float attackCooldown = 1.5f; 
    public float dashRange = 6.0f; 
    public float jumpRange = 9.0f; 
    public int contactDamage = 5; 

    [Header("Dégâts Attaques")]
    public int attackDamage = 10;
    public float damageMultiplier = 1f;

    [Header("Effets Spéciaux")]
    public GameObject deathParticlesPrefab;

    // Etats internes
    private bool isAttacking = false;
    private bool isDead = false;
    private bool isInvincible = false; 
    private float lastAttackTime;
    private float lastContactDamageTime; 

    private Rigidbody2D rb;
    private Collider2D col;
    private Coroutine flashCoroutine;
    private Color defaultColor = Color.white;

    protected void Start() {
        base.Start();

        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();

        if (!animator) animator = GetComponent<Animator>();
        if (!spriteRenderer) spriteRenderer = GetComponent<SpriteRenderer>();
        
        transform.rotation = Quaternion.identity; 

        if (!player) {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if(p) player = p.transform;
        }

        if (rb) {
            rb.bodyType = RigidbodyType2D.Dynamic; 
            rb.gravityScale = 0f;                  
            rb.mass = 100f;                        
            rb.constraints = RigidbodyConstraints2D.FreezeRotation; 
            rb.linearVelocity = Vector2.zero;
        }
    }

    void FixedUpdate() {
        if (isDead || isAttacking || player == null) {
            if(rb) rb.linearVelocity = Vector2.zero;
            return;
        }

        float distance = Vector2.Distance(rb.position, player.position);

        if (Time.time < lastAttackTime + attackCooldown) {
            if (distance > stopDistance) {
                MovePhysicallyTowardsPlayer();
            } else {
                rb.linearVelocity = Vector2.zero; 
                if(animator) animator.Play("Idle");
            }
        } 
        else {
             if (distance > stopDistance) {
                MovePhysicallyTowardsPlayer();
            } else {
                rb.linearVelocity = Vector2.zero;
            }
        }
    }

    public override void Update() {
        if (isDead) return;

        transform.rotation = Quaternion.identity; 
        
        if (player == null) return;

        bool isPlayerToTheRight = player.position.x > transform.position.x;
        if (spriteFacesRightByDefault) spriteRenderer.flipX = !isPlayerToTheRight;
        else spriteRenderer.flipX = isPlayerToTheRight;
        spriteRenderer.flipY = false;

        float distance = Vector2.Distance(transform.position, player.position);

        if (!isAttacking && Time.time >= lastAttackTime + attackCooldown) {
            if (distance <= stopDistance) {
                StartCoroutine(PerformSlashAttack());
            }
            else if (distance <= dashRange && distance > stopDistance * 1.5f) {
                if(Random.value > 0.4f) StartCoroutine(PerformDashAttack());
            }
            else if (distance >= jumpRange) {
                StartCoroutine(PerformJumpAttack());
            }
        }
    }

    void MovePhysicallyTowardsPlayer() {
        Vector2 targetPosition = Vector2.MoveTowards(rb.position, player.position, moveSpeed * Time.fixedDeltaTime);
        rb.MovePosition(targetPosition);

        if(animator) animator.Play("Walk");
    }

    private void OnCollisionStay2D(Collision2D collision) {
        if (isDead) return;

        if (collision.gameObject.CompareTag("Player")) {
            if (Time.time >= lastContactDamageTime + 0.5f) {
                lastContactDamageTime = Time.time;
                Debug.Log("Le boss touche le joueur !");
                // collision.gameObject.GetComponent<PlayerHealth>()?.TakeDamage(contactDamage);
            }
        }
    }

    // ===================================================================================
    // ATTAQUES
    // ===================================================================================

    IEnumerator PerformSlashAttack() {
        isAttacking = true;
        lastAttackTime = Time.time;
        
        yield return PlayAnimRoutine("Attack");
        CheckDamageInFront(2.5f, attackDamage);
        isAttacking = false;
    }

    IEnumerator PerformDashAttack() {
        isAttacking = true;
        lastAttackTime = Time.time;
        if(animator) animator.Play("Idle"); 
        
        spriteRenderer.color = Color.white; 
        yield return new WaitForSeconds(0.2f);
        spriteRenderer.color = Color.red;   
        yield return new WaitForSeconds(0.2f);
        spriteRenderer.color = defaultColor;

        Vector2 dashDir = (player.position - transform.position).normalized;
        float dashSpeed = 20f; 
        float dashDuration = 0.3f;
        float elapsed = 0f;

        if(animator) animator.Play("Dash_Attack");

        while(elapsed < dashDuration) {
            rb.linearVelocity = dashDir * dashSpeed;
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        rb.linearVelocity = Vector2.zero;
        CheckDamageInFront(2.5f, Mathf.RoundToInt(attackDamage * 1.5f));
        yield return new WaitForSeconds(0.3f);

        isAttacking = false;
    }

    IEnumerator PerformJumpAttack() {
        isAttacking = true;
        lastAttackTime = Time.time;
        isInvincible = true; 
        
        rb.linearVelocity = Vector2.zero;
        if(animator) animator.Play("Jump");
        
        Vector3 targetPos = player.position;
        yield return new WaitForSeconds(0.3f); 
        
        if(col) col.enabled = false;
        
        float flightTime = 0.4f;
        float elapsed = 0;
        Vector3 startPos = transform.position;

        while(elapsed < flightTime) {
            transform.position = Vector3.Lerp(startPos, targetPos, elapsed / flightTime);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.position = targetPos; 

        if(col) col.enabled = true;
        if(animator) animator.Play("Attack"); 
        
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 2.5f);
        foreach(var hit in hits) {
            if(hit.transform == player) {
                Debug.Log("JOUEUR ÉCRASÉ !");
            }
        }
        yield return new WaitForSeconds(0.5f); 
        isInvincible = false;
        isAttacking = false;
    }

    // ===================================================================================
    // DÉGÂTS & MORT
    // ===================================================================================

    public override void dealDammage(int dammage) {
        if (isInvincible || isDead) return;
        
        pv -= dammage;

        if (pv <= 0) {
            pv = 0;
            if(!isDead) {
                StopAllCoroutines(); 
                StartCoroutine(DeathSequence());
            }
            return; 
        }

        if (spriteRenderer && gameObject.activeInHierarchy) {
            if (flashCoroutine != null) StopCoroutine(flashCoroutine);
            flashCoroutine = StartCoroutine(HitFlash());
        }
    }

    IEnumerator HitFlash() {
        spriteRenderer.color = Color.white; 
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.color = Color.red;   
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.color = defaultColor;
    }

    IEnumerator DeathSequence() {
        isDead = true;
        isAttacking = false; 
        
        // 1. ARRÊT TOTAL DES ANIMATIONS
        // Cela fige le sprite sur la dernière frame visible.
        if (animator) animator.enabled = false;

        // 2. Arrêt physique
        if(rb) {
            rb.linearVelocity = Vector2.zero;
            rb.gravityScale = 0f;
            rb.simulated = false; 
        }
        if(col) col.enabled = false;

        Debug.Log("MINI BOSS MORT");

        // 3. Particules
        ParticleSystem ps = null;
        Color particleBaseColor = Color.white; 

        if (deathParticlesPrefab) {
            GameObject vfx = Instantiate(deathParticlesPrefab, transform.position, Quaternion.identity);
            vfx.transform.position = new Vector3(transform.position.x, transform.position.y, 0);
            ps = vfx.GetComponent<ParticleSystem>();
            if(ps) {
                particleBaseColor = ps.main.startColor.color; 
                ps.Play();
            }
        }

        // 4. Fade Out
        float fadeDuration = 3.0f;
        float elapsed = 0f;
        Color startSpriteColor = defaultColor; 
        
        if(spriteRenderer) spriteRenderer.color = startSpriteColor;

        while(elapsed < fadeDuration) {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);

            if(spriteRenderer) {
                spriteRenderer.color = new Color(startSpriteColor.r, startSpriteColor.g, startSpriteColor.b, alpha);
            }
            if(ps) {
                var mainModule = ps.main;
                mainModule.startColor = new Color(particleBaseColor.r, particleBaseColor.g, particleBaseColor.b, alpha);
            }
            yield return null;
        }

        if(GetComponent<LootBag>()) GetComponent<LootBag>().InstantiateLoot(transform.position);
        Destroy(gameObject);
    }

    void CheckDamageInFront(float range, int dmg) {
        if(player && Vector2.Distance(transform.position, player.position) <= range) {
             Debug.Log($"Le joueur prend {dmg} dégâts !");
        }
    }

    IEnumerator PlayAnimRoutine(string stateName) {
        if(animator) {
            animator.Play(stateName, 0, 0f);
            animator.Update(0f);
            yield return new WaitForFixedUpdate();
            
            AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(0);
            float duration = info.length;
            if (duration < 0.1f) duration = 0.5f;

            yield return new WaitForSeconds(duration);
        } else {
            yield return new WaitForSeconds(0.5f);
        }
    }
}