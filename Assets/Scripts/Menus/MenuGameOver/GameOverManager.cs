/**
 * -------------------------------------------------------------
 * Auteur : Antoine Benjamin Pierrot
 * -------------------------------------------------------------
 */

using UnityEngine;
using UnityEngine.SceneManagement;

// Classe GameOverManager : gère l’écran de fin de partie (Game Over)
public class GameOverManager : MonoBehaviour
{
    public GameObject gameOverUI;
    public static GameOverManager instance;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        //DontDestroyOnLoad(gameObject);
    }

    private void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        /*
        if (scene.name == "MainMenu") 
        {
            gameOverUI = null; 
            return;
        }
        // Réinitialiser avant la recherche
        gameOverUI = null; 

        // Chercher l'objet GameOverUI dans la nouvelle scène, même s'il est inactif.
        // On utilise Resources.FindObjectsOfTypeAll<Transform>() car c'est la méthode la plus fiable
        Transform[] allTransforms = Resources.FindObjectsOfTypeAll<Transform>();
        
        foreach (Transform tr in allTransforms)
        {
            // Vérifier si l'objet appartient à la scène chargée et correspond au nom
            // **LA VÉRIFICATION DU PARENT EST SUPPRIMÉE ICI POUR PLUS DE ROBUSTESSE**
            if (tr.gameObject.scene == scene && (tr.gameObject.name.Contains("GameOver") || tr.gameObject.name.Contains("gameover")))
            {
                // Cet objet est notre UI Game Over
                gameOverUI = tr.gameObject;
                Debug.Log("Found GameOver UI: " + gameOverUI.name);
                
                // S'assurer qu'il est désactivé par défaut
                if (gameOverUI.activeSelf)
                {
                    gameOverUI.SetActive(false);
                }
                break;
            }
        }

        if (gameOverUI == null)
        {
            // Message d'avertissement mis à jour
            Debug.LogWarning("GameOver UI not found in scene " + scene.name + ". Assurez-vous qu'il contient 'GameOver' ou 'gameover' dans son nom.");
        }
        */
    }

    private void OnEnable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    public void OnPlayerDeath()
    {
        if (gameOverUI != null)
        {
            gameOverUI.SetActive(true);
            Debug.LogWarning("OK OK OK.");
        }
        else
        {
            // Ce LogWarning ne devrait plus apparaître si OnSceneLoaded fonctionne
            Debug.LogWarning("GameOverUI is not assigned in GameOverManager. Impossible d'afficher le menu.");
        }

        Time.timeScale = 0f;
    }
    
    // Méthode pour retourner au menu principal
    public void LoadMainMenu()
    {
        Time.timeScale = 1f; // Reset time scale before loading menu
        
        // La réinitialisation est gérée dans OnSceneLoaded, mais on la garde ici pour plus de sécurité
        // gameOverUI = null; 
        
        SceneManager.LoadScene("MainMenu");
    }

    
    
    // Méthode pour quitter complètement le jeu
    public void QuitGame()
    {
        // Ferme l’application (ne fonctionne pas dans l’éditeur Unity)
        Application.Quit();
    }
}