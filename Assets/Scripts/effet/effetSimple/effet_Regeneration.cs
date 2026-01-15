using UnityEngine;
//Guillaume Chauveau
public class effet_Regeneration : Ieffet
{
	// dégâts par seconde par stack
	public float regene = 1f;

	private float tickAccumulator = 0f;
	private float damageAccumulator = 0f;

	public override void Initialize(int initialStacks = 1)
	{
		base.Initialize(initialStacks);
		tickAccumulator = 0f;
	}

	public override bool Tick(float deltaTime, GameObject target)
	{
		// on accumule le temps et applique les dégâts en continu
		tickAccumulator += deltaTime;

		// Applique des dégâts fractionnaires proportionnels à deltaTime pour une application lisse
		float damageThisFrame = regene * stacks * deltaTime;

		// Essaye d'appliquer les dégâts au composant Entity si présent
		var entity = target.GetComponent<Entity>();
		if (entity != null)
		{
			damageAccumulator += damageThisFrame;
			int toDeal = Mathf.FloorToInt(damageAccumulator);
			if (toDeal > 0)
			{
				entity.heal(toDeal);
			}
		}
		// Reduce duration and indicate expiry
		remainingDuration -= deltaTime;
		return remainingDuration <= 0f;
	}
}
