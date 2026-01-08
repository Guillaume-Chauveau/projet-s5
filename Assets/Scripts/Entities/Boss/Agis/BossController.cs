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
    
    [Header("Réglages Rythme & Difficulté")]
    public float timeBetweenAttacks = 0.6f; 
    public float timeBetweenAttacksP2 = 0.3f; // Très rapide en P2
    
    public bool isClone = false; 
    public float damageMultiplier = 1f;

    [Header("Réglages Téléportation")]
    public float minTeleportDistance = 7.0f;  // Force le boss à aller loin
    public float maxTeleportDistance = 15.0f; // Max distance dans l'arène

    [Header("Réglages Projectile (Attaque 4)")]
    public float projectileSpeed = 12f; 
    public float burstDelay = 0.25f; // Temps entre les tirs de la rafale

    [Header("Prefabs")]
    public GameObject smallZonePrefab; // Attaque 1
    public GameObject bigZonePrefab;   // Attaque 4 (Projectile)
    public GameObject clonePrefab;     // Attaque 3
    public GameObject healVFX;         // Attaque 2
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
    // VERROU CRUCIAL : Empêche l'Idle de couper une attaque en cours
    private bool isActionInProgress = false; 

    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private Collider2D col;
    private Coroutine flashCoroutine;
    private Color defaultColor = Color.white;

    protected void Start() {
        // --- SECURITÉ ANTI-BUG JOUEUR ---
        // Si ce script est attaché par erreur au joueur, il se désactive immédiatement
        // pour éviter de bloquer les déplacements du joueur.
        if (gameObject.CompareTag("Player")) {
            Debug.LogError("ATTENTION ! Le script 'BossController' est attaché au JOUEUR. Veuillez le retirer dans l'inspecteur.");
            Rigidbody2D r = GetComponent<Rigidbody2D>();
            if (r) r.bodyType = RigidbodyType2D.Dynamic; // On libère la physique du joueur
            this.enabled = false; 
            return;
        }
        // --------------------------------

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

        // Configuration visuelle du Clone
        if (isClone) {
            defaultColor = new Color(0.4f, 0.5f, 1f, 1f); // Teinte Bleue
            timeBetweenAttacks = 1.0f; 
        }
        if (spriteRenderer) spriteRenderer.color = defaultColor;

        // Configuration automatique de l'arène si non définie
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

        // Si une attaque est en cours, on ne joue pas la logique par défaut (Entity)
        if (!isActionInProgress) {
            base.Update();
        }

        // Stabilisation physique (Force l'arrêt du mouvement résiduel)
        if (rb != null) rb.linearVelocity = Vector2.zero;
        HandleSeparation();
    }

    // ===================================================================================
    // GESTION DÉGÂTS & PHASE 2
    // ===================================================================================

    public override void dealDammage(int dammage) {
        if (isInvincible || isTeleporting || isDead) return;
        
        pv -= dammage;

        if (spriteRenderer && gameObject.activeInHierarchy) {
            if (flashCoroutine != null) StopCoroutine(flashCoroutine);
            flashCoroutine = StartCoroutine(HighContrastFlash());
        }

        // TRIGGER PHASE 2
        if (!isClone && !isPhaseTwo && pv <= (pv_max * 0.5f)) {
            isPhaseTwo = true;
            Debug.Log("--- PHASE 2 : APOCALYPSE ---");
            
            // Dégâts multipliés par 2.5 (Très punitif !)
            damageMultiplier = 2.5f; 
            timeBetweenAttacks = timeBetweenAttacksP2; 
        }

        if (pv <= 0) {
            pv = 0;
            if(!isDead) StartCoroutine(DeathSequence());
        }
    }

    IEnumerator HighContrastFlash() {
        spriteRenderer.color = Color.yellow; 
        yield return new WaitForSeconds(0.05f);
        spriteRenderer.color = Color.red; 
        yield return new WaitForSeconds(0.05f);
        spriteRenderer.color = Color.yellow; 
        yield return new WaitForSeconds(0.05f);
        spriteRenderer.color = defaultColor;
    }

    // ===================================================================================
    // BOUCLE DE COMBAT (IA)
    // ===================================================================================

    IEnumerator CombatLoop() {
        yield return new WaitForSeconds(0.5f);

        while (!isDead) {
            if (isTeleporting) { yield return null; continue; }

            float waitTime = isPhaseTwo ? timeBetweenAttacksP2 : timeBetweenAttacks;
            yield return new WaitForSeconds(waitTime);

            if (isTeleporting || isDead) continue;

            // --- LOGIQUE TÉLÉPORTATION ---
            float tpChance = 0f;
            if (isClone) {
                tpChance = 0.20f; // Les clones se téléportent parfois (20%)
            } else {
                tpChance = isPhaseTwo ? 0.35f : 0.25f; // Le boss se téléporte souvent
            }

            if (Random.value < tpChance) {
                yield return TeleportSequence();
            }
            else 
            {
                // Choix de l'attaque
                int attackChoice = isClone ? Random.Range(0, 3) : Random.Range(0, 4);
                // Le clone évite le soin (1) et préfère zone(0) ou projectile(2)
                if (isClone && attackChoice == 1) attackChoice = (Random.value > 0.5f) ? 0 : 2;

                switch (attackChoice) {
                    case 0: yield return PlayAnimRoutine("Agis_Attack_1"); break; // Petites Zones
                    case 1: yield return PlayAnimRoutine("Agis_Attack_2"); break; // Soin
                    case 2: yield return PlayAnimRoutine("Agis_Attack_4"); break; // Projectiles
                    case 3: yield return PlayAnimRoutine("Agis_Attack_3"); break; // Invocation Clones
                }
            }
        }
    }

    // ===================================================================================
    // EVENTS D'ANIMATION (Déclenchés par l'Animator)
    // ===================================================================================

    public void AE_Attack1_Trigger() {
        if(!isDead) StartCoroutine(Logic_SmallZonesSequence());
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
            StartCoroutine(SpawnCloneRoutine());
        }
    }

    public void AE_Attack4_SpawnTracking() {
        if(isDead || !bigZonePrefab) return;
        StartCoroutine(Logic_ShootProjectiles());
    }

    // ===================================================================================
    // LOGIQUES D'ATTAQUES DÉTAILLÉES
    // ===================================================================================

    // --- CLONES ---
    IEnumerator SpawnCloneRoutine() {
        Vector2 spawnPos = GetSmartSpawnPosition(true);
        if(clonePrefab) {
            GameObject clone = Instantiate(clonePrefab, spawnPos, Quaternion.identity);
            BossController cloneAI = clone.GetComponent<BossController>();
            if (cloneAI) {
                cloneAI.isClone = true; 
                cloneAI.damageMultiplier = 0.2f; // Dégâts réduits pour le clone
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
        yield return null;
    }

    // --- PROJECTILES (RAFALE 3 COUPS) ---
    IEnumerator Logic_ShootProjectiles() {
        // En Phase 2 : Rafale de 3 tirs
        int shotCount = isPhaseTwo ? 3 : 1;

        for (int i = 0; i < shotCount; i++) {
            if (isDead) break;

            GameObject proj = Instantiate(bigZonePrefab, transform.position, Quaternion.identity);
            
            // Configuration Logique (Dégâts)
            BossZone zoneScript = proj.GetComponent<BossZone>();
            if (zoneScript) {
                float duration = 4.0f;
                string effect = isPhaseTwo ? "RandomEffect" : "";
                zoneScript.SetupTracking(player, duration, effect);
                // Dégâts de base 45 * 2.5 (P2) = ~112 Dégâts
                zoneScript.SetDamage(Mathf.RoundToInt(45 * damageMultiplier));
            }

            // Configuration Physique (Mouvement)
            Rigidbody2D projRb = proj.GetComponent<Rigidbody2D>();
            if (projRb && player != null) {
                Vector2 dir = (player.position - transform.position).normalized;
                projRb.linearVelocity = dir * projectileSpeed;
                
                // Rotation vers le joueur
                float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                proj.transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
            }

            if (i < shotCount - 1) yield return new WaitForSeconds(burstDelay);
        }
    }

    // --- ZONES AU SOL (PRÉCISION) ---
    IEnumerator Logic_SmallZonesSequence() {
        int count = isPhaseTwo ? 8 : 4;
        float delay = isPhaseTwo ? 0.08f : 0.15f; 

        for (int i = 0; i < count; i++) {
            if(player == null || isDead) break;

            // Rayon serré pour obliger à bouger (1.2m en P2)
            float currentRadius = isPhaseTwo ? 1.2f : 2.0f;
            
            // La première zone (i==0) vise PILE sur le joueur
            Vector2 offset = (i == 0) ? Vector2.zero : (Random.insideUnitCircle * currentRadius);
            
            Vector2 pos = (Vector2)player.position + offset;
            pos.x = Mathf.Clamp(pos.x, arenaMin.x, arenaMax.x);
            pos.y = Mathf.Clamp(pos.y, arenaMin.y, arenaMax.y);

            if(smallZonePrefab) {
                GameObject zone = Instantiate(smallZonePrefab, pos, Quaternion.identity);
                BossZone zoneScript = zone.GetComponent<BossZone>();
                // Dégâts de base 25 * 2.5 (P2) = ~62 Dégâts
                if(zoneScript) zoneScript.SetDamage(Mathf.RoundToInt(25 * damageMultiplier));
            }
            yield return new WaitForSeconds(delay);
        }
    }

    // --- TÉLÉPORTATION ---
    IEnumerator TeleportSequence() {
        isTeleporting = true;
        isInvincible = true;
        if(col) col.enabled = false;

        // Le boss en P2 se téléporte 3 fois. Le clone ou le boss P1 ne le fait qu'1 fois.
        int teleportCount = (isPhaseTwo && !isClone) ? 3 : 1;

        for (int i = 0; i < teleportCount; i++) {
            yield return PlayAnimRoutine("Agis_Teleport_Out");
            
            // Calcul nouvelle position (Loin du point précédent)
            transform.position = GetSmartSpawnPosition(false);
            
            yield return null; 
            yield return PlayAnimRoutine("Agis_Teleport_In");

            if (i < teleportCount - 1) yield return new WaitForSeconds(0.1f);
        }
        
        ResetCombatState();
    }

    // ===================================================================================
    // SYSTÈME D'ANIMATION (SÉCURISÉ)
    // ===================================================================================

    IEnumerator PlayAnimRoutine(string stateName) {
        if (animator) {
            // Verrouillage
            isActionInProgress = true;
            
            animator.Play(stateName, 0, 0f);
            yield return new WaitForSeconds(0.1f); 

            // Calcul durée
            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            float duration = stateInfo.length;
            if (duration < 0.2f) duration = 0.8f; 

            yield return new WaitForSeconds(duration);
            
            // Déverrouillage
            isActionInProgress = false;
        }
        else {
            yield return new WaitForSeconds(1.0f);
        }
    }

    // ===================================================================================
    // OUTILS & CALCULS
    // ===================================================================================

    Vector2 GetSmartSpawnPosition(bool focusOnPlayer) {
        Vector2 centerPoint = (focusOnPlayer && player != null) ? (Vector2)player.position : (Vector2)transform.position;
        if (!focusOnPlayer) centerPoint = new Vector2((arenaMin.x + arenaMax.x)/2, (arenaMin.y + arenaMax.y)/2);

        // Utilisation du Min/Max Distance pour forcer un grand déplacement
        Vector2 randomOffset = Random.insideUnitCircle.normalized * Random.Range(minTeleportDistance, maxTeleportDistance);
        
        Vector2 potentialPos = centerPoint + randomOffset;
        potentialPos.x = Mathf.Clamp(potentialPos.x, arenaMin.x, arenaMax.x);
        potentialPos.y = Mathf.Clamp(potentialPos.y, arenaMin.y, arenaMax.y);

        return potentialPos;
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