/**
 * -------------------------------------------------------------
 * Auteur : Clément Gelin
 * -------------------------------------------------------------
 */

using UnityEngine;

public enum StatusEffectType { None, Burn, Poison, Freeze, Paralysis }

public class StatusEffectController : MonoBehaviour
{
    [Header("Liens vers les Particules (Enfants)")]
    public ParticleSystem burnParticles;
    public ParticleSystem poisonParticles;
    public ParticleSystem freezeParticles;
    public ParticleSystem paralysisParticles;

    [Header("UI Reference")]
    public StatusUIManager uiManager;

    void Start()
    {
        int enumLength = System.Enum.GetNames(typeof(StatusEffectType)).Length;
    }

    public void ApplyEffect(StatusEffectType effect)
    {
        if (effect == StatusEffectType.None) return;

        ParticleSystem targetPS = GetParticleSystem(effect);

        if (targetPS != null && !targetPS.isPlaying)
        {
            // Si l'objet du ParticleSystem est désactivé dans la scène, on le réactive avant de jouer
            if (!targetPS.gameObject.activeSelf)
            {
                targetPS.gameObject.SetActive(true);
            }
            targetPS.Play();
            if (uiManager != null) uiManager.ToggleIcon(effect, true);
        }
    }

    public void StopEffect(StatusEffectType effect)
    {
        ParticleSystem targetPS = GetParticleSystem(effect);
        if (targetPS != null)
        {
            // Stoppe et vide les particules en cours pour repartir proprement
            targetPS.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            if (uiManager != null) uiManager.ToggleIcon(effect, false);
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