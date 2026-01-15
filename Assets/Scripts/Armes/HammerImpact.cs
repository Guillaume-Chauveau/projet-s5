using UnityEngine;

/////////////////////////////////
// Auteur : Simon LESIRE-OGREL //
/////////////////////////////////

//Ce script servira aux armes de type marteau pour définir une zone de dégât(AOE) lorsque l'arme tape le sol.
public class HammerImpact : WeaponEffect
{
    public float damageRadius; // Les degats qui vont être inflige dans l'aoe definit.
    public LayerMask ennemyLayer;

    public override void LaunchImpact()
    {
        // Définit le centre de l'impact (cela utilise la position de l'objet sur lequel le script est attaché).
        Vector2 defCenterRadiusImpact = transform.position;

        // Détection de zone.
        // Physics2D.OverlapCircleAll crée un cercle invisible instantané.
        // - defCenterRadiusImpact : Le centre.
        // - damageRadius : Le rayon du cercle.
        Collider2D[] ennemyHit = Physics2D.OverlapCircleAll(defCenterRadiusImpact, damageRadius, ennemyLayer);

        // Application des dégâts.
        foreach(Collider2D hit in ennemyHit)
        {
            // Au cas où Unity bug et attaque le player avec sa propre arme...
            if (hit.CompareTag("Player")) continue;

            Ennemi ennemie = hit.GetComponent<Ennemi>();
            if(ennemie)
            {
                ennemie.dealDammage(damageValue);
            }
            // Vérif Boid
            else if (hit.TryGetComponent(out Boid lesBoids))
            {
                lesBoids.dealDammage(damageValue); 
            }
            else if (hit.TryGetComponent(out BoidManager leSpawner))
            {
                leSpawner.dealDammage(damageValue); 
            }
            // Si l'arme possede un effet elemntaire on applique.
            if (effectPrefab != null)
            {
                // On cherche le manager d'effets sur la cible
                var manager = hit.GetComponent<effetManager>();
                
                // Si le manager n'est pas sur l'objet touche, on regarde sur le parent
                if (manager == null) manager = hit.GetComponentInParent<effetManager>();
                if (manager != null)
                {
                    manager.AddEffect(effectPrefab, effectStacks);
                }
            }
        }
    }

    private void OnDrawGizmosSelected()
    {        
        // Utilise le même centre que dans defCenterRadiusImpact()
        Vector2 impactCenter = transform.position;
        Gizmos.color = Color.red; 

        // Dessine une sphère/cercle pour visualiser la zone d'impact
        Gizmos.DrawWireSphere(impactCenter, damageRadius);
    }
}
