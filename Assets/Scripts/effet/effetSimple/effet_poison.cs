using UnityEngine;
//Guillaume Chauveau
public class effet_poison : Ieffet
{
    [SerializeField]
    public int réduction_de_vie = 10;
	private float tickAccumulator = 0f;
    private bool active = false;

    private StatusEffectController statusController;

    private void OnEnable()
	{
		// Cherche le controller sur ce GameObject ou ses enfants (le script est enfant du Player)
		statusController = GetComponentInChildren<StatusEffectController>();
		statusController?.ApplyEffect(StatusEffectType.Poison);
	}

	private void OnDisable()
	{
		statusController?.StopEffect(StatusEffectType.Poison);
	}

	public override void Initialize(int initialStacks = 1)
	{
		base.Initialize(initialStacks);
		tickAccumulator = 0f;
        active = false;
        Debug.LogWarning("Effet poison initialisé");
    }

	public override bool Tick(float deltaTime, GameObject target)
	{
		// on accumule le temps et applique les dégâts en continu
		tickAccumulator += deltaTime;
        if (!active)
        {
            var entity = target.GetComponent<Entity>();
            if (entity != null)
            {
                int damage = Mathf.RoundToInt((réduction_de_vie + tickAccumulator) * stacks);
                entity.dealPoisonDammage(damage);
            }
            active = true;
        }
        // Reduce duration and indicate expiry
        remainingDuration -= deltaTime;
		return remainingDuration <= 0f;
	}
    public override void OnEnd(GameObject target)
    {
        Debug.Log("entré dans end");
        var entity = target.GetComponent<Entity>();
        if (entity != null)
        {
            entity.pv_max += réduction_de_vie;
        }
    }
}
