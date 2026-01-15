using UnityEngine;
using UnityEngine.AI;

//Guillaume Chauveau
// Effet combiné Paralysie + Gel.
// Comportement : immobilise complètement la cible (paralysie) + ralentissement supplémentaire du gel.
public class effet_ParaGel : Ieffet
{
    // Ralentissement additionnel du gel (cumulé si paralysie s'applique)
    public float ralentissementSupplementaire = 0.2f;
    public float puissance=1;
    private Entity entityCible;
    private float vitesseOriginale;
    private NavMeshAgent navAgent;
    private float navAgentVitesseOriginale;
    private bool navAgentWasStopped;
    private GameObject targetObject;

    private StatusEffectController statusController;

    private void OnEnable()
	{
		// Cherche le controller sur ce GameObject ou ses enfants (le script est enfant du Player)
		statusController = GetComponentInChildren<StatusEffectController>();
		statusController?.ApplyEffect(StatusEffectType.Paralysis);
        statusController?.ApplyEffect(StatusEffectType.Freeze);
	}

	private void OnDisable()
	{
		statusController?.StopEffect(StatusEffectType.Paralysis);
        statusController?.StopEffect(StatusEffectType.Freeze);
	}

    public override void Initialize(int initialStacks = 1)
    {
        base.Initialize(initialStacks);
        Debug.LogWarning("Effet ParaGel initialisé");
        targetObject = gameObject;
        entityCible = targetObject.GetComponent<Entity>();

        // Capture et applique immédiatement l'immobilisation
        if (entityCible != null)
        {
            vitesseOriginale = entityCible.speed;
            entityCible.speed = 0f;
            Debug.Log($"{targetObject.name} paralysé et gelé (speed -> 0)");
        }

        // Si un NavMeshAgent est présent, l'arrêter aussi
        navAgent = targetObject.GetComponent<NavMeshAgent>();
        if (navAgent != null)
        {
            navAgentVitesseOriginale = navAgent.speed;
            navAgentWasStopped = navAgent.isStopped;
            navAgent.isStopped = true;
            navAgent.speed = 0f;
        }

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
            Debug.Log($"Effet ParaGel terminé sur {targetObject.name}, vitesse restaurée à {vitesseOriginale}");
        }

        // Restaurer l'état du NavMeshAgent
        if (navAgent != null)
        {
            navAgent.isStopped = navAgentWasStopped;
            navAgent.speed = navAgentVitesseOriginale;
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
        if (navAgent != null)
        {
            navAgent.isStopped = true;
            navAgent.speed = 0f;
        }
    }
}
