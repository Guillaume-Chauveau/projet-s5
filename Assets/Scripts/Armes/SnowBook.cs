using UnityEngine;

// Ce script gère l'effet de zone et le système de particules pour le Snowbook.
public class SnowBook : MonoBehaviour
{
    // --- PARAMÈTRES SPÉCIFIQUES ---
    
    // Référence au système de particules à déclencher
    public ParticleSystem areaEffectParticles;
    
    // Rayon de dégâts (configurable dans l'Inspector)
    public float damageRadius; 
    
    // Couche des ennemis à cibler
    public LayerMask enemyLayer; 

    // --- DONNÉES DE DÉGÂTS (Transférées par le Parent) ---
    
    [HideInInspector] public int damageValue; // Valeur des dégâts transférée depuis MeleeWeapon

    void Start()
    {
        areaEffectParticles = GetComponent<ParticleSystem>();
    }

    // Fonction appelée par le script Parent (MeleeWeapon) pour lancer l'attaque
    public void LaunchImpact()
    {
        // 1. Déclenche le système de particules
        if (areaEffectParticles != null)
        {
            // S'assure que le système de particules est joué.
            // Si le système a été configuré pour avoir une durée de vie courte (Burst), cela lance l'effet.
            areaEffectParticles.Play();
        }

        // 2. Définition de la zone de dégâts
        // La zone est centrée sur la position du Snowbook.
        Vector2 impactCenter = transform.position;

        // 3. Détection de zone (OverlapCircleAll)
        Collider2D[] enemyHit = Physics2D.OverlapCircleAll(impactCenter, damageRadius, enemyLayer);

        // 4. Application des dégâts
        foreach(Collider2D hit in enemyHit)
        {
            // Nous n'avons besoin que de taper l'ennemi une fois par impact
            Ennemi ennemie = hit.GetComponent<Ennemi>();
            
            if(ennemie) // Si le script Ennemi est bien trouvé
            {
                // Applique les dégâts à l'ennemi touché
                ennemie.dealDammage(damageValue);
            }
        }
    }

    // Aide visuelle pour le développement (Gizmos)
    private void OnDrawGizmosSelected()
    {
        Vector2 impactCenter = transform.position;
        Gizmos.color = Color.cyan; // Utiliser une couleur différente pour le marteau (ex: Cyan pour la glace)

        // Dessine la zone de dégâts
        Gizmos.DrawWireSphere(impactCenter, damageRadius);
    }
}