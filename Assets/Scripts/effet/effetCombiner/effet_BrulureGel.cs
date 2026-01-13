using UnityEngine;
// Effet combiné résultant de Brulure + Gel.
// Comportement : fait une explosion de glace.
public class effet_BrulureGel : Ieffet
{
    private Entity entityCible;

    [Header("Paramètres Combat")]
    public int degats = 20;         // Dégâts de base
    public float rayon = 3.0f;      // Rayon de l'explosion

    public override void Initialize(int initialStacks = 1)
    {
        base.Initialize(initialStacks);
        Exploser();
    }
    void Exploser()
    {
        /* Visuel 
        if (effetVisuel != null)
        {
            Instantiate(effetVisuel, transform.position, Quaternion.identity);
        }*/

        // Détection de zone
        Collider2D[] touches = Physics2D.OverlapCircleAll(transform.position, rayon);

        foreach (Collider2D hit in touches)
        {
            // On cherche le composant parent "Entity" 
            Entity ennemi = hit.GetComponent<Entity>();

            if (ennemi != null)
            {
                // Appliquer les dégâts
                ennemi.dealDammage(degats);

                // Appliquer la Paralysie
                ApplyGel(ennemi);
            }
        }

        // Détruire l'objet explosion après un court instant
        Destroy(gameObject, 0.1f);
    }

    void ApplyGel(Entity cible)
    {
        // On vérifie si l'ennemi est déjà paralysé
        effet_Gel script = cible.GetComponent<effet_Gel>();

        // Si non, on l'ajoute
        if (script == null)
        {
            script = cible.gameObject.AddComponent<effet_Gel>();
        }

        // On lance la paralysie avec la durée définie dans l'explosion
        script.Initialize();
    }

    // Dessine le cercle rouge dans l'éditeur pour t'aider à régler la taille
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, rayon);
    }

    public override bool Tick(float deltaTime, GameObject target)
    {
        // réduire durée
        remainingDuration -= deltaTime;
        return remainingDuration <= 0f;
    }

    public override void OnEnd(GameObject target)
    {

    }
}