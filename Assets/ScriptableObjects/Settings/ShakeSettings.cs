/**
 * -------------------------------------------------------------
 * Auteur : Clément Gelin
 * -------------------------------------------------------------
 */

using UnityEngine;

[CreateAssetMenu(menuName = "Settings/Shake Settings")]
public class ShakeSettings : ScriptableObject
{
    [Range(0f, 2f)] public float shakeStrength = 0f;
}