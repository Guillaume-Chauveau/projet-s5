using UnityEngine;

[CreateAssetMenu(fileName = "CharacterStats", menuName = "Stats/Character Stats")]
public class CharacterStats : StatDefinition
{
    [Header("Vitals")]
    [SerializeField]
    private int maxHealth = 10;

    [SerializeField]
    private int maxMana;

    [SerializeField]
    private float maxStamina = 100f;

    [Header("Attributes")]
    [SerializeField]
    private float moveSpeed = 5f;

    [SerializeField]
    private int defense;

    [SerializeField]
    private int luck;

    [Header("Legacy Bridge")]
    [SerializeField]
    private EntityData legacyEntityData;

    public int MaxHealth => maxHealth;

    public int MaxMana => maxMana;

    public float MaxStamina => maxStamina;

    public float MoveSpeed => moveSpeed;

    public int Defense => defense;

    public int Luck => luck;

    public EntityData LegacyEntityData => legacyEntityData;
}
