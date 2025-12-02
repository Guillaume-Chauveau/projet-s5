using UnityEngine;
using UnityEngine.AI;

public class effet_paralysi : Ieffet
{
    // Conserve la vitesse originale pour restauration
    private float vitesseOriginale = 0f;
    private NavMeshAgent navAgent = null;
    private float navAgentVitesseOriginale = 0f;
    private bool navAgentWasStopped = false;

    private Entity entityCible;
    private GameObject targetObject;

    public override void Initialize(int initialStacks = 1)
    {
        base.Initialize(initialStacks);

        targetObject = gameObject;
        entityCible = targetObject.GetComponent<Entity>();

        // Capture et applique immédiatement l'immobilisation
        if (entityCible != null)
        {
            vitesseOriginale = entityCible.speed;
            entityCible.speed = 0f;
            Debug.Log($"{targetObject.name} paralysé (speed -> 0)");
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
