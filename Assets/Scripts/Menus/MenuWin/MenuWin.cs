/**
 * -------------------------------------------------------------
 * Auteur : Antoine Benjamin Pierrot
 * -------------------------------------------------------------
 */

using UnityEngine;
using UnityEngine.SceneManagement;

// Classe MenuWin : gère l'écran de victoire (Win Screen)
public class MenuWin : MonoBehaviour
{
    public GameObject winUI;
    public static MenuWin instance;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
    }

    // Méthode appelée lorsque le joueur gagne la partie
    public void OnPlayerWin()
    {
        if (winUI != null)
        {
            winUI.SetActive(true);
            Debug.Log("Victoire ! Affichage du menu de victoire.");
        }
        else
        {
            Debug.LogWarning("WinUI is not assigned in MenuWin. Impossible d'afficher le menu de victoire.");
        }

        Time.timeScale = 0f; // Met le jeu en pause
    }
    
    // Méthode pour retourner au menu principal
    public void LoadMainMenu()
    {
        Time.timeScale = 1f; // Réinitialise le temps avant de charger le menu
        SceneManager.LoadScene("MainMenu");
    }
    
    // Méthode pour quitter complètement le jeu
    public void QuitGame()
    {
        Application.Quit();
    }
}
