using System.Collections;
using UnityEngine;

public class BossZone : MonoBehaviour {
    [Header("Paramètres de Zone")]
    public float warningDuration = 1.5f; // Temps avant dégâts
    public float activeDuration = 0.5f;  // Temps où la zone fait mal
    public int damage = 10;
    
    [Header("Visuels")]
    public GameObject warningSprite; // Le cercle d'avertissement (transparent)
    public GameObject damageSprite;  // Le sprite final (explosion/feu)
    public Collider2D damageCollider;

    // Pour la Phase 2 (Attaque 4)
    private bool followsPlayer = false;
    private Transform target;
    private float trackingDuration = 3f;
    private string statusEffect = ""; // "Poison", "Gel", etc.

    void Start() {
        // Initialisation : On montre l'avertissement, on cache les dégâts
        if(warningSprite) warningSprite.SetActive(true);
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
        trackingDuration = duration; // Remplace le warningDuration standard
        statusEffect = effect;
    }
   
    public void SetDamage(int amount) {
        damage = amount;
    }

    IEnumerator ZoneRoutine() {
        // 1. Phase d'Avertissement / Tracking
        float duration = followsPlayer ? trackingDuration : warningDuration;
        yield return new WaitForSeconds(duration);

        // On arrête de suivre le joueur juste avant d'exploser
        followsPlayer = false;

        // 2. Phase de Dégâts
        if(warningSprite) warningSprite.SetActive(false);
        if(damageSprite) damageSprite.SetActive(true);
        if(damageCollider) damageCollider.enabled = true;

        yield return new WaitForSeconds(activeDuration);

        // 3. Fin
        Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other) {
        // On vérifie si l'objet touché est bien le Joueur
        if (other.CompareTag("Player")) {
            
            // On essaie de récupérer le script Entity sur le joueur
            Entity target = other.GetComponent<Entity>();

            if (target != null) {
                // 1. Appliquer les dégâts
                // Attention : Vérifiez l'orthographe exacte dans votre script Entity 
                // (dealDamage ou dealDammage avec 2 'm' comme vu précédemment)
                target.dealDammage(damage); 

                // 2. (Bonus Phase 2) Appliquer l'effet de statut s'il y en a un
                if (!string.IsNullOrEmpty(statusEffect)) {
                    Debug.Log($"Effet appliqué au joueur : {statusEffect}");
                    // Si vous avez une fonction pour ça dans Entity, décommentez la ligne suivante :
                    // target.ApplyStatusEffect(statusEffect); 
                }
            }
        }
    }
}
