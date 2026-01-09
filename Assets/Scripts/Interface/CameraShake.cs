/**
 * -------------------------------------------------------------
 * Auteur : Clément Gelin
 * -------------------------------------------------------------
 */

using UnityEngine;
using System.Collections;

public class CameraShake : MonoBehaviour
{
    [SerializeField] ShakeSettings settings;

    public void TriggerShake(float duration, float magnitude = 1f)
    {
        // magnitude = intensité de base fournie par l'évènement
        float baseMagnitude = magnitude >= 0f ? magnitude : 0.4f;
        float multiplier;

        // settings.shakeStrength agit comme un multiplicateur choisi par le joueur
        if (settings == null){
            multiplier = 1f;
        }else{
            multiplier = settings.shakeStrength;
        }

        float strength = baseMagnitude * multiplier;
        Debug.Log("SHAKE: base: " + baseMagnitude + " mult: " + multiplier + " strength: " + strength);
        StopAllCoroutines();
        StartCoroutine(Shake(duration, strength));
    }

    IEnumerator Shake(float duration, float magnitude)
    {
        Vector3 originalPos = transform.localPosition;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;
            transform.localPosition = new Vector3(originalPos.x + x, originalPos.y + y, originalPos.z);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.localPosition = originalPos;
    }
}