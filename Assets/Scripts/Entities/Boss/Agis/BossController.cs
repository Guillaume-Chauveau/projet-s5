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

        StartCoroutine(CombatLoop());
    }

    protected void Update() {
        base.Update();
        if (rb != null) rb.linearVelocity = Vector2.zero;
        HandleSeparation();
    }

    public void dealDammage(int dammage) {
        //if (isInvincible || isTeleporting) return;
        base.dealDammage(dammage);

        //if (!isClone && !isPhaseTwo && pv <= pv_max * 0.5f) {
            //StartCoroutine(TransitionToPhaseTwo());
        //}
    }

    public void death()
    {
        Debug.Log("mort");
        GetComponent<LootBag>().InstantiateLoot(transform.position);
        Destroy(gameObject);
    }

    // ===================================================================================
    // BOUCLE DE COMBAT (Optimisée)
    // ===================================================================================

    IEnumerator CombatLoop() {
        yield return new WaitForSeconds(1f);

        while (pv > 0) {
            if (isTeleporting) { yield return null; continue; }

            // Pause entre les attaques (Idle)
            yield return new WaitForSeconds(timeBetweenAttacks);

            if (isTeleporting) continue;

            // Téléportation (25% de chance)
            if (!isClone && Random.value < 0.25f) {
                yield return TeleportSequence();
            }

            if (isTeleporting) continue;

            // Choix Attaque
            int attackChoice = isClone ? Random.Range(0, 3) : Random.Range(0, 4);
            if (isClone && attackChoice == 1) attackChoice = (Random.value > 0.5f) ? 0 : 2;

            // Lancement de l'attaque et ATTENTE AUTOMATIQUE de la fin de l'anim
            switch (attackChoice) {
                case 0: yield return PlayAttackAndWait("Agis_Attack_1"); break;
                case 1: yield return PlayAttackAndWait("Agis_Attack_2"); break;
                case 2: yield return PlayAttackAndWait("Agis_Attack_4"); break;
                case 3: yield return PlayAttackAndWait("Agis_Attack_3"); break;
            }
        }
    }

    IEnumerator PlayAttackAndWait(string animationStateName) {
        if(animator) {
            // 1. On lance l'état
            animator.Play(animationStateName, 0, 0f);
            
            // 2. On attend une frame pour que l'Animator prenne en compte la demande
            yield return null; 

            // 3. On récupère l'état actuel
            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            
            // SÉCURITÉ : Est-ce qu'on joue bien l'animation demandée ?
            // (Si le nom est faux, stateInfo.IsName renvoie false, on évite d'attendre pour rien)
            if(stateInfo.IsName(animationStateName)) {
                yield return new WaitForSeconds(stateInfo.length);
            }
            else {
                Debug.LogWarning("ATTENTION : Le nom de l'état '" + animationStateName + "' n'existe pas dans l'Animator ou n'a pas démarré !");
                yield return new WaitForSeconds(1.0f); // Temps de sécurité par défaut
            }
        }
        else {
            yield return new WaitForSeconds(1.0f);
        }
    }

    // ===================================================================================
    // ANIMATION EVENTS (AE_)
    // ===================================================================================
    // Ces fonctions sont appelées par la Timeline de l'animation à la frame précise.

    public void AE_Attack1_Trigger() {
        StartCoroutine(Logic_SmallZonesSequence());
    }

    public void AE_Attack2_TriggerHeal() {
        if (isPhaseTwo) isInvincible = true; 
        if (healVFX) Instantiate(healVFX, transform.position, Quaternion.identity);
        
        int amount = isPhaseTwo ? 60 : 40;
        pv = Mathf.Min(pv + amount, pv_max);
        
        Invoke("DisableInvincibility", 1.0f);
    }

    public void AE_Attack3_SpawnClone() {
        int cloneCount = isPhaseTwo ? 2 : 1; 

        for(int i=0; i < cloneCount; i++) {
            // 1. CHANGEMENT ICI : Position aléatoire dans l'arène au lieu de "à côté"
            Vector2 spawnPos = new Vector2(
                Random.Range(arenaMin.x, arenaMax.x),
                Random.Range(arenaMin.y, arenaMax.y)
            );
            
            if(clonePrefab) {
                GameObject clone = Instantiate(clonePrefab, spawnPos, Quaternion.identity);
                
                BossController cloneAI = clone.GetComponent<BossController>();
                if (cloneAI) {
                    // Configuration des stats du clone (inchangé)
                    cloneAI.isClone = true; 
                    cloneAI.damageMultiplier = 0.33f; 
                    cloneAI.pv_max = this.pv_max / 2; 
                    cloneAI.pv = cloneAI.pv_max;
                    cloneAI.player = this.player; 
                    
                    cloneAI.animator = clone.GetComponent<Animator>();
                    if(!cloneAI.animator) cloneAI.animator = clone.GetComponentInChildren<Animator>();

                    // 2. PETIT BONUS VISUEL : 
                    // On fait jouer l'animation d'apparition au clone pour qu'il n'apparaisse pas brutalement
                    if(cloneAI.animator) {
                        cloneAI.animator.Play("Agis_Teleport_In", 0, 0f);
                    }
                }
            }
        }
    }

    public void AE_Attack4_SpawnTracking() {
        if(bigZonePrefab) {
            GameObject zone = Instantiate(bigZonePrefab, transform.position, Quaternion.identity);
            BossZone zoneScript = zone.GetComponent<BossZone>();
            if (zoneScript) {
                float duration = isPhaseTwo ? 5.0f : 3.0f;
                string effect = isPhaseTwo ? "RandomEffect" : ""; // Simplifié
                zoneScript.SetupTracking(player, duration, effect);
                zoneScript.SetDamage(Mathf.RoundToInt(20 * damageMultiplier));
            }
        }
    }

    // ===================================================================================
    // LOGIQUE & TRANSITIONS
    // ===================================================================================

    private void DisableInvincibility() { isInvincible = false; }

    IEnumerator Logic_SmallZonesSequence() {
        int count = isPhaseTwo ? 6 : 3;
        for (int i = 0; i < count; i++) {
            if(player == null) break;
            Vector2 pos = (Vector2)player.position + Random.insideUnitCircle * 3f;
            if(smallZonePrefab) {
                GameObject zone = Instantiate(smallZonePrefab, pos, Quaternion.identity);
                BossZone zoneScript = zone.GetComponent<BossZone>();
                if(zoneScript) zoneScript.SetDamage(Mathf.RoundToInt(10 * damageMultiplier));
            }
            yield return new WaitForSeconds(0.2f);
        }
    }

    IEnumerator TransitionToPhaseTwo() {
        isPhaseTwo = true;
        isInvincible = true;
        isTeleporting = true; 

        // On réutilise la logique intelligente ici aussi
        yield return PlayAttackAndWait("Agis_Teleport_Out");

        Vector3 centerArena = new Vector3((arenaMin.x + arenaMax.x)/2, (arenaMin.y + arenaMax.y)/2, 0);
        transform.position = new Vector3(1000, 1000, 0); 

        // Invocation minions...
        List<GameObject> activeMinions = new List<GameObject>();
        for (int i = 0; i < minionCount; i++) {
            Vector2 spawnPos = (Vector2)centerArena + Random.insideUnitCircle * 3f;
            if(minionPrefab) activeMinions.Add(Instantiate(minionPrefab, spawnPos, Quaternion.identity));
        }

        yield return new WaitUntil(() => {
            activeMinions.RemoveAll(minion => minion == null);
            return activeMinions.Count == 0;
        });

        transform.position = centerArena; 
        yield return PlayAttackAndWait("Agis_Teleport_In");
        
        Collider2D col = GetComponent<Collider2D>();
        if(col) col.enabled = true;
        isInvincible = false;
        isTeleporting = false; 
    }

    IEnumerator TeleportSequence() {
        isTeleporting = true;

        // 1. On coupe la physique : Le boss devient un pur objet visuel
        // Cela empêche le Clone de bloquer le mouvement ou Unity de calculer des collisions
        if (rb) rb.simulated = false; 

        // Animation de disparition
        yield return PlayAttackAndWait("Agis_Teleport_Out");
        
        // Sécurité supplémentaire : Collider off (même si simulated=false fait déjà le job)
        Collider2D col = GetComponent<Collider2D>();
        if(col) col.enabled = false;

        // 2. Déplacement (Maintenant libre de toute contrainte physique)
        Vector2 targetPos = new Vector2(
            Random.Range(arenaMin.x, arenaMax.x),
            Random.Range(arenaMin.y, arenaMax.y)
        );
        transform.position = targetPos;

        // Attente technique (1 frame) pour que Unity enregistre la nouvelle position
        yield return null; 

        // Animation d'apparition
        yield return PlayAttackAndWait("Agis_Teleport_In");
        
        // 3. Retour à la normale
        if(col) col.enabled = true;
        if (rb) rb.simulated = true; // On réactive la physique
        
        isTeleporting = false;
    }

    // ===================================================================================
    // PHYSIQUE PERSONNALISÉE (Anti-Overlap)
    // ===================================================================================

    void HandleSeparation() {
        // On ne bouge pas si on se téléporte ou si la physique est coupée
        if (isTeleporting || (rb != null && !rb.simulated)) return;

        Collider2D[] neighbors = Physics2D.OverlapCircleAll(transform.position, separationRadius);
        Vector2 pushVector = Vector2.zero;
        int count = 0;

        foreach (var col in neighbors) {
            // On ignore ses propres colliders (enfant ou parent)
            if (col.transform.root == transform.root) continue;

            // CORRECTION MAJEURE ICI :
            // On cherche le script sur l'objet touché, OU sur son parent
            BossController otherBoss = col.GetComponent<BossController>();
            if (otherBoss == null) otherBoss = col.GetComponentInParent<BossController>();
            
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
}