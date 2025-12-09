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

    // Ajout d'une sécurité pour éviter que le boss ne boucle si l'event est oublié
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

    IEnumerator CombatLoop() {
        yield return new WaitForSeconds(1f);

        while (pv > 0) {
            if (isTeleporting) { yield return null; continue; }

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

            // Lancement de l'animation
            isAttacking = true;
            switch (attackChoice) {
                case 0: 
                    if(animator) animator.Play("Agis_Attack_1", 0);
                    // On attend arbitrairement le temps de l'anim + un petit buffer
                    yield return new WaitForSeconds(1.5f); 
                    break;
                case 1: 
                    if(animator) animator.Play("Agis_Attack_2", 0);
                    yield return new WaitForSeconds(2.0f); 
                    break;
                case 2: 
                    if(animator) animator.Play("Agis_Attack_4", 0);
                    yield return new WaitForSeconds(1.5f); 
                    break;
                case 3: 
                    if(animator) animator.Play("Agis_Attack_3", 0);
                    yield return new WaitForSeconds(1.5f); 
                    break;
            }
            
            isAttacking = false;
        }
    }

    // ===================================================================================
    //  ANIMATION EVENTS (AE_)
    //  Ce sont ces fonctions que tu dois lier dans l'onglet Animation de Unity
    // ===================================================================================

    // À placer au moment où le boss frappe/lève le bras pour l'attaque de zones
    public void AE_Attack1_Trigger() {
        StartCoroutine(Logic_SmallZonesSequence());
    }

    // À placer au moment de l'éclat de lumière (fin du cast)
    public void AE_Attack2_TriggerHeal() {
        if (isPhaseTwo) isInvincible = true; 
        
        // VFX immédiat
        if (healVFX) Instantiate(healVFX, transform.position, Quaternion.identity);
        
        // Soin
        int amount = isPhaseTwo ? 60 : 40;
        pv = Mathf.Min(pv + amount, pv_max);
        
        // Note: L'invincibilité sera retirée via le temps ou un autre event si besoin, 
        // ici on la laisse tomber après un court instant pour simplifier
        Invoke("DisableInvincibility", 1.0f);
    }

    // À placer au moment où le clone apparaît visuellement
    public void AE_Attack3_SpawnClone() {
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
                    cloneAI.animator = clone.GetComponent<Animator>();
                    if(!cloneAI.animator) cloneAI.animator = clone.GetComponentInChildren<Animator>();
                }
            }
        }
    }

    // À placer au moment où le boss lance le projectile/la marque
    public void AE_Attack4_SpawnTracking() {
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
    }

    // Events utilitaires pour la téléportation (optionnel, pour sync le son/disparition)
    public void AE_Teleport_Vanish() {
        Collider2D col = GetComponent<Collider2D>();
        if(col) col.enabled = false;
        // Ici tu pourrais jouer un son "Poof"
    }

    public void AE_Teleport_Appear() {
        Collider2D col = GetComponent<Collider2D>();
        if(col) col.enabled = true;
        // Ici tu pourrais jouer un son "Tadaa"
    }

    // ===================================================================================
    // LOGIQUE INTERNE (Appelée par les AE ou les Transitions)
    // ===================================================================================

    private void DisableInvincibility() {
        isInvincible = false;
    }

    // Cette logique reste dans une coroutine car elle s'étale sur le temps (plusieurs zones)
    // Mais elle est lancée par l'Event AE_Attack1_Trigger
    IEnumerator Logic_SmallZonesSequence() {
        int count = isPhaseTwo ? 6 : 3;
        for (int i = 0; i < count; i++) {
            if(player == null) break; // Sécurité si le joueur meurt pendant l'attaque

            Vector2 pos = (Vector2)player.position + Random.insideUnitCircle * 3f;
            
            if(smallZonePrefab) {
                GameObject zone = Instantiate(smallZonePrefab, pos, Quaternion.identity);
                BossZone zoneScript = zone.GetComponent<BossZone>();
                if(zoneScript) zoneScript.SetDamage(Mathf.RoundToInt(10 * damageMultiplier));
            }
            yield return new WaitForSeconds(0.2f);
        }
    }

    // ===================================================================================
    // TRANSITIONS (Gardées en Coroutines car elles contrôlent le flux global)
    // ===================================================================================

    IEnumerator TransitionToPhaseTwo() {
        isPhaseTwo = true;
        isInvincible = true;
        isTeleporting = true; 

        if(animator) animator.Play("Agis_Teleport_Out",0); 
        // Note: On pourrait utiliser un Event ici, mais pour une transition de phase majeure,
        // le WaitForSeconds est plus sûr pour garantir que le boss a bien disparu avant de bouger
        yield return new WaitForSeconds(1f); 

        Vector3 centerArena = new Vector3((arenaMin.x + arenaMax.x)/2, (arenaMin.y + arenaMax.y)/2, 0);
        transform.position = new Vector3(1000, 1000, 0); 

        List<GameObject> activeMinions = new List<GameObject>();
        for (int i = 0; i < minionCount; i++) {
            Vector2 spawnPos = (Vector2)centerArena + Random.insideUnitCircle * 3f;
            if(minionPrefab) {
                GameObject minion = Instantiate(minionPrefab, spawnPos, Quaternion.identity);
                activeMinions.Add(minion);
            }
        }

        yield return new WaitUntil(() => {
            activeMinions.RemoveAll(minion => minion == null);
            return activeMinions.Count == 0;
        });

        transform.position = centerArena; 
        if(animator) animator.Play("Agis_Teleport_In",0);
        yield return new WaitForSeconds(1f); 
        
        // On s'assure que tout est reset
        Collider2D col = GetComponent<Collider2D>();
        if(col) col.enabled = true;
        isInvincible = false;
        isTeleporting = false; 
    }

    IEnumerator TeleportSequence() {
        isTeleporting = true;
        
        if(animator) animator.Play("Agis_Teleport_Out",0);
        // Ici on utilise AE_Teleport_Vanish via l'anim si configuré, 
        // sinon le code ci-dessous sert de fallback ou de timing global
        yield return new WaitForSeconds(0.8f); 
        
        // Au cas où l'event n'est pas mis, on force le collider off
        Collider2D col = GetComponent<Collider2D>();
        if(col) col.enabled = false;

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
}