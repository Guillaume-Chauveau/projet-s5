using System.Collections;
using UnityEngine;

public class SpeedBossController : Entity 
{
    [Header("Configuration VITALES")]
    public Animator animator;
    public Transform player;
    public SpriteRenderer spriteRenderer;
    public Rigidbody2D rb;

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
    private float attackCooldown = 1.5f;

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
            // On force le Z à -1 pour être sûr qu'il soit devant le sprite du boss
            shieldVfxObject.transform.localPosition = new Vector3(0, 0, -1f);

            Renderer[] renderers = shieldVfxObject.GetComponentsInChildren<Renderer>();
            foreach(Renderer r in renderers) {
                if(spriteRenderer) {
                    r.sortingLayerName = spriteRenderer.sortingLayerName;
                    // On force un ordre très élevé pour passer devant tout
                    r.sortingOrder = spriteRenderer.sortingOrder + 10; 
                }
            }
        }
        
        if (damageAuraObject) damageAuraObject.SetActive(false);

        initialScale = transform.localScale;
        initialScale.x = Mathf.Abs(initialScale.x);
    }

    public override void Update() {
        if (isDead || isBusy || player == null) {
            if (!isBusy && rb) rb.linearVelocity = Vector2.zero;
            return;
        }

        float dist = Vector2.Distance(transform.position, player.position);

        // Orientation
        float direction = (player.position.x > transform.position.x) ? 1f : -1f;
        transform.localScale = new Vector3(direction * initialScale.x, initialScale.y, initialScale.z);

        // IA
        if (dist <= attackRange && Time.time >= lastAttackTime + attackCooldown) {
            StartCoroutine(PerformAttackSequence());
        }
        else if (dist >= triggerDashRange && Time.time >= lastDashTime + dashCooldown) {
            StartCoroutine(PerformDashSequence());
        }
        else {
            Vector2 target = player.position;
            Vector2 newPos = Vector2.MoveTowards(rb.position, target, runSpeed * Time.deltaTime);
            rb.MovePosition(newPos);
            animator.Play("Run");
        }
    }

    // ===================================================================================
    // HITBOX & VFX (CORRIGÉS)
    // ===================================================================================
    public void CheckAttackHit() 
    {
        // 1. VISUEL : Création des deux slashs
        if (slashVfxPrefab != null)
        {
            // --- SLASH "DROITE" (Inversé -> On le met à Gauche visuelle) ---
            // On utilise Vector2.left ici pour corriger ton inversion
            Vector2 rightPos = (Vector2)transform.position + (Vector2.left * attackDistance);
            GameObject slashRight = Instantiate(slashVfxPrefab, rightPos, Quaternion.identity);
            
            // Force Z devant
            slashRight.transform.position = new Vector3(rightPos.x, rightPos.y, -1f);
            
            // Si ce slash apparaît maintenant à gauche, il faut peut-être le flipper ?
            // Essaie sans le flip d'abord. Si il est à l'envers, décommente les 3 lignes ci-dessous :
            /*
            Vector3 scaleR = slashRight.transform.localScale;
            scaleR.x *= -1; 
            slashRight.transform.localScale = scaleR;
            */
            
            Destroy(slashRight, 1.0f);

            // --- SLASH "GAUCHE" (Inversé -> On le met à Droite visuelle) ---
            // On utilise Vector2.right ici
            Vector2 leftPos = (Vector2)transform.position + (Vector2.right * attackDistance);
            GameObject slashLeft = Instantiate(slashVfxPrefab, leftPos, Quaternion.identity);
            
            // Force Z devant
            slashLeft.transform.position = new Vector3(leftPos.x, leftPos.y, -1f);

            // Gestion du sens (Flip)
            // Comme on l'a changé de côté, on inverse aussi la logique du flip
            Vector3 scale = slashLeft.transform.localScale;
            scale.x *= -1; 
            slashLeft.transform.localScale = scale;
            
            Destroy(slashLeft, 1.0f);
        }

        // 2. DEGATS : Zone centrée sur le BOSS
        Collider2D[] hits = Physics2D.OverlapBoxAll(transform.position, attackBoxSize, 0f, playerLayer);

        foreach (Collider2D hit in hits) 
        {
            if (hit.CompareTag("Player")) 
            {
                Entity playerEntity = hit.GetComponent<Entity>();
                if (playerEntity != null) playerEntity.dealDammage(attackDamage);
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

        Vector2 dashDir = (player.position - transform.position).normalized;

        animator.Play("Dash");
        float startTime = Time.time;
        while(Time.time < startTime + dashDuration) {
            rb.linearVelocity = dashDir * dashSpeed; 
            yield return null;
        }
        rb.linearVelocity = Vector2.zero;
        
        float distAfterDash = Vector2.Distance(transform.position, player.position);
        if (distAfterDash <= attackRange + 1.0f) {
            yield return StartCoroutine(PerformAttackSequence());
        } else {
            yield return new WaitForSeconds(0.2f); 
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
                Entity playerEntity = collision.gameObject.GetComponent<Entity>();
                if (playerEntity != null) {
                    playerEntity.dealDammage(contactDamage);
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