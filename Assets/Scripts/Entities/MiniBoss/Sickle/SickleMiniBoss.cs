using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MiniBossController : Entity {

    [Header("Configuration VITALES")]
    public Animator animator;
    public Player player;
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
    
    // Variables Phase 2
    private bool isPhaseTwo = false;
    private float originalMoveSpeed;
    private float originalCooldown;

    [Header("Dégâts Attaques")]
    public int attackDamage = 10;
    
    // --- NOUVEAUX REGLAGES HITBOX (CERCLE) ---
    [Header("CONFIGURATION HITBOX (CERCLE)")]
    public float slashRadius = 2.5f;         // Taille du cercle
    public float slashDistanceOffset = 2.5f; // Distance devant le boss (X)
    public float slashHeightOffset = 1.0f;   // Hauteur du cercle (Y) pour ne pas taper les pieds
    public LayerMask playerLayer;            // IMPORTANT : Choisir le Layer du joueur
    // -----------------------------------------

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

    // Variable pour alterner le Slash (Haut/Bas)
    private bool useSlashUpNext = true; 

    private Rigidbody2D rb;
    private Collider2D col;
    private Coroutine flashCoroutine;
    private Coroutine electricVisualCoroutine; 
    private Color defaultColor = Color.white;

    protected void Start() {
        if (gameObject.CompareTag("Player")) {
            Debug.LogError("ATTENTION ! Script MiniBoss sur le Joueur !");
            this.enabled = false; 
            return;
        }

        base.Start();

        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();

        if (!animator) animator = GetComponent<Animator>();
        if (!spriteRenderer) spriteRenderer = GetComponent<SpriteRenderer>();
        
        transform.rotation = Quaternion.identity; 
        
        originalMoveSpeed = moveSpeed;
        originalCooldown = attackCooldown;

        if (rb) {
            rb.bodyType = RigidbodyType2D.Dynamic; 
            rb.gravityScale = 0f;                  
            rb.mass = 100f;                        
            rb.constraints = RigidbodyConstraints2D.FreezeRotation; 
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous; 
            rb.linearVelocity = Vector2.zero;
        }
    }

    void FixedUpdate() {
        if (isDead || isAttacking || player == null) {
            if(!isAttacking && rb) rb.linearVelocity = Vector2.zero;
            return;
        }

        float distance = Vector2.Distance(rb.position, player.transform.position);

        if (Time.time < lastAttackTime + attackCooldown) {
            if (distance > stopDistance) MovePhysicallyTowardsPlayer();
            else {
                rb.linearVelocity = Vector2.zero; 
                if(animator) animator.Play("Idle");
            }
        } 
        else {
             if (distance > stopDistance) MovePhysicallyTowardsPlayer();
            else rb.linearVelocity = Vector2.zero;
        }
    }

    public override void Update() {
        if (isDead) return;

        transform.rotation = Quaternion.identity; 
        if (player == null){
            GameObject playerGO = GameObject.FindGameObjectWithTag("Player");
            if (playerGO != null)
            {
                player = playerGO.GetComponent<Player>();
            }
            if (player == null) return;
        }

        // Flip Sprite
        bool isPlayerToTheRight = player.transform.position.x > transform.position.x;
        if (spriteFacesRightByDefault) spriteRenderer.flipX = !isPlayerToTheRight;
        else spriteRenderer.flipX = isPlayerToTheRight;
        spriteRenderer.flipY = false;

        // IA DE COMBAT
        float distance = Vector2.Distance(transform.position, player.transform.position);

        if (!isAttacking && Time.time >= lastAttackTime + attackCooldown) {
            
            float rng = Random.value;

            // On déclenche l'attaque un peu avant d'être collé (distance d'arrêt + offset du coup)
            if (distance <= stopDistance + 1.5f) {
                StartCoroutine(PerformSlashAttack());
            }
            else if (distance <= dashRange) {
                if(isPhaseTwo || rng > 0.4f) StartCoroutine(PerformDashAttack());
            }
            else if (distance >= jumpRange || (isPhaseTwo && rng > 0.6f)) {
                StartCoroutine(PerformJumpAttack());
            }
        }
    }

    void MovePhysicallyTowardsPlayer() {
        Vector2 targetPosition = Vector2.MoveTowards(rb.position, player.transform.position, moveSpeed * Time.fixedDeltaTime);
        rb.MovePosition(targetPosition);
        if(animator) animator.Play("Walk");
    }

    // ===================================================================================
    // GESTION DE HITBOX CONFIGURABLE (CERCLE DECALÉ EN HAUTEUR ET DISTANCE)
    // ===================================================================================

    /// <summary>
    /// Crée un cercle de dégâts devant le boss, ajusté en hauteur.
    /// </summary>
    void PerformAreaDamage(int dmg, float rangeMultiplier = 1.0f) {
        
        // 1. Déterminer la direction du regard (Gauche ou Droite)
        bool lookingRight = spriteFacesRightByDefault ? !spriteRenderer.flipX : spriteRenderer.flipX;
        Vector2 facingDir = lookingRight ? Vector2.right : Vector2.left;

        // 2. Calculer le centre du cercle
        // Position Boss + Décalage vers l'avant (X) + Décalage vers le haut (Y)
        Vector2 center = (Vector2)transform.position 
                         + (facingDir * slashDistanceOffset * rangeMultiplier) 
                         + new Vector2(0f, slashHeightOffset);

        // 3. Calculer la taille du cercle (rayon)
        float finalRadius = slashRadius * rangeMultiplier;

        // 4. Détection CIRCULAIRE
        Collider2D[] hits = Physics2D.OverlapCircleAll(center, finalRadius, playerLayer);

        foreach (Collider2D hit in hits) {
            if (hit.CompareTag("Player")) {
                Debug.Log($"HITBOX CERCLE TOUCHE : {hit.name} pour {dmg} dégâts.");
                
                // --- APPLIQUER LES DÉGÂTS AU JOUEUR ICI ---
                // Exemple :
                // var health = hit.GetComponent<PlayerHealth>();
                // if(health) health.TakeDamage(dmg);
                player.dealDammage(dmg);
            }
        }
    }

    // DESSIN DEBUG POUR REGLER LE CERCLE DANS L'EDITEUR (GIZMOS)
    void OnDrawGizmos() {
        Gizmos.color = Color.yellow; // Le cercle sera jaune dans la Scene view
        
        if (spriteRenderer != null) {
            // Recalcul de la simulation pour le dessin
            bool lookingRight = spriteFacesRightByDefault ? !spriteRenderer.flipX : spriteRenderer.flipX;
            Vector2 facingDir = lookingRight ? Vector2.right : Vector2.left;
            
            Vector2 center = (Vector2)transform.position 
                             + (facingDir * slashDistanceOffset) 
                             + new Vector2(0f, slashHeightOffset);
            
            // Dessine le cercle d'impact
            Gizmos.DrawWireSphere(center, slashRadius);
            
            // Dessine une ligne entre les pieds du boss et le centre du cercle (pour visualiser l'offset)
            Gizmos.color = Color.grey;
            Gizmos.DrawLine(transform.position, center);
        }
    }

    // ===================================================================================

    private void OnCollisionStay2D(Collision2D collision) {
        if (isDead) return;
        if (collision.gameObject.CompareTag("Player")) {
            if (Time.time >= lastContactDamageTime + 0.5f) {
                lastContactDamageTime = Time.time;
                int dmg = isPhaseTwo ? contactDamage * 2 : contactDamage;
                // Dégâts de contact passif (collision physique)
            }
        }
    }

    public override void dealDammage(int dammage) {
        if (isInvincible || isDead) return;
        
        pv -= dammage;

        if (spriteRenderer && gameObject.activeInHierarchy && !isPhaseTwo) {
            if (flashCoroutine != null) StopCoroutine(flashCoroutine);
            flashCoroutine = StartCoroutine(HitFlash());
        }

        if (!isPhaseTwo && pv <= (pv_max * 0.5f)) {
            StartCoroutine(ActivatePhaseTwo());
        }

        if (pv <= 0) {
            pv = 0;
            if(!isDead) StartCoroutine(DeathSequence());
        }
    }

    IEnumerator ActivatePhaseTwo() {
        isPhaseTwo = true;
        isInvincible = true; 
        isAttacking = true; 
        rb.linearVelocity = Vector2.zero;

        Debug.Log("--- MINI BOSS : PHASE 2 ---");

        for(int i=0; i<5; i++) {
            spriteRenderer.color = Color.yellow;
            yield return new WaitForSeconds(0.1f);
            spriteRenderer.color = Color.black;
            yield return new WaitForSeconds(0.1f);
        }
        
        moveSpeed = originalMoveSpeed * 1.8f; 
        attackCooldown = originalCooldown * 0.4f; 
        
        electricVisualCoroutine = StartCoroutine(ElectricVisualEffect());

        isInvincible = false; 
        isAttacking = false;
    }

    IEnumerator ElectricVisualEffect() {
        while(!isDead) {
            spriteRenderer.color = new Color(1f, 1f, 0.6f); 
            yield return new WaitForSeconds(0.05f);
            spriteRenderer.color = Color.white;
            yield return new WaitForSeconds(0.05f);
        }
    }

    IEnumerator HitFlash() {
        spriteRenderer.color = Color.white; 
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.color = Color.red;   
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.color = defaultColor;
    }

    // ===================================================================================
    // ATTAQUES (TOUTES UTILISENT MAINTENANT LA NOUVELLE HITBOX)
    // ===================================================================================

    IEnumerator PerformSlashAttack() {
        isAttacking = true;
        lastAttackTime = Time.time;
        if(rb) rb.linearVelocity = Vector2.zero; 
        
        float animSpeed = isPhaseTwo ? 1.5f : 1.0f;
        if(animator) animator.speed = animSpeed;

        // Projectile phase 2
        if (isPhaseTwo && player != null) {
            GameObject selectedVFX = useSlashUpNext ? slashVfxUp : slashVfxDown;
            useSlashUpNext = !useSlashUpNext; 

            if (selectedVFX != null) {
                Vector2 direction = (player.transform.position.x > transform.position.x) ? Vector2.right : Vector2.left;
                Vector3 spawnPos = transform.position + (Vector3)(direction * slashSpawnOffset);
                Instantiate(selectedVFX, spawnPos, Quaternion.identity);
            }
        }

        yield return PlayAnimRoutine("Attack");
        
        if(animator) animator.speed = 1.0f; 

        // HITBOX : Slash standard
        PerformAreaDamage(attackDamage); 
        
        isAttacking = false;
    }

    IEnumerator PerformDashAttack() {
        isAttacking = true;
        lastAttackTime = Time.time;
        
        if(rb) rb.linearVelocity = Vector2.zero;
        if(animator) animator.Play("Idle"); 
        
        spriteRenderer.color = Color.cyan; 
        yield return new WaitForSeconds(isPhaseTwo ? 0.2f : 0.4f);
        
        Vector2 direction = (player.transform.position - transform.position).normalized;
        
        float dashSpeed = isPhaseTwo ? 35f : 20f; 
        float dashDuration = isPhaseTwo ? 0.2f : 0.3f;
        float elapsed = 0f;

        if(animator) animator.Play("Dash_Attack");

        while(elapsed < dashDuration) {
            if(rb) rb.linearVelocity = direction * dashSpeed;
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        if(rb) rb.linearVelocity = Vector2.zero;
        
        // HITBOX : Dash
        // Multiplier à 1.5f augmente la portée et la taille du cercle pour couvrir la glissade
        PerformAreaDamage(Mathf.RoundToInt(attackDamage * 1.5f), 1.5f);
        
        yield return new WaitForSeconds(0.2f);
        isAttacking = false;
    }

    IEnumerator PerformJumpAttack() {
        isAttacking = true;
        lastAttackTime = Time.time;
        isInvincible = true; 
        if(rb) rb.linearVelocity = Vector2.zero;

        int jumpCount = isPhaseTwo ? 3 : 1;
        float speedMult = isPhaseTwo ? 2.0f : 1.0f;

        for (int i = 0; i < jumpCount; i++) {
            
            if(animator) animator.Play("Jump");
            
            Vector2 offset = Vector2.zero;
            if (isPhaseTwo && i < jumpCount - 1) offset = Random.insideUnitCircle * 3.0f;
            Vector3 targetPos = player.transform.position + (Vector3)offset;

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
                // Dernier saut : impact
                if(animator) animator.Play("Attack"); 
                
                // HITBOX : Saut (impact au sol, mais hitbox remontée si nécessaire via l'offset)
                PerformAreaDamage(attackDamage);
                
                yield return new WaitForSeconds(0.5f);
            } else {
                yield return new WaitForSeconds(0.1f);
            }
        }

        isInvincible = false;
        isAttacking = false;
    }

    IEnumerator DeathSequence() {
        isDead = true;
        isAttacking = false; 
        
        if(rb) {
            rb.linearVelocity = Vector2.zero;
            rb.gravityScale = 0f;
            rb.simulated = false; 
        }
        if(col) col.enabled = false;

        Debug.Log("MINI BOSS MORT");

        if(animator) {
            animator.Play("Death");
            yield return new WaitForSeconds(0.5f);
            animator.enabled = false; 
        }

        ParticleSystem ps = null;
        Color particleBaseColor = Color.white; 
        if (deathParticlesPrefab) {
            GameObject vfx = Instantiate(deathParticlesPrefab, transform.position, Quaternion.identity);
            vfx.transform.position = new Vector3(transform.position.x, transform.position.y + particleOffsetY, 0);
            ps = vfx.GetComponent<ParticleSystem>();
            if(ps) {
                particleBaseColor = ps.main.startColor.color; 
                ps.Play();
            }
        }

        float fadeDuration = 2.0f;
        float elapsed = 0f;
        
        while(elapsed < fadeDuration) {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);
            
            if(spriteRenderer) spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, alpha);
            
            if(ps) {
                var mainModule = ps.main;
                mainModule.startColor = new Color(particleBaseColor.r, particleBaseColor.g, particleBaseColor.b, alpha);
            }
            yield return null;
        }

        if(GetComponent<LootBag>()) GetComponent<LootBag>().InstantiateLoot(transform.position);
        Destroy(gameObject);
    }

    IEnumerator PlayAnimRoutine(string stateName) {
        if(animator) {
            animator.Play(stateName, 0, 0f);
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