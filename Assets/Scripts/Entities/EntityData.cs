using UnityEngine;

[CreateAssetMenu(fileName = "EntityData", menuName = "Scriptable Objects/EntityData")]
public class EntityData : ScriptableObject
{
    public int pv_max;
    public int pc_max;
    public float speed;
    public int def;
    public int luck;
    public int stamina_max;
}
