using UnityEngine;

[CreateAssetMenu(fileName = "ArmeData", menuName = "Armes/ArmeData")]
public class ArmeData : ScriptableObject
{
    public string nomArme;
    public string description;
    public int damage = 1;
    public float cooldown = 1.5f;
    public float range = 1;
    public GameObject armeModel;

}
