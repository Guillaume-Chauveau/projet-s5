using UnityEngine;

//Ce script servira au marteau pour définir une zone de dégât lorsque l'arme tape le sol.
public class HammerImpact : MonoBehaviour
{
    // Paramètres uniques du marteau, configurables dans l'Inspector
    public float damageRadius;
    public LayerMask ennemyLayer;

    // Référence aux dégâts pour les appliquer
    // Sera assignée par le script Parent (MeleeWeapon)
    [HideInInspector] public int damageValue;

    // Fonction appelée par le script Parent pour déclencher l'impact
    public void LauchImpact()
    {
        // 1. Position : Utilise la position de l'objet sur lequel le script est attaché (le Marteau)
        Vector2 defCenterRadiusImpact = transform.position;

        // 2. Détection de zone
        Collider2D[] ennemyHit = Physics2D.OverlapCircleAll(defCenterRadiusImpact, damageRadius, ennemyLayer);

        // 3. Application des dégâts
        foreach(Collider2D hit in ennemyHit)
        {
            Ennemi ennemie = hit.GetComponent<Ennemi>();
            if(ennemie)
                ennemie.dealDammage(damageValue);
        }
        //Faire conditionnement.
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnDrawGizmosSelected()
    {
        // Ne dessine que lorsque le GameObject est sélectionné dans l'éditeur
        
        // Assurez-vous d'utiliser le même centre que dans ApplyImpactZone()
        Vector2 impactCenter = transform.position;

        // Change la couleur du dessin
        Gizmos.color = Color.red; 

        // Dessine une sphère/cercle pour visualiser la zone d'impact
        Gizmos.DrawWireSphere(impactCenter, damageRadius);
    }
}
