using UnityEngine;
using UnityEngine.SceneManagement;

// Classe GameOverManager : gère l’écran de fin de partie (Game Over)
public class GameOverManager : MonoBehaviour
{
    // Référence à l’interface utilisateur du Game Over (assignée dans l’inspecteur)
    public GameObject gameOverUI;

    // Instance statique du GameOverManager (pattern Singleton)
    public static GameOverManager instance;

    // Méthode appelée au démarrage de l’objet, avant Start()
    private void Awake()
    {
        // Vérifie s’il existe déjà une instance de GameOverManager
        if (instance == null)
        {
            Debug.LogWarning("Il y a plus d'une instance de GameOverManager dans la scène.");
            return;
        }

        // Définit cette instance comme l’unique instance accessible globalement
        instance = this;
    }

    // Méthode appelée lorsqu’un événement de mort du joueur se produit
    public void OnPlayerDeath()
    {
        // Active l’interface "Game Over"
        gameOverUI.SetActive(true);

        // Met le temps du jeu à zéro → le jeu est complètement figé
        Time.timeScale = 0f;
    }
    
    // Méthode pour retourner au menu principal
    public void LoadMainMenu()
    {
        // (optionnel) Nettoyer les objets persistants entre les scènes — actuellement désactivé
        // DontDestroyOnLoadScene.instance.RemoveFromDontDestroyOnLoad();

        // Charge la scène du menu principal
        SceneManager.LoadScene("MainMenu");
    }
    
    // Méthode pour quitter complètement le jeu
    public void QuitGame()
    {
        // Ferme l’application (ne fonctionne pas dans l’éditeur Unity)
        Application.Quit();
    }
}
