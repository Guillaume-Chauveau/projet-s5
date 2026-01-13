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
    public float timeBetweenAttacksP2 = 0.3f; 
    
    public bool isClone = false; 
    public float damageMultiplier = 1f;

    [Header("Phase 2 : Dynamisme")]
    public int phase2CloneCount = 3; 
    public float attackAnimSpeedP2 = 1.3f; // Vitesse augmentée en P2

    [Header("Réglages Téléportation")]
    public float minTeleportDistance = 7.0f;  
    public float maxTeleportDistance = 15.0f; 
    public float teleportAnimSpeedP2 = 2.0f; 
    
    [Header("Gestion Collision Map")]
    public LayerMask obstacleLayer; 
    public float spawnCheckRadius = 1.0f; 

    [Header("Réglages Projectile (Attaque 4)")]
    public float projectileSpeed = 12f; 
    public float projectileSpeedP2 = 22f; 
    public float burstDelay = 0.25f; 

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
    public bool isDead = false; 
    private bool isActionInProgress = false; 
    private bool isHidden = false; 

    // Variable pour traquer le VFX de soin
    private GameObject activeHealVFX;

    private float freezeTimer = 0f;
    private float storedAnimSpeed = 1f;

    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private Collider2D col;
    private Coroutine flashCoroutine;
    private Color defaultColor = Color.white;

    protected void Start() {
        if (gameObject.CompareTag("Player")) {
            Debug.LogError("ATTENTION ! Script Boss sur le Joueur !");
            Rigidbody2D r = GetComponent<Rigidbody2D>();
            if (r) r.bodyType = RigidbodyType2D.Dynamic;
            this.enabled = false; 
            return;
        }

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

        if (isClone) {
            defaultColor = new Color(0.4f, 0.5f, 1f, 1f); 
            timeBetweenAttacks = 1.0f; 
        }
        if (spriteRenderer) spriteRenderer.color = defaultColor;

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
        if (freezeTimer > 0) {
            freezeTimer -= Time.deltaTime;
            if (freezeTimer <= 0) {
                // Unfreeze
                animator.speed = storedAnimSpeed;
                if(rb) rb.simulated = true;
            } else {
                return; // Stop other update logic
            }
        }

        if (isDead) return;
        if (isHidden) return;

        if (!isActionInProgress) {
            base.Update();
        }

        if (rb != null) rb.linearVelocity = Vector2.zero;
        HandleSeparation();
    }

    // ===================================================================================
    // OUTIL DE NETTOYAGE VFX (NOUVEAU)
    // ===================================================================================
    
    // Cette fonction est appelée partout pour être sûr que le VFX ne reste jamais
    void ForceClearVFX() {
        if (activeHealVFX != null) {
            Destroy(activeHealVFX);
            activeHealVFX = null;
        }
    }

    // ===================================================================================
    // GESTION DÉGÂTS & PHASE 2
    // ===================================================================================

    public void Freeze(float duration) {
        if (isDead) return;
        if (freezeTimer <= 0) {
             storedAnimSpeed = animator.speed;
             animator.speed = 0f;
             if(rb) rb.simulated = false; 
        }
        freezeTimer = duration; 
    }

    IEnumerator SmartWait(float duration) {
        float t = 0;
        while(t < duration) {
            if(freezeTimer <= 0) { 
                t += Time.deltaTime;
            }
            yield return null;
        }
    }

    public override void dealDammage(int dammage) {
        if (isInvincible || isTeleporting || isDead || isHidden) return;
        
        pv -= dammage;

        if (spriteRenderer && gameObject.activeInHierarchy) {
            if (flashCoroutine != null) StopCoroutine(flashCoroutine);
            flashCoroutine = StartCoroutine(HighContrastFlash());
        }

        if (!isClone && !isPhaseTwo && pv <= (pv_max * 0.5f)) {
            ForceClearVFX(); // Nettoyage d'urgence avant transition
            StartCoroutine(EnterPhaseTwoSequence());
        }

        if (pv <= 0) {
            pv = 0;
            if(!isDead) StartCoroutine(DeathSequence());
        }
    }

    IEnumerator EnterPhaseTwoSequence() {
        isPhaseTwo = true;
        isInvincible = true; 
        isActionInProgress = true; 
        ForceClearVFX();

        Debug.Log("--- PHASE 2 START : DISPARITION ---");

        List<BossController> activeClonesScripts = new List<BossController>();
        for (int i = 0; i < phase2CloneCount; i++) {
            GameObject c = SpawnCloneInternal(); 
            if(c) {
                BossController bc = c.GetComponent<BossController>();
                if(bc) activeClonesScripts.Add(bc);
            }
            yield return SmartWait(0.1f);
        }

        yield return PlayAnimRoutine("Agis_Teleport_Out", 1.5f);
        
        isHidden = true;
        spriteRenderer.enabled = false;
        col.enabled = false;
        rb.simulated = false;

        while (activeClonesScripts.Count > 0) {
            activeClonesScripts.RemoveAll(clone => clone == null || clone.isDead);
            yield return SmartWait(0.2f); 
        }

        Debug.Log("--- PHASE 2 : LE RETOUR DU ROI ---");

        transform.position = GetSmartSpawnPosition(false);
        spriteRenderer.enabled = true;
        yield return PlayAnimRoutine("Agis_Teleport_In", 1.5f);
        
        isHidden = false;
        col.enabled = true;
        rb.simulated = true;
        
        damageMultiplier = 2.5f; 
        timeBetweenAttacks = timeBetweenAttacksP2; 
        
        ResetCombatState(); 
    }

    GameObject SpawnCloneInternal() {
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
                cloneAI.obstacleLayer = this.obstacleLayer;
                
                cloneAI.animator = clone.GetComponent<Animator>();
                if(!cloneAI.animator) cloneAI.animator = clone.GetComponentInChildren<Animator>();
                
                cloneAI.StartCoroutine(cloneAI.PlayAnimRoutine("Agis_Teleport_In"));
                return clone;
            }
        }
        return null;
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
    // BOUCLE DE COMBAT
    // ===================================================================================

    IEnumerator CombatLoop() {
        yield return SmartWait(0.5f);

        while (!isDead) {
            if (isTeleporting || isHidden) { yield return null; continue; }

            float waitTime = isPhaseTwo ? timeBetweenAttacksP2 : timeBetweenAttacks;
            yield return SmartWait(waitTime);

            if (isTeleporting || isDead || isHidden) continue;

            float tpChance = 0f;
            if (isClone) tpChance = 0.20f; 
            else tpChance = isPhaseTwo ? 0.35f : 0.25f; 

            if (Random.value < tpChance) {
                ForceClearVFX(); // Sécurité avant TP
                yield return TeleportSequence();
            }
            else 
            {
                int attackChoice = isClone ? Random.Range(0, 3) : Random.Range(0, 4);
                if (isClone && attackChoice == 1) attackChoice = (Random.value > 0.5f) ? 0 : 2;

                float currentAnimSpeed = (isPhaseTwo && !isClone) ? attackAnimSpeedP2 : 1.0f;

                switch (attackChoice) {
                    case 0: 
                        yield return PlayAnimRoutine("Agis_Attack_1", currentAnimSpeed); 
                        break;
                    
                    case 1: 
                        // --- CAS DU SOIN ---
                        ForceClearVFX(); // On nettoie d'anciens vfx potentiels
                        yield return PlayAnimRoutine("Agis_Attack_2", currentAnimSpeed);
                        ForceClearVFX(); // On détruit IMMÉDIATEMENT après l'anim
                        break; 
                    
                    case 2: 
                        yield return PlayAnimRoutine("Agis_Attack_4", currentAnimSpeed); 
                        break;
                    case 3: 
                        yield return PlayAnimRoutine("Agis_Attack_3", currentAnimSpeed); 
                        break;
                }
            }
        }
    }

    // ===================================================================================
    // EVENTS ANIMATIONS
    // ===================================================================================

    public void AE_Attack1_Trigger() {
        if(!isDead && !isHidden) StartCoroutine(Logic_SmallZonesSequence());
    }

    public void AE_Attack2_TriggerHeal() {
        if(isDead || isHidden) return;
        
        if (healVFX) {
            // SECURITE : Si un VFX existe déjà, on le vire avant d'en créer un autre
            ForceClearVFX(); 

            activeHealVFX = Instantiate(healVFX, transform.position, Quaternion.identity, transform);
            activeHealVFX.transform.localScale = new Vector3(3f, 3f, 1f); 
            activeHealVFX.transform.localPosition = new Vector3(0, 0, -5f);

            Renderer[] allVfxRenderers = activeHealVFX.GetComponentsInChildren<Renderer>(true);
            int bossLayerID = spriteRenderer.sortingLayerID;
            foreach (Renderer r in allVfxRenderers) {
                r.sortingLayerID = bossLayerID;
                r.sortingOrder = 2000; 
            }
        }
        
        int amount = isPhaseTwo ? 60 : 40;
        pv = Mathf.Min(pv + amount, pv_max);
    }

    public void AE_Attack3_SpawnClone() {
        if(isDead || isHidden) return;
        int cloneCount = isPhaseTwo ? 2 : 1; 
        for(int i=0; i < cloneCount; i++) {
            SpawnCloneInternal(); 
        }
    }

    public void AE_Attack4_SpawnTracking() {
        if(isDead || !bigZonePrefab || isHidden) return;
        StartCoroutine(Logic_ShootProjectiles());
    }

    // ===================================================================================
    // LOGIQUES
    // ===================================================================================

    IEnumerator Logic_ShootProjectiles() {
        int shotCount = isPhaseTwo ? 3 : 1;
        for (int i = 0; i < shotCount; i++) {
            if (isDead) break;
            GameObject proj = Instantiate(bigZonePrefab, transform.position, Quaternion.identity);
            
            BossZone zoneScript = proj.GetComponent<BossZone>();
            if (zoneScript) {
                float duration = 4.0f;
                string effect = isPhaseTwo ? "RandomEffect" : "";
                zoneScript.SetupTracking(player, duration, effect);
                zoneScript.SetDamage(Mathf.RoundToInt(45 * damageMultiplier));
            }

            Rigidbody2D projRb = proj.GetComponent<Rigidbody2D>();
            if (projRb && player != null) {
                Vector2 dir = (player.position - transform.position).normalized;
                float currentSpeed = isPhaseTwo ? projectileSpeedP2 : projectileSpeed;
                projRb.linearVelocity = dir * currentSpeed;
                float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                proj.transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
            }
            if (i < shotCount - 1) yield return SmartWait(burstDelay);
        }
    }

    IEnumerator Logic_SmallZonesSequence() {
        int count = isPhaseTwo ? 16 : 8;
        float delay = isPhaseTwo ? 0.05f : 0.10f; 

        for (int i = 0; i < count; i++) {
            if(player == null || isDead) break;
            float randomX = Random.Range(arenaMin.x, arenaMax.x);
            float randomY = Random.Range(arenaMin.y, arenaMax.y);
            Vector2 pos = new Vector2(randomX, randomY);
            pos.x = Mathf.Clamp(pos.x, arenaMin.x, arenaMax.x);
            pos.y = Mathf.Clamp(pos.y, arenaMin.y, arenaMax.y);

            if(smallZonePrefab) {
                GameObject zone = Instantiate(smallZonePrefab, pos, Quaternion.identity);
                BossZone zoneScript = zone.GetComponent<BossZone>();
                if(zoneScript) zoneScript.SetDamage(Mathf.RoundToInt(25 * damageMultiplier));
            }
            yield return SmartWait(delay);
        }
    }

    IEnumerator TeleportSequence() {
        ForceClearVFX(); // Sécurité

        isTeleporting = true;
        isInvincible = true;
        if(col) col.enabled = false;

        int teleportCount = (isPhaseTwo && !isClone) ? 3 : 1;
        float animSpeed = (isPhaseTwo && !isClone) ? teleportAnimSpeedP2 : 1.0f;

        for (int i = 0; i < teleportCount; i++) {
            yield return PlayAnimRoutine("Agis_Teleport_Out", animSpeed);
            transform.position = GetSmartSpawnPosition(false);
            yield return PlayAnimRoutine("Agis_Teleport_In", animSpeed);

            float pause = isPhaseTwo ? 0.05f : 0.2f;
            if (i < teleportCount - 1) yield return SmartWait(pause);
        }
        
        ResetCombatState();
    }

    IEnumerator PlayAnimRoutine(string stateName, float speedMultiplier = 1.0f) {
        if (animator) {
            isActionInProgress = true;
            animator.speed = speedMultiplier;
            animator.Play(stateName, 0, 0f);
            yield return SmartWait(0.05f); 

            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            float rawDuration = stateInfo.length;
            if (rawDuration < 0.1f) rawDuration = 0.5f; 
            float adjustedDuration = rawDuration / speedMultiplier;

            yield return SmartWait(adjustedDuration);
            
            animator.speed = 1.0f; 
            isActionInProgress = false;
        }
        else {
            yield return SmartWait(0.5f);
        }
    }

    Vector2 GetSmartSpawnPosition(bool focusOnPlayer) {
        Vector2 centerPoint = (focusOnPlayer && player != null) ? (Vector2)player.position : (Vector2)transform.position;
        if (!focusOnPlayer) centerPoint = new Vector2((arenaMin.x + arenaMax.x)/2, (arenaMin.y + arenaMax.y)/2);

        int attempts = 10;
        Vector2 potentialPos = Vector2.zero;
        
        for (int i = 0; i < attempts; i++) {
            Vector2 randomOffset = Random.insideUnitCircle.normalized * Random.Range(minTeleportDistance, maxTeleportDistance);
            potentialPos = centerPoint + randomOffset;
            potentialPos.x = Mathf.Clamp(potentialPos.x, arenaMin.x, arenaMax.x);
            potentialPos.y = Mathf.Clamp(potentialPos.y, arenaMin.y, arenaMax.y);

            Collider2D hit = Physics2D.OverlapCircle(potentialPos, spawnCheckRadius, obstacleLayer);
            if (hit == null) return potentialPos;
        }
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
        ForceClearVFX(); // Nettoyage final

        if (col) col.enabled = false;
        if (rb) rb.simulated = false;

        Debug.Log(isClone ? "MORT CLONE" : "MORT BOSS FINAL");

        if(animator) {
            animator.speed = 1.0f; 
            animator.Play("Agis_Death");

            // 1. Attente démarrage
            yield return new WaitForSeconds(0.1f);

            // 2. Durée réelle
            AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(0);
            float realDuration = info.length;
            if(realDuration < 0.1f) realDuration = 1.0f;

            // 3. Attente fin
            yield return new WaitForSeconds(realDuration);

            // 4. Gel sur dernière frame
            animator.speed = 0f; 
        }

        // 5. Fade Out
        float fadeTime = 1.0f;
        float elapsed = 0f;
        float startAlpha = (spriteRenderer != null) ? spriteRenderer.color.a : 1f;

        while (elapsed < fadeTime) {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(startAlpha, 0f, elapsed / fadeTime);
            if(spriteRenderer) spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, alpha);
            yield return null;
        }

        if(!isClone && GetComponent<LootBag>()) {
            GetComponent<LootBag>().InstantiateLoot(transform.position);
        }
        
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
        if (isTeleporting || isDead || isHidden || (rb != null && !rb.simulated)) return;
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
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, spawnCheckRadius);
    }
}