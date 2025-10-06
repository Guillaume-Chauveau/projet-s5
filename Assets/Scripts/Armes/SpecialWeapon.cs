using UnityEngine;

public abstract class SpecialWeapon : Weapon
{
    protected int DPS; // Damage Over Time. EX : degats de feu dans le temps.
    protected int duration; // La durée du DPS.
}
