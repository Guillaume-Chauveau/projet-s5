using UnityEngine;

/////////////////////////////////
// Auteur : Simon LESIRE-OGREL //
/////////////////////////////////

// Ce script gère l'effet de zone et le système de particules pour les armes de type livre magique (livre de glace, livre de glaceFeu, etc).
public class SnowBook : WeaponEffect
{
    public ParticleSystem areaEffectParticles; 
    public float damageRadius; // Les degats qui vont être inflige dans l'AOE definit.
    public LayerMask enemyLayer; 
    [HideInInspector] CircleCollider2D collCircleDmg;

    void Start()
    {
        areaEffectParticles = GetComponent<ParticleSystem>(); // Récupère les effets de particules.
    }

    // Définit le centre de l'impact (cela utilise la position de l'objet sur lequel le script est attaché).
    public override void LaunchImpact()
    {
        // Définition de la zone de dégâts
        // La zone est centrée sur la position du Snowbook.
        Vector2 impactCenter = transform.position; 
        collCircleDmg = gameObject.GetComponent<CircleCollider2D>();
        collCircleDmg.radius = damageRadius/2;

        // Détection de zone.
        // Physics2D.OverlapCircleAll crée un cercle invisible instantané.
        // - defCenterRadiusImpact : Le centre.
        // - damageRadius : Le rayon du cercle.
        Collider2D[] enemyHit = Physics2D.OverlapCircleAll(impactCenter, damageRadius, enemyLayer);

        // On applique des dégâts.
        foreach(Collider2D hit in enemyHit)
        {
            Ennemi ennemie = hit.GetComponent<Ennemi>();
            if(ennemie)
                ennemie.dealDammage(damageValue);
            // Vérif Boid
            else if (hit.TryGetComponent(out Boid lesBoids))
            {
                lesBoids.dealDammage(damageValue); 
            }
            else if (hit.TryGetComponent(out BoidManager leSpawner))
            {
                leSpawner.dealDammage(damageValue); 
            }
        }
    }

    public void SpellLaunched()
    {
        // Déclenche le système de particules
        if (areaEffectParticles)
        {
            // S'assure que le système de particules est joué.
            areaEffectParticles.Play();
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