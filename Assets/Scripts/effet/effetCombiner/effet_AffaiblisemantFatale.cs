using UnityEngine;
using System.Reflection;
// Effet combiné résultant de tout les effet
public class effet_AffaiblisemantFatale : Ieffet
{
    public float affaiblissement = 0.5f;
    private Entity entityCible;
    public float duration = 5f;

    private bool actives= false;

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
            for (int i = 0; i <= typeof(Entity).GetProperties().Length; i++)
            {
                // Apply the affaiblissement effect to all relevant properties
                PropertyInfo property = typeof(Entity).GetProperties()[i];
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
        for (int i=0; i<=typeof(Entity).GetProperties().Length; i++)
        {
            PropertyInfo property = typeof(Entity).GetProperties()[i];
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