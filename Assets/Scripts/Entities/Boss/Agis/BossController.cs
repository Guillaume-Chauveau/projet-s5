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

        // 1. On force la récupération de l'Animator
        if (!animator) animator = GetComponent<Animator>();
        if (!animator) animator = GetComponentInChildren<Animator>();

        // 2. On tue la physique pour empêcher le boss de glisser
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
        // Sécurité absolue anti-glissade
        if (rb != null) rb.linearVelocity = Vector2.zero;
    }

    public void dealDammage(int dammage) {
        if (isInvincible || isTeleporting) return;
        base.dealDammage(dammage);

        if (!isClone && !isPhaseTwo && pv <= pv_max * 0.5f) {
            StartCoroutine(TransitionToPhaseTwo());
        }
    }

    IEnumerator CombatLoop() {
        yield return new WaitForSeconds(1f);

        while (pv > 0) {
            // Pause si téléportation en cours
            if (isTeleporting) { yield return null; continue; }

            // Pause entre les attaques
            yield return new WaitForSeconds(timeBetweenAttacks);

            // Re-vérification
            if (isTeleporting) continue;

            // Téléportation (25% de chance)
            if (!isClone && Random.value < 0.25f) {
                yield return TeleportSequence();
            }

            if (isTeleporting) continue;

            // Choix Attaque
            int attackChoice = isClone ? Random.Range(0, 3) : Random.Range(0, 4);
            if (isClone && attackChoice == 1) attackChoice = (Random.value > 0.5f) ? 0 : 2;

            Debug.Log("Lancement Attaque n°" + attackChoice); // Pour vérifier dans la console

            switch (attackChoice) {
                case 0: yield return Attack1_SmallZones(); break;
                case 1: yield return Attack2_Heal(); break;
                case 2: yield return Attack4_TrackingZone(); break; // Inversion 2 et 3 pour logique
                case 3: yield return Attack3_SpawnClone(); break;
            }
        }
    }

    // ===================================================================================
    // COROUTINES LOGIQUES (Tout se passe ici, plus d'Events !)
    // ===================================================================================

    IEnumerator Attack1_SmallZones() {
        // 1. Visuel (On essaie de jouer l'anim, mais si ça rate, pas grave)
        if(animator) animator.SetTrigger("Agis_Attack_1");
        
        // 2. Attente (Le temps que le boss lève le bras)
        yield return new WaitForSeconds(0.5f); 

        // 3. LOGIQUE (Exécutée directement par le code)
        int count = isPhaseTwo ? 6 : 3;
        for (int i = 0; i < count; i++) {
            Vector2 pos = (Vector2)player.position + Random.insideUnitCircle * 3f;
            
            // Spawn de la zone
            if(smallZonePrefab) {
                GameObject zone = Instantiate(smallZonePrefab, pos, Quaternion.identity);
                BossZone zoneScript = zone.GetComponent<BossZone>();
                if(zoneScript) zoneScript.SetDamage(Mathf.RoundToInt(10 * damageMultiplier));
            }
            yield return new WaitForSeconds(0.2f);
        }

        // 4. Recovery
        yield return new WaitForSeconds(0.5f); 
    }

    IEnumerator Attack2_Heal() {
        if(animator) animator.SetTrigger("Agis_Attack_2");
        
        if (isPhaseTwo) isInvincible = true; 
        if (healVFX) Instantiate(healVFX, transform.position, Quaternion.identity);
        
        yield return new WaitForSeconds(1.5f); // Temps de chargement
        
        int amount = isPhaseTwo ? 60 : 40;
        pv = Mathf.Min(pv + amount, pv_max);
        
        isInvincible = false;
        yield return new WaitForSeconds(0.5f);
    }

    IEnumerator Attack3_SpawnClone() {
        if(animator) animator.SetTrigger("Agis_Attack_3");
        
        yield return new WaitForSeconds(1.0f); // Temps de l'invocation

        int cloneCount = isPhaseTwo ? 2 : 1; 
        for(int i=0; i < cloneCount; i++) {
            Vector2 spawnPos = (Vector2)transform.position + new Vector2((i==0?-2:2), 0);
            
            if(clonePrefab) {
                GameObject clone = Instantiate(clonePrefab, spawnPos, Quaternion.identity);
                BossController cloneAI = clone.GetComponent<BossController>();
                if (cloneAI) {
                    cloneAI.isClone = true; 
                    cloneAI.damageMultiplier = 0.33f; 
                    cloneAI.pv_max = this.pv_max / 2; 
                    cloneAI.pv = cloneAI.pv_max;
                    cloneAI.player = this.player; 
                    cloneAI.animator = clone.GetComponent<Animator>(); // Tentative de recup animator
                    if(!cloneAI.animator) cloneAI.animator = clone.GetComponentInChildren<Animator>();
                }
            }
        }
        yield return new WaitForSeconds(0.5f);
    }

    IEnumerator Attack4_TrackingZone() {
        if(animator) animator.SetTrigger("Agis_Attack_4");
        
        yield return new WaitForSeconds(0.5f);
        
        if(bigZonePrefab) {
            GameObject zone = Instantiate(bigZonePrefab, transform.position, Quaternion.identity);
            BossZone zoneScript = zone.GetComponent<BossZone>();
            if (zoneScript) {
                float duration = isPhaseTwo ? 5.0f : 3.0f;
                string effect = "";
                if (isPhaseTwo) {
                    string[] effects = { "Poison", "Gel", "Brulure", "Paralysie" };
                    effect = effects[Random.Range(0, effects.Length)];
                }
                zoneScript.SetupTracking(player, duration, effect);
                zoneScript.SetDamage(Mathf.RoundToInt(20 * damageMultiplier));
            }
        }
        yield return new WaitForSeconds(1.0f);
    }

    // ===================================================================================
    // TRANSITIONS
    // ===================================================================================

    IEnumerator TransitionToPhaseTwo() {
        isPhaseTwo = true;
        isInvincible = true;
        isTeleporting = true; 

        Collider2D col = GetComponent<Collider2D>();
        if(col) col.enabled = false;

        if(animator) animator.SetTrigger("Agis_Teleport_Out"); 
        yield return new WaitForSeconds(1f); 

        // Téléportation loin
        Vector3 centerArena = new Vector3((arenaMin.x + arenaMax.x)/2, (arenaMin.y + arenaMax.y)/2, 0);
        transform.position = new Vector3(1000, 1000, 0); 

        // Spawn Ennemis
        List<GameObject> activeMinions = new List<GameObject>();
        for (int i = 0; i < minionCount; i++) {
            Vector2 spawnPos = (Vector2)centerArena + Random.insideUnitCircle * 3f;
            if(minionPrefab) {
                GameObject minion = Instantiate(minionPrefab, spawnPos, Quaternion.identity);
                activeMinions.Add(minion);
            }
        }

        // Attente
        yield return new WaitUntil(() => {
            activeMinions.RemoveAll(minion => minion == null);
            return activeMinions.Count == 0;
        });

        // Retour
        transform.position = centerArena; 
        if(animator) animator.SetTrigger("Agis_Teleport_In");
        yield return new WaitForSeconds(1f); 
        
        if(col) col.enabled = true;
        isInvincible = false;
        isTeleporting = false; 
    }

    IEnumerator TeleportSequence() {
        isTeleporting = true;
        Collider2D col = GetComponent<Collider2D>();
        if(col) col.enabled = false;

        if(animator) animator.SetTrigger("Agis_Teleport_Out");
        yield return new WaitForSeconds(0.8f); 

        Vector2 targetPos = new Vector2(
            Random.Range(arenaMin.x, arenaMax.x),
            Random.Range(arenaMin.y, arenaMax.y)
        );
        transform.position = targetPos;

        if(animator) animator.SetTrigger("Agis_Teleport_In");
        yield return new WaitForSeconds(0.8f); 

        if(col) col.enabled = true;
        isTeleporting = false;
    }
}