//Sobieszuk Adam - 2026

using System.Collections;
using UnityEngine;

public class BossZone : MonoBehaviour {
    [Header("Paramètres de Zone")]
    public float warningDuration = 1.5f; 
    public float activeDuration = 0.5f;  
    public int damage = 10;
    
    [Header("Visuels")]
    public GameObject damageSprite; 
    public Collider2D damageCollider;

    // Logique interne
    private bool followsPlayer = false;
    private float trackingDuration = 3f;
    private string statusEffect = ""; 

    void Start() {
        if(damageSprite) damageSprite.SetActive(false);
        if(damageCollider) damageCollider.enabled = false;

        StartCoroutine(ZoneRoutine());
    }

    void Update() {
        // Tracking dynamique : On cherche le joueur à chaque frame si nécessaire
        if (followsPlayer) {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) {
                transform.position = Vector3.MoveTowards(transform.position, p.transform.position, 5f * Time.deltaTime);
            }
        }
    }

    // Configuré par le BossController
    // Note : On a retiré le paramètre "Transform player" car on le cherche dynamiquement maintenant
    public void SetupTracking(float duration, string effect = "") {
        followsPlayer = true;
        trackingDuration = duration; 
        statusEffect = effect;
    }
   
    public void SetDamage(int amount) {
        damage = amount;
    }

    IEnumerator ZoneRoutine() {
        // Phase d'attente / Suivi
        float duration = followsPlayer ? trackingDuration : warningDuration;
        yield return new WaitForSeconds(duration);

        followsPlayer = false; // Arrêt du suivi

        // Phase d'explosion
        if(damageSprite) damageSprite.SetActive(true);
        if(damageCollider) damageCollider.enabled = true;

        yield return new WaitForSeconds(activeDuration);

        Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other) {
        if (other.CompareTag("Player")) {
            
            // Récupération dynamique
            Player target = other.GetComponent<Player>();

            if (target != null) {
                target.dealDammage(damage); 

                if (!string.IsNullOrEmpty(statusEffect)) {
                    Debug.Log($"Effet appliqué au joueur : {statusEffect}");
                }
            }
        }
    }
}