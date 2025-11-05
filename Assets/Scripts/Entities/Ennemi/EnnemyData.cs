using UnityEngine;

[CreateAssetMenu(fileName = "EnnemiData", menuName = "Scriptable Objects/EnnemiData")]
public class EnnemiData : EntityData
{
    public int degats_base;
    public float porteeAttaque_base;
    public float porteeFuite_base;
    public float delaiAttaque_base;
    public float distanceDetection;
    public string nom;

    public GameObject bulletPrefab; 

}
