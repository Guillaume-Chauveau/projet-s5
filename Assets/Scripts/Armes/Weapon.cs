using UnityEngine;

public class Weapon : MonoBehaviour
{
    protected int level;
    public int damage;
    public float cooldown;
    public float range = 1f;
    protected float critical;

    // Optional reference to the ScriptableObject that describes this weapon
    public ArmeData armeData;
    // If this weapon was created from a fusion recipe, keep a reference
    public FusionData fusionData;

    // Instance of the visual model (if any)
    private GameObject modelInstance;

    // Apply values from a ScriptableObject (useful when creating from data assets)
    public void ApplyArmeData(ArmeData data)
    {
        if (data == null) return;
        armeData = data;
        damage = data.damage;
        cooldown = data.cooldown;
        range = data.range;

        if (modelInstance != null)
        {
            Destroy(modelInstance);
            modelInstance = null;
        }

        if (data.armeModel != null)
        {
            modelInstance = Instantiate(data.armeModel, this.transform);
            modelInstance.name = data.nomArme + "_Model";
        }
    }

    // Set stats directly (used by fusion routine)
    public void SetStats(int damage, float cooldown, float range)
    {
        this.damage = damage;
        this.cooldown = cooldown;
        this.range = range;
    }

    // Apply values from a FusionData (ScriptableObject describing a fusion)
    public void ApplyFusionData(FusionData data)
    {
        if (data == null) return;
        fusionData = data;
        // keep armeData null because this is a fused weapon
        armeData = null;
        damage = data.damage;
        cooldown = data.cooldown;
        range = data.range;

        if (modelInstance != null)
        {
            Destroy(modelInstance);
            modelInstance = null;
        }

        if (data.armeModel != null)
        {
            modelInstance = Instantiate(data.armeModel, this.transform);
            modelInstance.name = data.nomArme + "_Model";
        }
    }

    public void attack()
    {
        return;
    }
    public void levelup()
    {
        level++;
    }

}
