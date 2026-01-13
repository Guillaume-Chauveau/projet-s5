// Sobieszuk Adam - 2026

using System.Collections;
using UnityEngine;

public class BossZone : MonoBehaviour {
    [Header("Paramètres de Zone")]
    public float warningDuration = 1.5f; // Temps avant dégâts (attente invisible)
    public float activeDuration = 0.5f;  // Temps où la zone fait mal
    public int damage = 10;
    
    [Header("Visuels")]
    public GameObject damageSprite;  // Le sprite final (explosion/feu)
    public Collider2D damageCollider;

    // Pour la Phase 2 (Attaque 4)
    private bool followsPlayer = false;
    private Transform target;
    private float trackingDuration = 3f;
    private string statusEffect = ""; 

    void Start() {
        // Initialisation : On cache les dégâts au départ
        if(damageSprite) damageSprite.SetActive(false);
        if(damageCollider) damageCollider.enabled = false;

        StartCoroutine(ZoneRoutine());
    }

    void Update() {
        // Logique pour l'attaque 4 (Suivi du joueur)
        if (followsPlayer && target != null) {
            transform.position = Vector3.MoveTowards(transform.position, target.position, 5f * Time.deltaTime);
        }
    }

    // Configuration appelée par le Boss
    public void SetupTracking(Transform player, float duration, string effect = "") {
        followsPlayer = true;
        target = player;
        trackingDuration = duration; 
        statusEffect = effect;
    }
   
    public void SetDamage(int amount) {
        damage = amount;
    }

    IEnumerator ZoneRoutine() {
        // 1. Phase d'Attente (Invisible ou Tracking)
        float duration = followsPlayer ? trackingDuration : warningDuration;
        yield return new WaitForSeconds(duration);

        // On arrête de suivre le joueur juste avant d'exploser
        followsPlayer = false;

        // 2. Phase de Dégâts (Apparition du sprite et activation hitbox)
        if(damageSprite) damageSprite.SetActive(true);
        if(damageCollider) damageCollider.enabled = true;

        yield return new WaitForSeconds(activeDuration);

        // 3. Fin
        Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other) {
        if (other.CompareTag("Player")) {
            
            // On récupère le script Player spécifique
            Player targetPlayer = other.GetComponent<Player>();

            if (targetPlayer != null) {
                // 1. Appliquer les dégâts
                targetPlayer.dealDammage(damage); 

                // 2. Appliquer l'effet de statut s'il y en a un
                if (!string.IsNullOrEmpty(statusEffect)) {
                    Debug.Log($"Effet appliqué au joueur : {statusEffect}");
                    // targetPlayer.ApplyStatusEffect(statusEffect); // À décommenter si ta classe Player gère ça
                }
            }
        }
    }
}