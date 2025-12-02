using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "StatsDatabase", menuName = "Stats/Stats Database")]
public class StatsDatabase : ScriptableObject
{
    public const string DefaultResourcesPath = "Stats/StatsDatabase";

    private static StatsDatabase active;

    [SerializeField]
    private List<WeaponStats> weaponStats = new List<WeaponStats>();

    [SerializeField]
    private List<CharacterStats> characterStats = new List<CharacterStats>();

    [SerializeField]
    private List<EnemyStats> enemyStats = new List<EnemyStats>();

    private Dictionary<string, WeaponStats> weaponLookup;
    private Dictionary<string, CharacterStats> characterLookup;
    private Dictionary<string, EnemyStats> enemyLookup;

    public static StatsDatabase Active
    {
        get
        {
            if (active != null)
            {
                return active;
            }

            active = Resources.Load<StatsDatabase>(DefaultResourcesPath);
            if (active != null)
            {
                active.BuildLookups();
            }
            return active;
        }
    }

    private void OnEnable()
    {
        if (active == null)
        {
            active = this;
        }
        BuildLookups();
    }

    public static void SetActive(StatsDatabase database)
    {
        if (database == null)
        {
            return;
        }

        active = database;
        active.BuildLookups();
    }

    public IReadOnlyList<WeaponStats> Weapons => weaponStats;

    public IReadOnlyList<CharacterStats> Characters => characterStats;

    public IReadOnlyList<EnemyStats> Enemies => enemyStats;

    public bool TryGetWeapon(string id, out WeaponStats stats)
    {
        EnsureLookups();
        if (string.IsNullOrEmpty(id) || weaponLookup == null)
        {
            stats = null;
            return false;
        }

        return weaponLookup.TryGetValue(id, out stats);
    }

    public bool TryGetCharacter(string id, out CharacterStats stats)
    {
        EnsureLookups();
        if (string.IsNullOrEmpty(id) || characterLookup == null)
        {
            stats = null;
            return false;
        }

        return characterLookup.TryGetValue(id, out stats);
    }

    public bool TryGetEnemy(string id, out EnemyStats stats)
    {
        EnsureLookups();
        if (string.IsNullOrEmpty(id) || enemyLookup == null)
        {
            stats = null;
            return false;
        }

        return enemyLookup.TryGetValue(id, out stats);
    }

    public WeaponStats GetWeaponOrNull(string id)
    {
        return TryGetWeapon(id, out var stats) ? stats : null;
    }

    public CharacterStats GetCharacterOrNull(string id)
    {
        return TryGetCharacter(id, out var stats) ? stats : null;
    }

    public EnemyStats GetEnemyOrNull(string id)
    {
        return TryGetEnemy(id, out var stats) ? stats : null;
    }

    public void RegisterWeapon(WeaponStats stats, bool overwrite = true)
    {
        if (stats == null)
        {
            return;
        }

        if (!weaponStats.Contains(stats))
        {
            weaponStats.Add(stats);
        }

        EnsureLookups();
        if (overwrite || !weaponLookup.ContainsKey(stats.Id))
        {
            weaponLookup[stats.Id] = stats;
        }
    }

    public void RegisterCharacter(CharacterStats stats, bool overwrite = true)
    {
        if (stats == null)
        {
            return;
        }

        if (!characterStats.Contains(stats))
        {
            characterStats.Add(stats);
        }

        EnsureLookups();
        if (overwrite || !characterLookup.ContainsKey(stats.Id))
        {
            characterLookup[stats.Id] = stats;
        }
    }

    public void RegisterEnemy(EnemyStats stats, bool overwrite = true)
    {
        if (stats == null)
        {
            return;
        }

        if (!enemyStats.Contains(stats))
        {
            enemyStats.Add(stats);
        }

        EnsureLookups();
        if (overwrite || !enemyLookup.ContainsKey(stats.Id))
        {
            enemyLookup[stats.Id] = stats;
        }
    }

    public void BuildLookups()
    {
        weaponLookup = BuildLookup(weaponStats);
        characterLookup = BuildLookup(characterStats);
        enemyLookup = BuildLookup(enemyStats);
    }

    private Dictionary<string, T> BuildLookup<T>(List<T> source) where T : StatDefinition
    {
        if (source == null || source.Count == 0)
        {
            return new Dictionary<string, T>();
        }

        var lookup = new Dictionary<string, T>();
        for (var i = 0; i < source.Count; i++)
        {
            var entry = source[i];
            if (entry == null)
            {
                continue;
            }

            var key = entry.Id;
            if (string.IsNullOrEmpty(key))
            {
                continue;
            }

            if (lookup.ContainsKey(key))
            {
                Debug.LogWarning($"Duplicate stat identifier '{key}' found in {name}. Keeping last entry.");
            }

            lookup[key] = entry;
        }

        return lookup;
    }

    private void EnsureLookups()
    {
        if (weaponLookup == null || characterLookup == null || enemyLookup == null)
        {
            BuildLookups();
        }
    }
}
