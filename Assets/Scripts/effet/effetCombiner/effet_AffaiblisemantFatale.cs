using UnityEngine;
using System.Reflection;
//Bryan Leclerc 
// Effet combiné résultant de tout les effet
public class effet_AffaiblisemantFatale : Ieffet
{
    public float affaiblissement = 0.5f;
    private Entity entityCible;
    public float duration = 5f;

    private bool actives= false;

    private StatusEffectController statusController;

    private void OnEnable()
	{
		// Cherche le controller sur ce GameObject ou ses enfants (le script est enfant du Player)
		statusController = GetComponentInChildren<StatusEffectController>();
		statusController?.ApplyEffect(StatusEffectType.Burn);
        statusController?.ApplyEffect(StatusEffectType.Freeze);
        statusController?.ApplyEffect(StatusEffectType.Poison);
        statusController?.ApplyEffect(StatusEffectType.Paralysis);
	}

	private void OnDisable()
	{
		statusController?.StopEffect(StatusEffectType.Burn);
        statusController?.StopEffect(StatusEffectType.Freeze);
        statusController?.StopEffect(StatusEffectType.Poison);
        statusController?.StopEffect(StatusEffectType.Paralysis);
	}

    public override void Initialize(int initialStacks = 1)
    {
        base.Initialize(initialStacks);
        entityCible = gameObject.GetComponent<Entity>();
        remainingDuration = duration;
        Debug.LogWarning("Effet affaiblissement fatal initialisé");
    }

    public override bool Tick(float deltaTime, GameObject target)
    {
        if (!actives)
        {
            actives = true;
            foreach (PropertyInfo property in typeof(Entity).GetProperties())
            {
                // Apply the affaiblissement effect to all relevant properties
                if (property.CanRead && property.CanWrite)
                {
                    object currentValue = property.GetValue(entityCible);
                    if (currentValue is float)
                    {
                        float newValue = (float)currentValue * affaiblissement;
                        property.SetValue(entityCible, newValue);
                    }
                }
            }
        }
        remainingDuration -= deltaTime;
        return remainingDuration <= 0f;
    }
    public override void OnEnd(GameObject target)
    {
        // restaurer les stats initiale
        foreach (PropertyInfo property in typeof(Entity).GetProperties())
        {
            if (property.CanRead && property.CanWrite)
            {
                object currentValue = property.GetValue(entityCible);
                if (currentValue is float)
                {
                    float newValue = (float)currentValue / affaiblissement;
                    property.SetValue(entityCible, newValue);
                }
            }
        }
    }
}