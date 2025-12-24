using UnityEngine;

// Ce script gère l'effet de zone et le système de particules pour le Snowbook.
public class SnowBook : MonoBehaviour
{
    public ParticleSystem areaEffectParticles;
    public float damageRadius;     
    public LayerMask enemyLayer; 
    
    [HideInInspector] public int damageValue; // Valeur des dégâts transférée depuis MeleeWeapon
    [HideInInspector] CircleCollider2D collCircleDmg;

    void Start()
    {
        areaEffectParticles = GetComponent<ParticleSystem>();
    }

    // Fonction appelée par le script Parent (MeleeWeapon) pour lancer l'attaque
    public void LaunchImpact()
    {
        // Définition de la zone de dégâts
        // La zone est centrée sur la position du Snowbook.
        Vector2 impactCenter = transform.position; 
        collCircleDmg = gameObject.GetComponent<CircleCollider2D>();
        collCircleDmg.radius = damageRadius/2;

        // Détection de zone (OverlapCircleAll)
        Collider2D[] enemyHit = Physics2D.OverlapCircleAll(impactCenter, damageRadius, enemyLayer);

        // On applique des dégâts.
        foreach(Collider2D hit in enemyHit)
        {
            Ennemi ennemie = hit.GetComponent<Ennemi>();
            if(ennemie)
            {
                ennemie.dealDammage(damageValue);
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

    // Update is called once per frame
    void Update()
    {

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