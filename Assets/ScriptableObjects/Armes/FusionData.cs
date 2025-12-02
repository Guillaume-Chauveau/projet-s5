using UnityEngine;

[CreateAssetMenu(fileName = "FusionData", menuName = "Armes/FusionData")]
public class FusionData : ScriptableObject
{

    public string nomArme;
    public string description;
    public int damage = 1;
    public float cooldown = 1.5f;
    public float range = 1;
    public GameObject armeModel;
    public ArmeData Arme1;
    public ArmeData Arme2;

}
