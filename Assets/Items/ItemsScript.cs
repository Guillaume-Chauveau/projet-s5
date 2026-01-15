/**
 * -------------------------------------------------------------
 * Auteur : Naomie Fazer
 * -------------------------------------------------------------
 */

using UnityEngine;

[CreateAssetMenu(fileName = "item", menuName = "inventaire/item")]

public class Items : ScriptableObject
{
    public int id;
    public string name;
    public string description;
    public Sprite image;
    public int hpRecovered;
    public int prix;
    public float speedBonus;
    public int damageMalus;
    public float staminaBonus;
    public int defBonus;
    public int luckBonus;
    public int poisonNulifie;
    public int expBonus;
    public int maxNbItem;
    public int value;
}
