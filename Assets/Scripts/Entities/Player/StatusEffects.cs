/**
 * -------------------------------------------------------------
 * Auteur : Clément Gelin
 * -------------------------------------------------------------
 */

using UnityEngine;

public enum StatusEffectType { None, Burn, Poison, Freeze, Paralysis }

public class StatusEffectController : MonoBehaviour
{
    [Header("Réglages")]
    public float defaultDuration = 3f;

    [Header("Liens vers les Particules (Enfants)")]
    public ParticleSystem burnParticles;
    public ParticleSystem poisonParticles;
    public ParticleSystem freezeParticles;
    public ParticleSystem paralysisParticles;

    private float[] activeTimers;

    [Header("UI Reference")]
    public StatusUIManager uiManager;

    void Start()
    {
        int enumLength = System.Enum.GetNames(typeof(StatusEffectType)).Length;
        activeTimers = new float[enumLength];
    }

    void Update()
    {
        for (int i = 0; i < activeTimers.Length; i++)
        {
            if (activeTimers[i] > 0)
            {
                activeTimers[i] -= Time.deltaTime;

                if (activeTimers[i] <= 0)
                {
                    StopEffect((StatusEffectType)i);
                }
            }
        }

        // --- TESTS ---

        if (Input.GetKeyDown(KeyCode.B)) ApplyEffect(StatusEffectType.Burn);
        if (Input.GetKeyDown(KeyCode.P)) ApplyEffect(StatusEffectType.Poison);
        if (Input.GetKeyDown(KeyCode.F)) ApplyEffect(StatusEffectType.Freeze);
        if (Input.GetKeyDown(KeyCode.C)) ClearAllEffects();
    }

    public void ApplyEffect(StatusEffectType effect)
    {
        if (effect == StatusEffectType.None) return;

        activeTimers[(int)effect] = defaultDuration;

        ParticleSystem targetPS = GetParticleSystem(effect);

        if (targetPS != null && !targetPS.isPlaying)
        {
            targetPS.Play();
            if (uiManager != null) uiManager.ToggleIcon(effect, true);
        }
    }

    private void StopEffect(StatusEffectType effect)
    {
        ParticleSystem targetPS = GetParticleSystem(effect);
        if (targetPS != null)
        {
            targetPS.Stop();
            if (uiManager != null) uiManager.ToggleIcon(effect, false);
        }
    }

    public void ClearAllEffects()
    {
        for (int i = 0; i < activeTimers.Length; i++)
        {
            activeTimers[i] = 0;
            StopEffect((StatusEffectType)i);
        }
    }

    // Petite fonction utilitaire pour convertir l'Enum en ParticleSystem
    private ParticleSystem GetParticleSystem(StatusEffectType type)
    {
        switch (type)
        {
            case StatusEffectType.Burn: return burnParticles;
            case StatusEffectType.Poison: return poisonParticles;
            case StatusEffectType.Freeze: return freezeParticles;
            case StatusEffectType.Paralysis: return paralysisParticles;
            default: return null;
        }
    }
}