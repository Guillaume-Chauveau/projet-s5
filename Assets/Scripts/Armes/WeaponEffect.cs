using UnityEngine;

public abstract class WeaponEffect : MonoBehaviour
{
    // variable de passage entre le script des armes speciaux et meleeWeapon
    [HideInInspector] public int damageValue;

    public abstract void LaunchImpact();
}
