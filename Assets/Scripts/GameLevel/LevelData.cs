/**
 * -------------------------------------------------------------
 * Auteur : Ethan Guillot
 * -------------------------------------------------------------
 */

using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelData", menuName = "Scriptable Objects/LevelData")]
public class LevelData : ScriptableObject
{
    public float spawn_rate;
    public List<PoolEntry> poolSpawn;
}

[Serializable]
public class PoolEntry
{
    public GameObject entity;
    public float proba_spawn;
}