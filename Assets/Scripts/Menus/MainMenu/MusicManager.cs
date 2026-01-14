/**
 * -------------------------------------------------------------
 * Auteur : Antoine Benjamin Pierrot
 * -------------------------------------------------------------
 */

using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    private static MusicManager instance;
    private AudioSource audioSource;

    // Liste des scènes où la musique doit jouer
    private string[] musicScenes = { "LaunchMenu", "MainMenu", "Credits", "WeaponSelect" };

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        // Récupère l'AudioSource
        audioSource = GetComponent<AudioSource>();
        
        // S'abonne à l'événement de changement de scène
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        // Se désabonne de l'événement pour éviter les fuites mémoire
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Vérifie si la scène actuelle est dans la liste des scènes musicales
        bool shouldPlayMusic = false;
        foreach (string musicScene in musicScenes)
        {
            if (scene.name == musicScene)
            {
                shouldPlayMusic = true;
                break;
            }
        }

        // Joue ou arrête la musique selon la scène
        if (shouldPlayMusic)
        {
            if (audioSource != null && !audioSource.isPlaying)
            {
                audioSource.Play();
            }
        }
        else
        {
            if (audioSource != null && audioSource.isPlaying)
            {
                audioSource.Stop();
            }
        }
    }
}
