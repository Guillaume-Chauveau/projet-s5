using UnityEngine;

//Guillaume Chauveau
public class effet_ParaPoison : Ieffet
{
    [Header("Paramètres ParaPoison")]
    public int damagePerTick = 2; // Dégats par tick de mouvement
    public float tickInterval = 0.3f; // Fréquence des dégats en secondes
    public float movementThreshold = 0.01f; // Seuil de détection de mouvement

    private Vector3 lastPosition;
    private float tickTimer = 0f;
    private Entity targetEntity;

    private StatusEffectController statusController;

    private void OnEnable()
	{
		// Cherche le controller sur ce GameObject ou ses enfants (le script est enfant du Player)
		statusController = GetComponentInChildren<StatusEffectController>();
		statusController?.ApplyEffect(StatusEffectType.Paralysis);
        statusController?.ApplyEffect(StatusEffectType.Poison);
	}
    
	private void OnDisable()
	{
		statusController?.StopEffect(StatusEffectType.Paralysis);
        statusController?.StopEffect(StatusEffectType.Poison);
	}

    public override void Initialize(int initialStacks = 1)
    {
        base.Initialize(initialStacks);
        Debug.LogWarning("Effet ParaPoison initialisé");
        // On récupère l'entité sur laquelle l'effet est attaché
        targetEntity = GetComponent<Entity>();
        
        // On initialise la dernière position connue
        lastPosition = transform.position;
    }

    public override bool Tick(float deltaTime, GameObject target)
    {
        // Si pas d'entité, on ne fait rien de spécial à part décrémenter le temps
        if (targetEntity == null)      
        {
            remainingDuration -= deltaTime;
            return remainingDuration <= 0f;
        }

        // Calcul de la distance parcourue depuis la dernière frame
        float distanceMoved = Vector3.Distance(transform.position, lastPosition);

        // Si l'entité a bougé au delà du seuil (pour éviter de punir les micro-mouvements de physique)
        if (distanceMoved > movementThreshold)
        {
            tickTimer += deltaTime;
            
            // Si on bouge depuis assez longtemps pour déclencher un tick de dégats
            if (tickTimer >= tickInterval)
            {
                // Dégâts proportionnels aux stacks (plus on est infecté, plus ça fait mal)
                int totalDamage = damagePerTick * stacks;
                
                // On utilise dealPoisonDammage pour respecter les résistances éventuelles
                targetEntity.dealPoisonDammage(totalDamage);
                
                // On reset le timer pour le prochain tick
                tickTimer = 0f;
            }
        }
        else
        {
            // Si on s'arrête, on peut choisir de reset le timer ou de le laisser en pause.
            // Le reset est plus gentil pour le joueur (il doit bouger en continu pour prendre des dégâts)
            tickTimer = 0f; 
        }

        // Mettre à jour la dernière position pour la prochaine frame
        lastPosition = transform.position;

        // Gestion de la durée de vie de l'effet
        remainingDuration -= deltaTime;
        return remainingDuration <= 0f;
    }
}
