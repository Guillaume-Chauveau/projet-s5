using UnityEngine;

// Effet combiné résultant de Brulure + Paralysie.
// Comportement : applique un dégât instantané proportionnel aux stacks et immobilise la cible.
public class effet_BrulurePara : Ieffet
{
    // Dégâts instantanés par stack à l'application
    public float burstDamagePerStack = 5f;

    private Entity entityCible;
    private float vitesseOriginale;
    private bool appliedBurst = false;

    private StatusEffectController statusController;

    private void OnEnable()
	{
		// Cherche le controller sur ce GameObject ou ses enfants (le script est enfant du Player)
		statusController = GetComponentInChildren<StatusEffectController>();
		statusController?.ApplyEffect(StatusEffectType.Burn);
        statusController?.ApplyEffect(StatusEffectType.Paralysis);
	}

	private void OnDisable()
	{
		statusController?.StopEffect(StatusEffectType.Burn);
        statusController?.StopEffect(StatusEffectType.Paralysis);
	}

    public override void Initialize(int initialStacks = 1)
    {
        base.Initialize(initialStacks);

        entityCible = gameObject.GetComponent<Entity>();
        if (entityCible != null)
        {
            vitesseOriginale = entityCible.speed;
            // Immobiliser comme la paralysie
            entityCible.speed = 0f;
        }
        appliedBurst = false;
    }

    public override bool Tick(float deltaTime, GameObject target)
    {
        // Appliquer le burst une seule fois lors du premier Tick
        if (!appliedBurst)
        {
            appliedBurst = true;
            if (entityCible != null)
            {
                int dmg = Mathf.FloorToInt(entityCible.pv_max * 0.5f);
                if (dmg > 0)
                {
                    entityCible.dealDammage(dmg);
                    Debug.Log($"{target.name} perd instantanément la moitié de sa vie max ({dmg} PV) (effet Brulure+Paralysie)");
                }
            }
        }

        // réduire durée
        remainingDuration -= deltaTime;
        return remainingDuration <= 0f;
    }

    public override void OnEnd(GameObject target)
    {
        // restaurer la vitesse
        if (entityCible != null)
        {
            entityCible.speed = vitesseOriginale;
        }
    }
}
