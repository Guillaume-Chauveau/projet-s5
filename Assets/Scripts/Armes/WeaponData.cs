using UnityEngine;

[System.Serializable]
public class WeaponData
{
    public string name;
    public int level;
    public string type; // "distance" or "melee"
    public int damage;
    public float critical; // critical hit chance in percentage
    public int cooldown;
    public int bulletSpeed; // only for distance
    public bool isSpecial;
    public int DPS; // Damage Per Second for special weapons
    public int duration; // in seconds, only for special weapons
    public string prefabPath; // Path to the prefab in Resources folder 
}
