using UnityEngine;

public class Weapon : MonoBehaviour
{
    protected int level;
    public int damage;
    public float cooldown;
    public float range = 1f;
    protected float critical;

    [Header("Centralized Stats")]
    [SerializeField]
    private WeaponStats statsDefinition;

    [SerializeField]
    private bool applyStatsOnAwake;

    // Optional reference to the ScriptableObject that describes this weapon
    public ArmeData armeData;
    // If this weapon was created from a fusion recipe, keep a reference
    public FusionData fusionData;

    // Instance of the visual model (if any)
    private GameObject modelInstance;

    protected virtual void Awake()
    {
        if (applyStatsOnAwake && statsDefinition != null)
        {
            ApplyWeaponStats(statsDefinition, true);
        }
    }

    // Apply values from a ScriptableObject (useful when creating from data assets)
    public void ApplyArmeData(ArmeData data)
    {
        if (data == null) return;
        armeData = data;
        damage = data.damage;
        cooldown = data.cooldown;
        range = data.range;

        ReplaceModel(data.armeModel, data.nomArme);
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

        ReplaceModel(data.armeModel, data.nomArme);
    }

    public void ApplyWeaponStats(WeaponStats stats, bool overwriteExisting = true)
    {
        if (stats == null)
        {
            return;
        }

        statsDefinition = stats;

        if (overwriteExisting || damage == 0)
        {
            damage = stats.BaseDamage;
        }

        if (overwriteExisting || cooldown <= 0f)
        {
            cooldown = stats.Cooldown;
        }

        if (overwriteExisting || range <= 0f)
        {
            range = stats.Range;
        }

        if (overwriteExisting || critical <= 0f)
        {
            critical = stats.CriticalChance;
        }

        if (stats.LegacyArmeData != null)
        {
            armeData = stats.LegacyArmeData;
        }

        if (stats.LegacyFusionData != null)
        {
            fusionData = stats.LegacyFusionData;
        }

        ReplaceModel(stats.ModelPrefab, stats.DisplayName);

        ApplySpecializedWeaponStats(stats, overwriteExisting);
    }

    public void attack()
    {
        return;
    }
    public void levelup()
    {
        level++;
    }

    public virtual void addCooldown(float puissance)
    {
        // default: nothing
    }

    protected virtual void ApplySpecializedWeaponStats(WeaponStats stats, bool overwriteExisting)
    {
    }

    private void ReplaceModel(GameObject prefab, string label)
    {
        if (modelInstance != null)
        {
            if (Application.isPlaying)
            {
                Destroy(modelInstance);
            }
            else
            {
                DestroyImmediate(modelInstance);
            }
            modelInstance = null;
        }

        if (prefab == null)
        {
            return;
        }

        modelInstance = Instantiate(prefab, transform);
        if (!string.IsNullOrEmpty(label))
        {
            modelInstance.name = label + "_Model";
        }
    }

#if UNITY_EDITOR
    [ContextMenu("Apply Centralized Stats (Editor)")]
    private void ApplyCentralizedStatsFromContext()
    {
        if (statsDefinition != null)
        {
            ApplyWeaponStats(statsDefinition, true);
        }
    }
#endif
}
