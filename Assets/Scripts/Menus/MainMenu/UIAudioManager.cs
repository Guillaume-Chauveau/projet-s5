/**
 * -------------------------------------------------------------
 * Auteur : Antoine Benjamin Pierrot
            Bryan Leclerc
 * -------------------------------------------------------------
 */

using UnityEngine;

public class UIAudioManager : MonoBehaviour
{
    public static UIAudioManager Instance; // singleton pour accès facile
    public AudioClip buttonClick;          // assigne ton son de clic
    private AudioSource audioSource;

    private void Awake()
    {
        // Singleton avec gestion améliorée
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject); // reste entre les scènes

        // Récupère ou crée l'AudioSource
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            Debug.LogWarning("UIAudioManager: AudioSource manquant, création automatique.");
        }

        // Configure l'AudioSource pour les effets sonores UI
        audioSource.playOnAwake = false;
        audioSource.loop = false;
    }

    public void PlayButtonClick()
    {
        // Vérifications de sécurité
        if (audioSource == null)
        {
            Debug.LogError("UIAudioManager: AudioSource est null!");
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }

        if (buttonClick == null)
        {
            Debug.LogWarning("UIAudioManager: buttonClick AudioClip n'est pas assigné!");
            return;
        }

        audioSource.PlayOneShot(buttonClick);
    }

    // Méthode alternative pour jouer n'importe quel clip
    public void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}
