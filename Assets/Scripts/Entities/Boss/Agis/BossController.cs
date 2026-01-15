using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//Sobieszuk Adam
//Guillaume Chauveau
public class BossController : Entity {

    [Header("Configuration VITALES")]
    public Animator animator; 
    public Transform player;
    
    [Header("Réglages")]
    public float timeBetweenAttacks = 2.0f;
    public bool isClone = false; 
    public float damageMultiplier = 1f;

    [Header("Prefabs")]
    public GameObject smallZonePrefab; 
    public GameObject bigZonePrefab;   
    public GameObject clonePrefab;     
    public GameObject healVFX;         
    public GameObject minionPrefab;    

    [Header("Paramètres")]
    public int minionCount = 4;        
    public Vector2 arenaMin;
    public Vector2 arenaMax;

    private bool isPhaseTwo = false;
    private bool isInvincible = false;
    private bool isTeleporting = false; 
    private Rigidbody2D rb;
    private float freezeTimer = 0f;
    private float storedAnimSpeed = 1f;

    // MAINTENANT UTILISÉ POUR SYNCHRONISER LA BOUCLE DE COMBAT AVEC L'ANIMATION
    private bool isAttacking = false; 

    protected void Start() {
        base.Start(); 

        if (!animator) animator = GetComponent<Animator>();
        if (!animator) animator = GetComponentInChildren<Animator>();

        rb = GetComponent<Rigidbody2D>();
        if (rb) {
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.linearVelocity = Vector2.zero;
            rb.gravityScale = 0f;
        }

        // Sécurité si le joueur n'est pas assigné (en phase de test)
        if (player == null) {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

        StartCoroutine(CombatLoop());
    }

    protected void Update() {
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
        base.Update();
        // S'assurer que le boss ne bouge pas s'il est Kinematic
        if (rb != null) rb.linearVelocity = Vector2.zero;
    }

    public void dealDammage(int dammage) {
        if (isInvincible || isTeleporting) return;
        base.dealDammage(dammage);

        // Transition Phase 2 à 50% de PV Max
        if (!isClone && !isPhaseTwo && pv <= pv_max * 0.5f) {
            StartCoroutine(TransitionToPhaseTwo());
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
            yield return new WaitForSeconds(0.1f);
        }

        yield return PlayAnimRoutine("Agis_Teleport_Out", 1.5f);
        
        isHidden = true;
        spriteRenderer.enabled = false;
        col.enabled = false;
        rb.simulated = false;

        while (activeClonesScripts.Count > 0) {
            activeClonesScripts.RemoveAll(clone => clone == null || clone.isDead);
            yield return new WaitForSeconds(0.2f); 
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
                cloneAI.player = this.player; // Passage de la référence Player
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

            // Attente entre les attaques
            yield return new WaitForSeconds(timeBetweenAttacks);
            float waitTime = isPhaseTwo ? timeBetweenAttacksP2 : timeBetweenAttacks;
            yield return SmartWait(waitTime);

            if (isTeleporting || isDead || isHidden) continue;

            float tpChance = 0f;
            if (isClone) tpChance = 0.20f; 
            else tpChance = isPhaseTwo ? 0.35f : 0.25f; 

            if (Random.value < tpChance) {
                ForceClearVFX(); 
                yield return TeleportSequence();
            }

            if (isTeleporting || isInvincible) continue;

            // Choix Attaque
            int attackChoice = isClone ? Random.Range(0, 3) : Random.Range(0, 3);
            // Sécurité pour les clones qui n'ont pas l'Attack 1 (zone) en Phase 1
            if (isClone && attackChoice == 1) attackChoice = (Random.value > 0.5f) ? 0 : 2; 

            // Lancement de l'animation et marquage de début d'attaque
            isAttacking = true;
            switch (attackChoice) {
                case 0: // Attack 1: Small Zones
                    if(animator) animator.Play("Agis_Attack_1", 0);
                    break;
                case 1: // Attack 2: Heal/Invincibility (Boss Principal uniquement)
                    if(animator) animator.Play("Agis_Attack_2", 0);
                    break;
                case 2: // Attack 4: Tracking Zone
                    if(animator) animator.Play("Agis_Attack_4", 0);
                    break;
                case 3: // Attack 3: Spawn Clone (Boss Principal uniquement)
                    if(animator) animator.Play("Agis_Attack_3", 0);
                    break;
            }

            // SYNCHRONISATION CLÉ: Attend que l'Animation Event AE_Attack_End soit appelé
            float startTime = Time.time;
            // On attend au maximum 5 secondes pour la fin de l'attaque
            // On attend au maximum 5 secondes pour la fin de l'attaque
            // yield return new WaitUntil(() => !isAttacking || Time.time > startTime + 5.0f);
            
            // Nouvelle logique plus robuste :
            yield return new WaitForSeconds(0.1f); // Laisser le temps à la transition de se faire
            
            while (isAttacking) {
                // 1. Timeout de sécurité
                if (Time.time > startTime + 5.0f) break;

                // 2. Backup : Detection de fin d'animation via code si l'Event manque
                if (animator) {
                    AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
                    // Si l'animation est finie (>= 100%) et qu'on n'est pas en transition
                    if (stateInfo.normalizedTime >= 1.0f && !animator.IsInTransition(0)) {
                        isAttacking = false;
                    }
                }
                yield return null;
            }

            // Sécurité contre le blocage :
            if (isAttacking)
            {
                Debug.LogWarning("ATTENTION: L'Animation Event AE_Attack_End n'a pas été appelé (ou animation trop longue). Forçage de la fin d'attaque.");
                isAttacking = false;
            }
        }
    }

    // ===================================================================================
    //  ANIMATION EVENTS (AE_)
    //  Ces fonctions DOIVENT être liées aux animations dans l'éditeur Unity
    // ===================================================================================

    // AE à placer au moment où le boss frappe/lève le bras (début de l'effet)
    public void AE_Attack1_Trigger() {
        StartCoroutine(Logic_SmallZonesSequence());
    }

    // AE à placer au moment de l'éclat de lumière (fin du cast pour le soin)
    public void AE_Attack2_TriggerHeal() {
        if (isPhaseTwo) isInvincible = true; 
        
        // VFX immédiat
        if (healVFX) Instantiate(healVFX, transform.position, Quaternion.identity);
        
        // Soin
        int amount = isPhaseTwo ? 60 : 40;
        pv = Mathf.Min(pv + amount, pv_max);
        
        // Retirer l'invincibilité après 1 seconde si elle a été appliquée
        if (isPhaseTwo) Invoke("DisableInvincibility", 1.0f);
    }

    // AE à placer au moment où le clone apparaît visuellement
    public void AE_Attack3_SpawnClone() {
        int cloneCount = isPhaseTwo ? 2 : 1; 
        for(int i=0; i < cloneCount; i++) {
            // Décalage des clones pour ne pas être empilés
            Vector2 spawnPos = (Vector2)transform.position + new Vector2((i==0?-2:2), 0);
            
            if(clonePrefab) {
                GameObject clone = Instantiate(clonePrefab, spawnPos, Quaternion.identity);
                BossController cloneAI = clone.GetComponent<BossController>();
                if (cloneAI) {
                    cloneAI.isClone = true; 
                    // Les clones font moins de dégâts et ont moins de PV
                    cloneAI.damageMultiplier = 0.33f; 
                    cloneAI.pv_max = this.pv_max / 2; 
                    cloneAI.pv = cloneAI.pv_max;
                    cloneAI.player = this.player; 
                    // Assurer que l'Animator est correctement assigné au clone
                    cloneAI.animator = clone.GetComponent<Animator>();
                    if(!cloneAI.animator) cloneAI.animator = clone.GetComponentInChildren<Animator>();
                }
            }
        }
    }

    // AE à placer au moment où le boss lance le projectile/la marque
    public void AE_Attack4_SpawnTracking() {
        if(bigZonePrefab && player != null) {
            // Spawn de la zone à la position du boss (elle se dirigera vers le joueur)
            GameObject zone = Instantiate(bigZonePrefab, transform.position, Quaternion.identity);
            BossZone zoneScript = zone.GetComponent<BossZone>();
            if (zoneScript) {
                float duration = isPhaseTwo ? 5.0f : 3.0f;
                string effect = "";
                if (isPhaseTwo) {
                    string[] effects = { "Poison", "Gel", "Brulure", "Paralysie" };
                    effect = effects[Random.Range(0, effects.Length)];
                }
                // SetupTracking initie le suivi du joueur et définit le délai d'explosion
                zoneScript.SetupTracking(player, duration, effect);
                zoneScript.SetDamage(Mathf.RoundToInt(20 * damageMultiplier));
            }
        }
    }

    // NOUVEL EVENT ESSENTIEL
    // À placer à la TOUTE DERNIÈRE FRAME de CHAQUE animation d'attaque (1, 2, 3, 4)
    public void AE_Attack_End() {
        isAttacking = false;
    }

    // Events utilitaires pour la téléportation
    public void AE_Teleport_Vanish() {
        Collider2D col = GetComponent<Collider2D>();
        if(col) col.enabled = false;
        // Optionnel : Jouer un son "Poof"
    }

    public void AE_Teleport_Appear() {
        Collider2D col = GetComponent<Collider2D>();
        if(col) col.enabled = true;
        // Optionnel : Jouer un son "Tadaa"
    }

    // ===================================================================================
    // LOGIQUE INTERNE
    // ===================================================================================

    private void DisableInvincibility() {
        isInvincible = false;
    }

    // Lancée par l'Event AE_Attack1_Trigger
    IEnumerator Logic_SmallZonesSequence() {
        int count = isPhaseTwo ? 6 : 3;
        for (int i = 0; i < count; i++) {
            if(player == null) break; 

            // Position autour du joueur
            Vector2 pos = (Vector2)player.position + Random.insideUnitCircle * 3f;
            
            if(smallZonePrefab) {
                GameObject zone = Instantiate(smallZonePrefab, pos, Quaternion.identity);
                BossZone zoneScript = zone.GetComponent<BossZone>();
                if(zoneScript) zoneScript.SetDamage(Mathf.RoundToInt(10 * damageMultiplier));
            }
            yield return new WaitForSeconds(0.2f);
            yield return SmartWait(delay);
        }
    }

    // ===================================================================================
    // TRANSITIONS
    // ===================================================================================

    IEnumerator TransitionToPhaseTwo() {
        isPhaseTwo = true;
        isInvincible = true;
        isTeleporting = true; 

        if(animator) animator.Play("Agis_Teleport_Out",0); 
        yield return new WaitForSeconds(1f); 

        // Téléportation hors de l'arène
        Vector3 centerArena = new Vector3((arenaMin.x + arenaMax.x)/2, (arenaMin.y + arenaMax.y)/2, 0);
        transform.position = new Vector3(1000, 1000, 0); 

        // Phase des sbires (Minion Phase)
        List<GameObject> activeMinions = new List<GameObject>();
        for (int i = 0; i < minionCount; i++) {
            Vector2 spawnPos = (Vector2)centerArena + Random.insideUnitCircle * 3f;
            if(minionPrefab) {
                GameObject minion = Instantiate(minionPrefab, spawnPos, Quaternion.identity);
                activeMinions.Add(minion);
            }
        }
        
        // Attend que tous les sbires soient détruits (ou null)
        yield return new WaitUntil(() => {
            activeMinions.RemoveAll(minion => minion == null);
            return activeMinions.Count == 0;
        });

        // Retour dans l'arène
        transform.position = centerArena; 
        if(animator) animator.Play("Agis_Teleport_In",0);
        yield return new WaitForSeconds(1f); 
        
        Collider2D col = GetComponent<Collider2D>();
        if(col) col.enabled = true;

        isInvincible = false;
        isTeleporting = false; 
    }

    IEnumerator TeleportSequence() {
        isTeleporting = true;
        
        if(animator) animator.Play("Agis_Teleport_Out",0);
        yield return new WaitForSeconds(0.8f); 
        
        // S'assurer que le collider est désactivé
        Collider2D col = GetComponent<Collider2D>();
        if(col) col.enabled = false;

        // Nouvelle position aléatoire
        Vector2 targetPos = new Vector2(
            Random.Range(arenaMin.x, arenaMax.x),
            Random.Range(arenaMin.y, arenaMax.y)
        );
        transform.position = targetPos;

        if(animator) animator.Play("Agis_Teleport_In");
        yield return new WaitForSeconds(0.8f); 

        if(col) col.enabled = true;
        isTeleporting = false;
    }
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
}