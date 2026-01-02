using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossController : Entity {

    [Header("Configuration VITALES")]
    public Animator animator; 
    public Transform player;

    [Header("Anti-Superposition")]
    public float separationRadius = 1.5f;
    public float separationSpeed = 2.0f;  
    
    [Header("Réglages")]
    // MODIF 1 : Temps par défaut réduit (C'était 2.0f)
    public float timeBetweenAttacks = 0.8f; 
    public bool isClone = false; 
    public float damageMultiplier = 1f;

    [Header("Prefabs")]
    public GameObject smallZonePrefab; 
    public GameObject bigZonePrefab;   
    public GameObject clonePrefab;     
    public GameObject healVFX;         
    public GameObject minionPrefab;    

    [Header("Paramètres Arène (Auto si 0)")]
    public int minionCount = 4;        
    public Vector2 arenaMin;
    public Vector2 arenaMax;

    // Etats internes
    private bool isPhaseTwo = false; 
    private bool isInvincible = false;
    private bool isTeleporting = false; 
    private bool isDead = false; 
    private bool isActionInProgress = false; 

    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private Collider2D col;

    private Coroutine flashCoroutine;
    
    // MODIF 2 : On stocke la couleur de base (Blanc pour Boss, Bleu pour Clone)
    private Color defaultColor = Color.white; 

    protected void Start() {
        base.Start(); 

        if (!animator) animator = GetComponent<Animator>();
        if (!animator) animator = GetComponentInChildren<Animator>();
        
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (!spriteRenderer) spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();

        if (rb) {
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.linearVelocity = Vector2.zero;
            rb.gravityScale = 0f;
        }

        // --- GESTION COULEUR CLONE ---
        if (isClone) {
            // Teinte Bleu Sombre pour les clones
            defaultColor = new Color(0.4f, 0.5f, 1f, 1f); 
            
            // Les clones peuvent avoir un rythme légèrement différent si voulu
            timeBetweenAttacks = 1.0f; 
        }
        
        // On applique la couleur tout de suite
        if (spriteRenderer) spriteRenderer.color = defaultColor;
        // -----------------------------

        if (arenaMin == Vector2.zero && arenaMax == Vector2.zero && !isClone)
        {
            float range = 12f; 
            arenaMin = (Vector2)transform.position - new Vector2(range, range);
            arenaMax = (Vector2)transform.position + new Vector2(range, range);
        }

        if (isClone) {
            ResetCombatState();
            StartCoroutine(CombatLoop());
        } else {
            StartCoroutine(BossIntroSequence());
        }
    }

    public override void Update() { 
        if (isDead) return;

        if (!isActionInProgress) {
            base.Update();
        }

        if (rb != null) rb.linearVelocity = Vector2.zero;
        HandleSeparation();
    }

    // ===================================================================================
    // GESTION DÉGÂTS
    // ===================================================================================

    public override void dealDammage(int dammage) {
        if (isInvincible || isTeleporting || isDead) return;
        
        pv -= dammage;

        if (spriteRenderer && gameObject.activeInHierarchy) {
            if (flashCoroutine != null) StopCoroutine(flashCoroutine);
            flashCoroutine = StartCoroutine(HighContrastFlash());
        }

        // --- PHASE 2 ---
        if (!isClone && !isPhaseTwo && pv <= (pv_max * 0.5f)) {
            isPhaseTwo = true;
            Debug.Log("--- PHASE 2 (ENRAGÉ) ---");
            damageMultiplier = 1.2f; 
            
            // MODIF 1 : Vitesse d'attaque extrême en phase 2
            timeBetweenAttacks = 0.4f; 
        }

        if (pv <= 0) {
            pv = 0;
            if(!isDead) StartCoroutine(DeathSequence());
        }
    }

    IEnumerator HighContrastFlash() {
        // Stroboscope Jaune/Rouge pour la visibilité
        spriteRenderer.color = Color.yellow; 
        yield return new WaitForSeconds(0.05f);
        spriteRenderer.color = Color.red; 
        yield return new WaitForSeconds(0.05f);
        spriteRenderer.color = Color.yellow; 
        yield return new WaitForSeconds(0.05f);
        
        // MODIF 2 : On revient à la "defaultColor" (Bleu si clone, Blanc si Boss)
        // et non pas à Color.white en dur.
        spriteRenderer.color = defaultColor;
    }

    // ===================================================================================
    // TÉLÉPORTATION
    // ===================================================================================

    IEnumerator TeleportSequence() {
        isTeleporting = true;
        isInvincible = true;
        if(col) col.enabled = false;

        int teleportCount = isPhaseTwo ? 3 : 1;

        for (int i = 0; i < teleportCount; i++) {
            yield return PlayAnimRoutine("Agis_Teleport_Out");
            transform.position = GetSmartSpawnPosition(false);
            yield return null; 
            yield return PlayAnimRoutine("Agis_Teleport_In");

            if (i < teleportCount - 1) yield return new WaitForSeconds(0.1f); // TP très rapide
        }
        
        ResetCombatState();
    }

    // ===================================================================================
    // ATTAQUES & LOGIQUE
    // ===================================================================================

    IEnumerator CombatLoop() {
        yield return new WaitForSeconds(0.5f); // Démarrage plus rapide

        while (!isDead) {
            if (isTeleporting) { yield return null; continue; }

            // MODIF 1 : Utilisation de la variable ajustée
            yield return new WaitForSeconds(timeBetweenAttacks);

            if (isTeleporting || isDead) continue;

            float tpChance = isPhaseTwo ? 0.35f : 0.25f;

            if (!isClone && Random.value < tpChance) {
                yield return TeleportSequence();
            }
            else 
            {
                int attackChoice = isClone ? Random.Range(0, 3) : Random.Range(0, 4);
                if (isClone && attackChoice == 1) attackChoice = (Random.value > 0.5f) ? 0 : 2;

                switch (attackChoice) {
                    case 0: yield return PlayAnimRoutine("Agis_Attack_1"); break;
                    case 1: yield return PlayAnimRoutine("Agis_Attack_2"); break;
                    case 2: yield return PlayAnimRoutine("Agis_Attack_4"); break;
                    case 3: yield return PlayAnimRoutine("Agis_Attack_3"); break;
                }
            }
        }
    }

    // --- EVENTS ANIMATION ---

    public void AE_Attack1_Trigger() {
        if(!isDead) StartCoroutine(Logic_SmallZonesSequence());
    }

    IEnumerator Logic_SmallZonesSequence() {
        int count = isPhaseTwo ? 8 : 4;
        float delay = isPhaseTwo ? 0.08f : 0.15f; // Plus rapide

        for (int i = 0; i < count; i++) {
            if(player == null || isDead) break;
            Vector2 pos = (Vector2)player.position + Random.insideUnitCircle * 3f;
            pos.x = Mathf.Clamp(pos.x, arenaMin.x, arenaMax.x);
            pos.y = Mathf.Clamp(pos.y, arenaMin.y, arenaMax.y);

            if(smallZonePrefab) {
                GameObject zone = Instantiate(smallZonePrefab, pos, Quaternion.identity);
                BossZone zoneScript = zone.GetComponent<BossZone>();
                if(zoneScript) zoneScript.SetDamage(Mathf.RoundToInt(10 * damageMultiplier));
            }
            yield return new WaitForSeconds(delay);
        }
    }

    public void AE_Attack2_TriggerHeal() {
        if(isDead) return;
        if (healVFX) Instantiate(healVFX, transform.position, Quaternion.identity);
        int amount = isPhaseTwo ? 60 : 40;
        pv = Mathf.Min(pv + amount, pv_max);
    }

    public void AE_Attack3_SpawnClone() {
        if(isDead) return;
        
        int cloneCount = isPhaseTwo ? 2 : 1; 
        
        for(int i=0; i < cloneCount; i++) {
            Vector2 spawnPos = GetSmartSpawnPosition(true);
            if(clonePrefab) {
                GameObject clone = Instantiate(clonePrefab, spawnPos, Quaternion.identity);
                BossController cloneAI = clone.GetComponent<BossController>();
                if (cloneAI) {
                    cloneAI.isClone = true; 
                    cloneAI.damageMultiplier = 0.2f; 
                    cloneAI.pv_max = Mathf.Max(1, this.pv_max / 10); 
                    cloneAI.pv = cloneAI.pv_max;
                    cloneAI.player = this.player; 
                    cloneAI.arenaMin = this.arenaMin;
                    cloneAI.arenaMax = this.arenaMax;
                    
                    cloneAI.animator = clone.GetComponent<Animator>();
                    if(!cloneAI.animator) cloneAI.animator = clone.GetComponentInChildren<Animator>();
                    
                    cloneAI.StartCoroutine(cloneAI.PlayAnimRoutine("Agis_Teleport_In"));
                }
            }
        }
    }

    public void AE_Attack4_SpawnTracking() {
        if(isDead || !bigZonePrefab) return;
        GameObject zone = Instantiate(bigZonePrefab, transform.position, Quaternion.identity);
        BossZone zoneScript = zone.GetComponent<BossZone>();
        if (zoneScript) {
            float duration = 3.0f;
            string effect = isPhaseTwo ? "RandomEffect" : "";
            zoneScript.SetupTracking(player, duration, effect);
            zoneScript.SetDamage(Mathf.RoundToInt(20 * damageMultiplier));
        }
    }

    // ===================================================================================
    // OUTILS
    // ===================================================================================

    IEnumerator PlayAnimRoutine(string stateName) {
        if (animator) {
            isActionInProgress = true;
            animator.Play(stateName, 0, 0f);
            animator.Update(0f); 
            yield return new WaitForFixedUpdate(); 

            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            if (!stateInfo.IsName(stateName) && !stateInfo.IsName("Base Layer." + stateName)) {
                 float timeout = 0.5f;
                 while (timeout > 0 && !stateInfo.IsName(stateName) && !stateInfo.IsName("Base Layer." + stateName)) {
                     timeout -= Time.deltaTime;
                     stateInfo = animator.GetCurrentAnimatorStateInfo(0);
                     yield return null;
                 }
            }
            float duration = stateInfo.length;
            if (duration < 0.1f) duration = 1.0f;
            yield return new WaitForSeconds(duration);
            isActionInProgress = false;
        }
        else {
            yield return new WaitForSeconds(1.0f);
        }
    }

    IEnumerator BossIntroSequence() {
        isInvincible = true;
        isTeleporting = true;
        isActionInProgress = true;
        if(col) col.enabled = false; 

        transform.position = GetSmartSpawnPosition(false);
        yield return PlayAnimRoutine("Agis_Teleport_In");
        
        ResetCombatState();
        StartCoroutine(CombatLoop());
    }

    void ResetCombatState() {
        isInvincible = false;
        isTeleporting = false; 
        isActionInProgress = false; 
        if(col) col.enabled = true;
        if(rb) rb.simulated = true;
    }

    public void death() { }

    IEnumerator DeathSequence() {
        isDead = true;
        isInvincible = true;
        isActionInProgress = true;
        StopAllCoroutines(); 
        
        if (col) col.enabled = false;
        if (rb) rb.simulated = false;

        Debug.Log("MORT DU BOSS");

        if(animator) {
            animator.Play("Agis_Death");
            float deathDuration = GetClipDuration("Agis_Death");
            yield return new WaitForSeconds(deathDuration);
            animator.enabled = false; 
        }

        if(GetComponent<LootBag>()) GetComponent<LootBag>().InstantiateLoot(transform.position);
        yield return new WaitForSeconds(0.5f);
        Destroy(gameObject);
    }

    float GetClipDuration(string clipName) {
        if(!animator) return 2f;
        AnimationClip[] clips = animator.runtimeAnimatorController.animationClips;
        foreach(AnimationClip clip in clips) {
            if(clip.name.Contains(clipName) || clip.name == clipName) {
                return clip.length;
            }
        }
        return 2f; 
    }

    Vector2 GetSmartSpawnPosition(bool focusOnPlayer) {
        Vector2 centerPoint = (focusOnPlayer && player != null) ? (Vector2)player.position : (Vector2)transform.position;
        if (!focusOnPlayer) centerPoint = new Vector2((arenaMin.x + arenaMax.x)/2, (arenaMin.y + arenaMax.y)/2);

        Vector2 randomOffset = Random.insideUnitCircle.normalized * Random.Range(3f, 9f);
        Vector2 potentialPos = centerPoint + randomOffset;

        potentialPos.x = Mathf.Clamp(potentialPos.x, arenaMin.x, arenaMax.x);
        potentialPos.y = Mathf.Clamp(potentialPos.y, arenaMin.y, arenaMax.y);

        return potentialPos;
    }

    void HandleSeparation() {
        if (isTeleporting || isDead || (rb != null && !rb.simulated)) return;
        Collider2D[] neighbors = Physics2D.OverlapCircleAll(transform.position, separationRadius);
        Vector2 pushVector = Vector2.zero;
        int count = 0;
        foreach (var c in neighbors) {
            if (c.transform.root == transform.root) continue;
            BossController otherBoss = c.GetComponent<BossController>();
            if (otherBoss == null) otherBoss = c.GetComponentInParent<BossController>();
            if (otherBoss != null) {
                Vector2 direction = (transform.position - otherBoss.transform.position).normalized;
                if (direction == Vector2.zero) direction = Random.insideUnitCircle.normalized;
                pushVector += direction;
                count++;
            }
        }
        if (count > 0) {
            pushVector = pushVector.normalized * separationSpeed * Time.deltaTime;
            Vector3 newPos = transform.position + (Vector3)pushVector;
            newPos.x = Mathf.Clamp(newPos.x, arenaMin.x, arenaMax.x);
            newPos.y = Mathf.Clamp(newPos.y, arenaMin.y, arenaMax.y);
            transform.position = newPos;
        }
    }

    void OnDrawGizmos() {
        Gizmos.color = new Color(1, 0, 0, 0.3f);
        Vector3 center = new Vector3((arenaMin.x + arenaMax.x)/2, (arenaMin.y + arenaMax.y)/2, 0);
        Vector3 size = new Vector3(Mathf.Abs(arenaMax.x - arenaMin.x), Mathf.Abs(arenaMax.y - arenaMin.y), 1);
        Gizmos.DrawCube(center, size);
        Gizmos.DrawWireCube(center, size);
    }
}