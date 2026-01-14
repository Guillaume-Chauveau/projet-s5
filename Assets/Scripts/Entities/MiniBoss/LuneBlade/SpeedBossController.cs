// Sobieszuk Adam - 2026

using System.Collections;
using UnityEngine;

public class SpeedBossController : Entity 
{
    [Header("Configuration VITALES")]
    public Animator animator;
    public SpriteRenderer spriteRenderer;
    public Rigidbody2D rb;
    
    // Changement : On garde une référence au Script Player, pas juste au Transform
    [SerializeField] private Player player;

    [Header("Mouvement & Dash")]
    public float runSpeed = 8.0f;       
    public float dashSpeed = 25.0f;     
    public float dashDuration = 0.2f;   
    public float dashCooldown = 3.0f;   

    [Header("Combat & IA")]
    public float attackRange = 4.0f;    
    public float triggerDashRange = 12f; 
    
    [Header("Dégâts de Contact (Corps)")]
    public int contactDamage = 10;          
    public float contactDamageRate = 1.0f;  

    [Header("Réglages Attaque (Double Slash)")]
    public int attackDamage = 20;
    
    // IMPORTANT : Mets X à 16 ou 18 dans l'inspecteur pour couvrir gauche + centre + droite !
    public Vector2 attackBoxSize = new Vector2(16f, 6f); 
    
    // Distance visuelle des slashs (ne change plus la hitbox de dégâts)
    public float attackDistance = 5f; 
    public LayerMask playerLayer; 
    public GameObject slashVfxPrefab; 

    [Header("Durée des Animations")]
    public float attack1Duration = 0.6f; 
    public float attack2Duration = 1.5f; 

    [Header("Phase 2 : Vitesse & Shield")]
    public GameObject shieldVfxObject;      
    public GameObject damageAuraObject;     
    public float p2SpeedMultiplier = 1.5f;  
    public float p2AnimSpeed = 1.3f;        

    [Header("Effets Visuels (Hit & Death)")]
    public Color hitFlashColor = Color.white; 
    public float fadeOutDuration = 1.5f;

    // ETATS
    private bool isPhaseTwo = false;
    private bool isInvincible = false;  
    private bool isDead = false;
    private bool isBusy = false;        
    
    private float lastDashTime;
    private float lastAttackTime;
    private float lastBodyHitTime; 
    private float attackCooldownInternal = 1.5f; // J'ai renommé pour éviter conflit nom variable/header

    private Coroutine flashCoroutine;
    private Color defaultColor;
    private Vector3 initialScale; 

    protected void Start() {
        base.Start(); 

        if (!animator) animator = GetComponent<Animator>();
        if (!rb) rb = GetComponent<Rigidbody2D>();
        if (spriteRenderer) defaultColor = spriteRenderer.color;

        // Pas de gravité
        if (rb) {
            rb.gravityScale = 0f; 
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }

        // --- CORRECTION SHIELD ---
        if (shieldVfxObject) {
            shieldVfxObject.SetActive(false);
            shieldVfxObject.transform.localPosition = new Vector3(0, 0, -1f);

            Renderer[] renderers = shieldVfxObject.GetComponentsInChildren<Renderer>();
            foreach(Renderer r in renderers) {
                if(spriteRenderer) {
                    r.sortingLayerName = spriteRenderer.sortingLayerName;
                    r.sortingOrder = spriteRenderer.sortingOrder + 10; 
                }
            }
        }
        
        if (damageAuraObject) damageAuraObject.SetActive(false);

        initialScale = transform.localScale;
        initialScale.x = Mathf.Abs(initialScale.x);

        // RECHERCHE INITIALE DU PLAYER
        FindPlayerReference();
    }

