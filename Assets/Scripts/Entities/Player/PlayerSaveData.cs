/**
 * -------------------------------------------------------------
 * Auteur : Ethan Guillot
 * -------------------------------------------------------------
 */

using UnityEngine;

[CreateAssetMenu(fileName = "PlayerSaveData", menuName = "Scriptable Objects/PlayerSaveData")]
public class PlayerSaveData : EntityData
{
    public int pv;
    public int pc;
    public float stamina;

    public int expActuel;
    public int expMax;
    public int niveauActuel;

}
