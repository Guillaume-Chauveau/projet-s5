using UnityEngine;

// Effet combiné résultant de Brulure + Gel.
// Comportement : applique un dégât instantané proportionnel aux stacks puis laisse
// un petit effet résiduel (durée). Peut être configuré depuis l'inspecteur.
public class effet_BrulureGel : Ieffet
{
    // Dégâts instantanés par stack à l'application
    public float burstDamagePerStack = 5f;

    // Ralentissement additionnel (ex: vapeur peut étouffer légèrement)
    public float ralentissementSupplementaire = 0.2f;

    private Entity entityCible;
    private float vitesseOriginale;
    private bool appliedBurst = false;

    public override void Initialize(int initialStacks = 1)
    {
        base.Initialize(initialStacks);

        entityCible = gameObject.GetComponent<Entity>();
        if (entityCible != null)
        {
            vitesseOriginale = entityCible.speed;
            // applique le ralentissement additionnel * stacks (clamp pour éviter négatif)
            entityCible.speed = Mathf.Max(0f, vitesseOriginale * (1f - ralentissementSupplementaire * stacks));
        }
        // appliquera le burst au premier Tick
        appliedBurst = false;
    }

    public override bool Tick(float deltaTime, GameObject target)
    {
        // Appliquer le burst une seule fois lors du premier Tick
        if (!appliedBurst)
        {
            appliedBurst = true;
            if (entityCible != null)
            {
                int dmg = Mathf.FloorToInt(burstDamagePerStack * stacks);
                if (dmg > 0)
                {
                    entityCible.dealDammage(dmg);
                    Debug.Log($"{target.name} prend {dmg} de dégât (effet Brulure+Gel)");
                }
            }
        }

        // réduire durée
        remainingDuration -= deltaTime;
        return remainingDuration <= 0f;
    }

    public override void OnEnd(GameObject target)
    {
        // restaurer la vitesse
        if (entityCible != null)
        {
            entityCible.speed = vitesseOriginale;
        }
    }
}