    public override void Update() {
        if (isDead || isBusy) {
            if (!isBusy && rb) rb.linearVelocity = Vector2.zero;
            return;
        }

        // SECURITE : Recherche continue du joueur
        if (player == null) {
            FindPlayerReference();
            if (player == null) return;
        }

        float dist = Vector2.Distance(transform.position, player.transform.position);

        // Orientation
        float direction = (player.transform.position.x > transform.position.x) ? 1f : -1f;
        transform.localScale = new Vector3(direction * initialScale.x, initialScale.y, initialScale.z);

        // IA
        if (dist <= attackRange && Time.time >= lastAttackTime + attackCooldownInternal) {
            StartCoroutine(PerformAttackSequence());
        }
        else if (dist >= triggerDashRange && Time.time >= lastDashTime + dashCooldown) {
            StartCoroutine(PerformDashSequence());
        }
        else {
            Vector2 target = player.transform.position;
            Vector2 newPos = Vector2.MoveTowards(rb.position, target, runSpeed * Time.deltaTime);
            rb.MovePosition(newPos);
            animator.Play("Run");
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
    // HITBOX & VFX (CORRIGÉS ET SÉCURISÉS)
    // ===================================================================================
    public void CheckAttackHit() 
    {
        // 1. VISUEL : Création des deux slashs
        if (slashVfxPrefab != null)
        {
            // Slash Droite (Visuel Gauche)
            Vector2 rightPos = (Vector2)transform.position + (Vector2.left * attackDistance);
            GameObject slashRight = Instantiate(slashVfxPrefab, rightPos, Quaternion.identity);
            slashRight.transform.position = new Vector3(rightPos.x, rightPos.y, -1f);
            Destroy(slashRight, 1.0f);

            // Slash Gauche (Visuel Droite)
            Vector2 leftPos = (Vector2)transform.position + (Vector2.right * attackDistance);
            GameObject slashLeft = Instantiate(slashVfxPrefab, leftPos, Quaternion.identity);
            slashLeft.transform.position = new Vector3(leftPos.x, leftPos.y, -1f);
            
            // Flip
            Vector3 scale = slashLeft.transform.localScale;
            scale.x *= -1; 
            slashLeft.transform.localScale = scale;
            
            Destroy(slashLeft, 1.0f);
        }

        // 2. DEGATS : Zone centrée sur le BOSS
        Collider2D[] hits = Physics2D.OverlapBoxAll(transform.position, attackBoxSize, 0f, playerLayer);

        foreach (Collider2D hit in hits) 
        {
            // --- MODIFICATION ICI : On cherche spécifiquement le Player ---
            Player targetPlayer = hit.GetComponent<Player>();
            
            if (targetPlayer != null) 
            {
                Debug.Log("BOSS SPEED TOUCHE : " + targetPlayer.name);
                targetPlayer.dealDammage(attackDamage);
            }
        }
    }

    // ===================================================================================
    // SEQUENCES DE COMBAT
    // ===================================================================================

    IEnumerator PerformDashSequence() {
        isBusy = true;
        lastDashTime = Time.time;
        rb.linearVelocity = Vector2.zero;

        animator.Play("Idle");
        spriteRenderer.color = Color.cyan; 
        yield return new WaitForSeconds(0.3f);
        spriteRenderer.color = defaultColor;

        if (player == null) { isBusy = false; yield break; }

        Vector2 dashDir = (player.transform.position - transform.position).normalized;

        animator.Play("Dash");
        float startTime = Time.time;
        while(Time.time < startTime + dashDuration) {
            rb.linearVelocity = dashDir * dashSpeed; 
            yield return null;
        }
        rb.linearVelocity = Vector2.zero;
        
        // Sécurité si le joueur a disparu pendant le dash
        if(player != null) {
            float distAfterDash = Vector2.Distance(transform.position, player.transform.position);
            if (distAfterDash <= attackRange + 1.0f) {
                yield return StartCoroutine(PerformAttackSequence());
            } else {
                yield return new WaitForSeconds(0.2f); 
                isBusy = false;
            }
        } else {
            isBusy = false;
        }
    }

    IEnumerator PerformAttackSequence() {
        isBusy = true;
        lastAttackTime = Time.time;
        rb.linearVelocity = Vector2.zero;

        bool isAttack1 = (Random.value > 0.5f);
        string animName = isAttack1 ? "Attack1" : "Attack2";
        float currentDuration = isAttack1 ? attack1Duration : attack2Duration;

        if (isPhaseTwo) ToggleShield(true);

        animator.Play(animName);
        yield return new WaitForSeconds(currentDuration / animator.speed); 

        if (isPhaseTwo) ToggleShield(false);
        isBusy = false;
    }

    void ToggleShield(bool state) {
        isInvincible = state;
        if (shieldVfxObject) shieldVfxObject.SetActive(state);
    }

    // ===================================================================================
    // DÉGÂTS CONTACT (Corps à Corps passif)
    // ===================================================================================

    private void OnCollisionStay2D(Collision2D collision) {
        if (isDead) return;
        
        if (collision.gameObject.CompareTag("Player")) {
            if (Time.time >= lastBodyHitTime + contactDamageRate) {
                
                // --- MODIFICATION ICI : On cherche spécifiquement le Player ---
                Player targetPlayer = collision.gameObject.GetComponent<Player>();
                
                if (targetPlayer != null) {
                    targetPlayer.dealDammage(contactDamage);
                    lastBodyHitTime = Time.time; 
                }
            }
        }
    }

    // ===================================================================================
    // GESTION VIE & PHASE 2
    // ===================================================================================

    public override void dealDammage(int damage) {
        if (isDead) return;
        if (isInvincible) return; 

        base.dealDammage(damage); 

        if (spriteRenderer && gameObject.activeInHierarchy && pv > 0) {
            if (flashCoroutine != null) StopCoroutine(flashCoroutine);
            flashCoroutine = StartCoroutine(HitFlashRoutine());
        }

        if (!isPhaseTwo && pv <= pv_max * 0.5f) StartCoroutine(ActivatePhaseTwo());
        if (pv <= 0 && !isDead) Die();
    }

    IEnumerator HitFlashRoutine() {
        spriteRenderer.color = hitFlashColor;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.color = defaultColor;
    }

    IEnumerator ActivatePhaseTwo() {
        isPhaseTwo = true;
        isBusy = true; 
        rb.linearVelocity = Vector2.zero;
        animator.Play("Idle"); 
        for(int i=0; i<3; i++) {
            spriteRenderer.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            spriteRenderer.color = defaultColor;
            yield return new WaitForSeconds(0.1f);
        }
        runSpeed *= p2SpeedMultiplier;
        dashSpeed *= p2SpeedMultiplier;
        animator.speed = p2AnimSpeed;
        if (damageAuraObject) damageAuraObject.SetActive(true);
        isBusy = false;
    }

    void Die() {
        isDead = true;
        rb.linearVelocity = Vector2.zero;
        if (shieldVfxObject) shieldVfxObject.SetActive(false);
        if (damageAuraObject) damageAuraObject.SetActive(false);
        spriteRenderer.color = defaultColor; 
        StartCoroutine(DeathSequence());
    }

    IEnumerator DeathSequence() {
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
        Destroy(gameObject);
    }

    void OnDrawGizmosSelected() {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, triggerDashRange);

        // Visualisation de la Hitbox (Centrée sur le boss)
        Gizmos.color = Color.blue; 
        Gizmos.DrawWireCube(transform.position, attackBoxSize);
    }
}