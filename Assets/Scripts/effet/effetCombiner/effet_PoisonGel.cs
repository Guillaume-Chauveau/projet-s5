using UnityEngine;
using UnityEngine.AI;
//Guillaume Chauveau
// Effet combiné Poison + Gel.
// Comportement : affaiblissement des dégats et de l'armure.
public class effet_PoisonGel : Ieffet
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
    private float damageDealtOriginal;
    private float damageTakenOriginal;

    private StatusEffectController statusController;

    private void OnEnable()
	{
		// Cherche le controller sur ce GameObject ou ses enfants (le script est enfant du Player)
		statusController = GetComponentInChildren<StatusEffectController>();
		statusController?.ApplyEffect(StatusEffectType.Poison);
        statusController?.ApplyEffect(StatusEffectType.Freeze);
	}

	private void OnDisable()
	{
		statusController?.StopEffect(StatusEffectType.Poison);
        statusController?.StopEffect(StatusEffectType.Freeze);
	}

    public override void Initialize(int initialStacks = 1)
    {
        base.Initialize(initialStacks);
        Debug.LogWarning("Effet PoisonGel initialisé");
        targetObject = gameObject;
        entityCible = targetObject.GetComponent<Entity>();

        // Capture et applique immédiatement l'immobilisation
        if (entityCible != null)
        {
            vitesseOriginale = entityCible.speed;
            entityCible.speed = vitesseOriginale / ralentissementSupplementaire;
            Debug.Log($"{targetObject.name} poison et gelé");

            // Appliquer l'affaiblissement des dégâts et l'augmentation des dégâts subis
            /*damageDealtOriginal = entityCible.damageDealt;
            damageTakenOriginal = entityCible.def;
            entityCible.damageDealt = damageDealtOriginal / ralentissementSupplementaire;
            entityCible.def = damageTakenOriginal * ralentissementSupplementaire;
            Debug.Log($"Dégâts de {targetObject.name} divisés par 2, dégâts subis multipliés par 2");
            */
        }

        // Si un NavMeshAgent est présent, l'arrêter aussi
        navAgent = targetObject.GetComponent<NavMeshAgent>();
        if (navAgent != null)
        {
            navAgentVitesseOriginale = navAgent.speed;
            navAgent.speed = navAgentVitesseOriginale / ralentissementSupplementaire;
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
            /*
            entityCible.damageDealt = damageDealtOriginal;
            entityCible.def = damageTakenOriginal;
            */
            Debug.Log($"Effet PoisonGel terminé sur {targetObject.name}, vitesse restaurée à {vitesseOriginale}");
            Debug.Log($"Dégâts restaurés pour {targetObject.name}");
        }

        // Restaurer l'état du NavMeshAgent
        if (navAgent != null)
        {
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
            entityCible.speed =entityCible.speed / ralentissementSupplementaire;
        }
        if (navAgent != null)
        {
            navAgent.speed = navAgent.speed / ralentissementSupplementaire;
        }
    }
}
