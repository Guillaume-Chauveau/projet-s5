using UnityEngine;

public class effet_Brulure : Ieffet
{
	// dégâts par seconde par stack
	public float dps = 1f;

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
			float damageThisFrame = dps * stacks * deltaTime;

			// Essaye d'appliquer les dégâts au composant Entity si présent
			// Le projet utilise Entity.dealDammage(int) pour le joueur et les ennemis.
			// On accumule les dégâts fractionnaires ici et on envoie un entier lorsque >= 1.
			var entity = target.GetComponent<Entity>();
			if (entity != null)
			{
				damageAccumulator += damageThisFrame;
				int toDeal = Mathf.FloorToInt(damageAccumulator);
				if (toDeal > 0)
				{
					entity.dealDammage(toDeal);
					damageAccumulator -= toDeal;
				}
			}
		else
		{
			// fallback: log (remove in production)
			// Debug.Log(target.name + " takes " + damageThisFrame + " fire damage (brulure)");
		}

		// Reduce duration and indicate expiry
		remainingDuration -= deltaTime;
		return remainingDuration <= 0f;
	}
}
