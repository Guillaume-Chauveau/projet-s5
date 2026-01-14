/**
 * -------------------------------------------------------------
 * Auteur : Antoine Benjamin Pierrot
 * -------------------------------------------------------------
 */

using UnityEngine;
using UnityEngine.SceneManagement;

public class GameMusicManager : MonoBehaviour
{
    private static GameMusicManager instance;
    private AudioSource audioSource;

    // Liste des scènes de jeu où la musique doit jouer
    private string[] gameScenes = { "village", "village1", "village2", "marchant", "level", "Boss1", "Boss2" };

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
        // Vérifie si la scène actuelle est dans la liste des scènes de jeu
        bool shouldPlayMusic = false;
        foreach (string gameScene in gameScenes)
        {
            if (scene.name == gameScene)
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
                audioSource.volume = 0.4f; // Volume réduit pour ne pas masquer les effets sonores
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
