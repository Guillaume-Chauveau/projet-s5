using UnityEngine;

[CreateAssetMenu(fileName = "item", menuName = "inventaire/item")]

public class Items : ScriptableObject
{
    public int id;
    public string name;
    public string description;
    public Sprite image;
    public int hpRecovered;
    public int attackBonus;
    public int prix;
    public int speedBonus;
}
