using UnityEngine;

[CreateAssetMenu(fileName = "EnemyStats", menuName = "Stats/Enemy Stats")]
public class EnemyStats : CharacterStats
{
    [Header("Combat")]
    [SerializeField]
    private int baseDamage = 1;

    [SerializeField]
    private float attackRange = 1f;

    [SerializeField]
    private float fleeRange = 2f;

    [SerializeField]
    private float attackDelay = 1f;

    [SerializeField]
    private float detectionDistance = 5f;

    [Header("Distance Weapon")]
    [SerializeField]
    private GameObject bulletPrefab;

    [Header("Legacy Bridge")]
    [SerializeField]
    private EnnemiData legacyEnemyData;

    public int BaseDamage => baseDamage;

    public float AttackRange => attackRange;

    public float FleeRange => fleeRange;

    public float AttackDelay => attackDelay;

    public float DetectionDistance => detectionDistance;

    public GameObject BulletPrefab => bulletPrefab;

    public EnnemiData LegacyEnemyData => legacyEnemyData;
}
