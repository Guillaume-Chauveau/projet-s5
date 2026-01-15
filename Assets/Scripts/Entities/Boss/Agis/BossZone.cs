using System.Collections;
using UnityEngine;
//Sobieszuk Adam
//Guillaume Chauveau
public class BossZone : MonoBehaviour {
    [Header("Paramètres de Zone")]
    public float warningDuration = 1.5f; // Temps avant dégâts
    public float activeDuration = 1.5f;  // Temps où la zone fait mal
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
        // SAFETY CHECK: Prevent self-deactivation if visual fields are assigned to the root object
        if (warningSprite == gameObject) warningSprite = null;
        if (damageSprite == gameObject) damageSprite = null;

        // Initialisation : On montre l'avertissement, on cache les dégâts
        if(warningSprite) warningSprite.SetActive(true);
        if(damageSprite) damageSprite.SetActive(false);
        if(damageCollider) damageCollider.enabled = false;

        // Verify active state before starting coroutine (fixes inactive error)
        if (gameObject.activeInHierarchy) {
            StartCoroutine(ZoneRoutine());
        }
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
                target.dealDammage(damage); 

                // 2. (Bonus Phase 2) Appliquer l'effet de statut s'il y en a un
                if (!string.IsNullOrEmpty(statusEffect)) {
                    Debug.Log($"Effet appliqué au joueur : {statusEffect}");
                    // Si vous avez une fonction pour ça dans Entity, décommentez la ligne suivante :
                    // target.ApplyStatusEffect(statusEffect); 
                }

                // 3. Destruction immédiate après impact
                Destroy(gameObject);
            }
        }
    }

    // ===================================================================================
    //  ANIMATION EVENTS
    // ===================================================================================
    
    // Ajouté pour corriger l'erreur : AnimationEvent 'AE_Attack_End' has no receiver
    // Cette fonction est appelée par l'animation mais ne fait rien ici.
    public void AE_Attack_End() { }
}
