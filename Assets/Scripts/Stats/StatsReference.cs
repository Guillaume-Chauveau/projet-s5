using UnityEngine;

public class StatsReference : MonoBehaviour
{
    /*
    private enum StatsType
    {
        Weapon,
        Character,
        Enemy
    }

    [SerializeField]
    private StatsType statsType;

    [SerializeField]
    private string identifier;

    [SerializeField]
    private StatsDatabase database;

    [SerializeField]
    private bool applyOnAwake = true;

    [SerializeField]
    private Weapon weaponOverride;

    [SerializeField]
    private Entity entityOverride;

    private void Awake()
    {
        if (applyOnAwake)
        {
            Apply();
        }
    }

    public void Apply()
    {
        var targetDatabase = database != null ? database : StatsDatabase.Active;
        if (targetDatabase == null)
        {
            Debug.LogWarning("StatsReference: no StatsDatabase available.");
            return;
        }

        switch (statsType)
        {
            case StatsType.Weapon:
                ApplyWeaponStats(targetDatabase);
                break;
            case StatsType.Character:
                ApplyCharacterStats(targetDatabase);
                break;
            case StatsType.Enemy:
                ApplyEnemyStats(targetDatabase);
                break;
        }
    }

    private void ApplyWeaponStats(StatsDatabase targetDatabase)
    {
        var stats = targetDatabase.GetWeaponOrNull(identifier);
        if (stats == null)
        {
            Debug.LogWarning($"StatsReference: weapon stats '{identifier}' not found.");
            return;
        }

        var targetWeapon = weaponOverride != null ? weaponOverride : GetComponent<Weapon>();
        if (targetWeapon == null)
        {
            Debug.LogWarning("StatsReference: no Weapon component found to apply stats.");
            return;
        }

        targetWeapon.ApplyWeaponStats(stats, true);
    }

    private void ApplyCharacterStats(StatsDatabase targetDatabase)
    {
        var stats = targetDatabase.GetCharacterOrNull(identifier);
        if (stats == null)
        {
            Debug.LogWarning($"StatsReference: character stats '{identifier}' not found.");
            return;
        }

        var targetEntity = entityOverride != null ? entityOverride : GetComponent<Entity>();
        if (targetEntity == null)
        {
            Debug.LogWarning("StatsReference: no Entity component found to apply stats.");
            return;
        }

        targetEntity.ApplyCharacterStats(stats, true);
    }

    private void ApplyEnemyStats(StatsDatabase targetDatabase)
    {
        var stats = targetDatabase.GetEnemyOrNull(identifier);
        if (stats == null)
        {
            Debug.LogWarning($"StatsReference: enemy stats '{identifier}' not found.");
            return;
        }

        var targetEntity = entityOverride != null ? entityOverride : GetComponent<Ennemi>();
        if (targetEntity == null)
        {
            Debug.LogWarning("StatsReference: no Ennemi component found to apply enemy stats.");
            return;
        }

        targetEntity.ApplyCharacterStats(stats, true);
    }

#if UNITY_EDITOR
    [ContextMenu("Apply Stats Now")]
    private void ApplyFromContextMenu()
    {
        Apply();
    }
#endif

*/
}
