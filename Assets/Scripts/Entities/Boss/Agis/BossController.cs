using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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
    }

    public void dealDammage(int dammage) {
        if (isInvincible || isTeleporting) return;
        base.dealDammage(dammage);

        if (!isClone && !isPhaseTwo && pv <= pv_max * 0.5f) {
            StartCoroutine(TransitionToPhaseTwo());
        }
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

    // --- C'est ici que la magie opère ---
    // Cette fonction lance l'anim et attend exactement sa durée
    IEnumerator PlayAttackAndWait(string animationName) {
        if(animator) {
            // 1. On lance l'animation
            animator.Play(animationName, 0, 0f);

            // 2. On attend 1 frame pour que l'Animator change d'état
            // C'est CRUCIAL : sans ça, Unity nous renvoie la durée de l'ancienne anim (Idle)
            yield return null; 

            // 3. On récupère les infos de l'animation en cours
            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);

            // 4. On attend la durée exacte du clip
            // stateInfo.length contient la durée en secondes du clip dans l'Animator
            yield return new WaitForSeconds(stateInfo.length);
        }
        else {
            // Sécurité si pas d'animator : on attend juste un temps par défaut
            yield return new WaitForSeconds(1.5f);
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
            Vector2 spawnPos = (Vector2)transform.position + new Vector2((i==0?-2:2), 0);
            if(clonePrefab) {
                GameObject clone = Instantiate(clonePrefab, spawnPos, Quaternion.identity);
                // Configuration du clone... (J'ai raccourci pour la lisibilité)
                BossController cloneAI = clone.GetComponent<BossController>();
                if (cloneAI) {
                    cloneAI.isClone = true; 
                    cloneAI.damageMultiplier = 0.33f; 
                    cloneAI.pv_max = this.pv_max / 2; 
                    cloneAI.pv = cloneAI.pv_max;
                    cloneAI.player = this.player;
                    // Important : le clone doit trouver son propre animator
                    cloneAI.animator = clone.GetComponent<Animator>(); 
                    if(!cloneAI.animator) cloneAI.animator = clone.GetComponentInChildren<Animator>();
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
        
        yield return PlayAttackAndWait("Agis_Teleport_Out");
        
        // On bouge pendant que le boss est invisible
        Vector2 targetPos = new Vector2(
            Random.Range(arenaMin.x, arenaMax.x),
            Random.Range(arenaMin.y, arenaMax.y)
        );
        transform.position = targetPos;

        yield return PlayAttackAndWait("Agis_Teleport_In");
        
        isTeleporting = false;
    }
}