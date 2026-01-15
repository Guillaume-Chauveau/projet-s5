using UnityEngine;
//Guillaume Chauveau
public class effet_Brulure : Ieffet
{
	// dégâts par seconde par stack
	public float dps = 1f;

	private float tickAccumulator = 0f;
	private float damageAccumulator = 0f;

	private StatusEffectController statusController;

	private void OnEnable()
	{
		// Cherche le controller sur ce GameObject ou ses enfants (le script est enfant du Player)
		statusController = GetComponentInChildren<StatusEffectController>();
		statusController?.ApplyEffect(StatusEffectType.Burn);
	}

	private void OnDisable()
	{
		statusController?.StopEffect(StatusEffectType.Burn);
	}

	public override void Initialize(int initialStacks = 1)
	{
		base.Initialize(initialStacks);
		tickAccumulator = 0f;
		Debug.LogWarning("Effet brulure initialisé");
	}

	public override bool Tick(float deltaTime, GameObject target)
	{
		// on accumule le temps et applique les dégâts en continu
		tickAccumulator += deltaTime;

		// Applique des dégâts fractionnaires proportionnels à deltaTime pour une application lisse
		float damageThisFrame = dps * stacks * deltaTime;

		// Essaye d'appliquer les dégâts au composant Entity si présent
		var entity = target.GetComponent<Entity>();
		if (entity != null)
		{
			damageAccumulator += damageThisFrame;
			int toDeal = Mathf.FloorToInt(damageAccumulator);
			if (toDeal > 0)
			{
				// Correction : la brûlure doit toujours enlever au moins 1 PV par tick si la défense annule tout
				int beforePV = entity.pv;
				entity.dealDammage(toDeal);
				int afterPV = entity.pv;
				/*
				if (afterPV == beforePV)
				{
					// Si la défense annule tout, on force 1 PV retiré
					entity.pv = Mathf.Max(0, entity.pv - 1);
					if (entity.pv == 0)
					{
						entity.death();
					}
				}
				*/
				damageAccumulator -= toDeal;
			}
		}

		// Reduce duration and indicate expiry
		remainingDuration -= deltaTime;
		return remainingDuration <= 0f;
	}
}
