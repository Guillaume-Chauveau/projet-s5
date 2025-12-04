using UnityEngine;

[CreateAssetMenu(fileName = "WeaponStats", menuName = "Stats/Weapon Stats")]
public class WeaponStats : StatDefinition
{
    [Header("Core")]
    [SerializeField]
    private int baseDamage = 1;

    [SerializeField]
    private float cooldown = 1f;

    [SerializeField]
    private float range = 1f;

    [SerializeField, Range(0f, 100f)]
    private float criticalChance;

    [SerializeField]
    private bool isSpecial;

    [Header("Distance")]
    [SerializeField]
    private int bulletSpeed = 10;

    [SerializeField]
    private GameObject projectilePrefab;

    [Header("Special")]
    [SerializeField]
    private int dps;

    [SerializeField]
    private int duration;

    [Header("Visuals")]
    [SerializeField]
    private GameObject modelPrefab;

    [Header("Legacy Bridge")]
    [SerializeField]
    private ArmeData legacyArmeData;

    [SerializeField]
    private FusionData legacyFusionData;

    public int BaseDamage => baseDamage;

    public float Cooldown => cooldown;

    public float Range => range;

    public float CriticalChance => criticalChance;

    public bool IsSpecial => isSpecial;

    public int BulletSpeed => bulletSpeed;

    public GameObject ProjectilePrefab => projectilePrefab;

    public int Dps => dps;

    public int Duration => duration;

    public GameObject ModelPrefab => modelPrefab;

    public ArmeData LegacyArmeData => legacyArmeData;

    public FusionData LegacyFusionData => legacyFusionData;
}
