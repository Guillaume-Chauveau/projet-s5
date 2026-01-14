using UnityEngine;

/////////////////////////////////
// Auteur : Simon LESIRE-OGREL //
/////////////////////////////////

public abstract class WeaponEffect : MonoBehaviour
{
    // Elle sert à recevoir les dégâts envoyés par le script MeleeWeapon.
    [HideInInspector] public int damageValue;

    // On stocke les effets élémentaires à appliquer (feu, glace, etc...)
    [HideInInspector] public Ieffet effectPrefab; 
    [HideInInspector] public int effectStacks;

    // Les scripts qui héritent cette fonction l'utilisent pour appeller la méthode faisant les dégâts.
    public abstract void LaunchImpact();
}