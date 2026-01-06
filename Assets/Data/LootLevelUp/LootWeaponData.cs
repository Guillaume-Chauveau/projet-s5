using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LootWeaponData", menuName = "Scriptable Objects/LootWeaponData")]
public class LootWeaponData : ScriptableObject
{
    public List<PoolEntryWeapon> poolSpawn;
}

[Serializable]
public class PoolEntryWeapon
{
    public GameObject entity;
    public int coef;
}