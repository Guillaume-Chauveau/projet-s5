using UnityEngine;
//Guillaume Chauveau
public class effet_Gel : Ieffet
{
    // Pourcentage de ralentissement (0.5 = 50% plus lent)
    public float ralentissement = 0.5f;

    // La vitesse originale de la cible (pour la restaurer)
    private float vitesseOriginale;
    private Entity entityCible;
    private GameObject targetObject;

    private StatusEffectController statusController;

    private void OnEnable()
	{
		// Cherche le controller sur ce GameObject ou ses enfants (le script est enfant du Player)
		statusController = GetComponentInChildren<StatusEffectController>();
		statusController?.ApplyEffect(StatusEffectType.Freeze);
	}

	private void OnDisable()
	{
		statusController?.StopEffect(StatusEffectType.Freeze);
	}

    public override void Initialize(int initialStacks = 1)
    {
        base.Initialize(initialStacks);
        Debug.LogWarning("Effet gel initialisé");
        targetObject = gameObject;
        // Capture la vitesse originale pour la restaurer plus tard
        entityCible = targetObject.GetComponent<Entity>();
        if (entityCible != null)
        {
            vitesseOriginale = entityCible.speed;
            Debug.Log($"{targetObject.name} est ralenti de {ralentissement * stacks * 100}% (vitesse: {entityCible.speed})");
        }
    }

    public override bool Tick(float deltaTime, GameObject target)
    {
        // Réduit la durée restante
        remainingDuration -= deltaTime;

        // Met à jour la vitesse si le nombre de stacks change
        if (entityCible != null)
        {
            entityCible.speed = vitesseOriginale * (1f - (ralentissement * stacks));
            if (entityCible.speed < 0f)
            {
                entityCible.speed = 0f;
            }
        }

        return remainingDuration <= 0f;
    }

    public override void OnEnd(GameObject target)
    {
        // Restaure la vitesse originale quand l'effet se termine
        if (entityCible != null)
        {
            entityCible.speed = vitesseOriginale;
            Debug.Log($"Effet de gel terminé sur {targetObject.name}, vitesse restaurée à {vitesseOriginale}");
        }
    }

    public override void OnStack(int addedStacks)
    {
        base.OnStack(addedStacks);
        
        // Met à jour le ralentissement avec les nouveaux stacks
        if (entityCible != null)
        {
            entityCible.speed = vitesseOriginale * (1f - (ralentissement * stacks));
            if (entityCible.speed < 0f)
            {
                entityCible.speed = 0f; // Empêche la vitesse négative
            }
            Debug.Log($"{targetObject.name} est maintenant ralenti de {ralentissement * stacks * 100}% (vitesse: {entityCible.speed})");
        }
    }
}