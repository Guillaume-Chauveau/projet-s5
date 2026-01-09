using UnityEngine;

[CreateAssetMenu(fileName = "NewWeaponData", menuName = "Weapon/WeaponDataSO")]
public class WeaponDataSO : ScriptableObject
{
    public string weaponName;
    [TextArea] public string description;
    public Sprite icon;
    public GameObject weaponPrefab;
    public Vector3 spawnScale = Vector3.one;

    [Header("Audio")]
    public AudioClip attackSound;
}
