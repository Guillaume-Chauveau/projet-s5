using UnityEngine;
using UnityEngine.AI;

public class effet_paralysi : Ieffet
{
    // Conserve la vitesse originale pour restauration
    public float puissance= 1;
    private float vitesseOriginale = 0f;

    private Entity entityCible;
    private GameObject targetObject;

    public override void Initialize(int initialStacks = 1)
    {
        base.Initialize(initialStacks);

        targetObject = gameObject;
        entityCible = targetObject.GetComponent<Entity>();

        // Réinitialiser les cooldowns de toutes les armes attachées au joueur/cible
        var armes = targetObject.GetComponentsInChildren<Weapon>(true);
        foreach (var arme in armes)
        {
            if (arme != null)
            {
                arme.addCooldown(puissance);
                Debug.Log($"Reset cooldown for weapon {arme.name} on {targetObject.name}");
            }
        }
    }

    public override bool Tick(float deltaTime, GameObject target)
    {
        // Décrémente la durée
        remainingDuration -= deltaTime;
        return remainingDuration <= 0f;
    }

    public override void OnEnd(GameObject target)
    {
        // Restaurer la vitesse de l'Entity
        if (entityCible != null)
        {
            entityCible.speed = vitesseOriginale;
            Debug.Log($"Effet de paralysie terminé sur {targetObject.name}, vitesse restaurée à {vitesseOriginale}");
        }
        var armes = targetObject.GetComponentsInChildren<Weapon>(true);
        foreach (var arme in armes)
        {
            if (arme != null)
            {
                arme.addCooldown(-puissance);
                Debug.Log($"Reset cooldown for weapon {arme.name} on {targetObject.name}");
            }
        }
    }

    public override void OnStack(int addedStacks)
    {
        // Empilement rafraîchit la durée mais ne cumule pas d'effet supplémentaire (immobilisation reste totale)
        base.OnStack(addedStacks);
        // s'assurer que la cible reste paralysée pendant le rafraîchissement
        if (entityCible != null)
        {
            entityCible.speed = 0f;
        }
    }
}
