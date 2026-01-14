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
    private void Start()
    {
        // S'assurer que le temps est réinitialisé quand on arrive sur cette scène
        Time.timeScale = 1f;
    }

    // Méthode pour retourner au menu principal
    public void LoadMainMenu()
    {
        Debug.Log("LoadMainMenu appelé !");
        Time.timeScale = 1f; // Réinitialise le temps avant de charger le menu
        SceneManager.LoadScene("MainMenu");
        Debug.Log("Chargement de la scène MainMenu...");
    }
    
    // Méthode pour quitter complètement le jeu
    public void QuitGame()
    {
        Debug.Log("QuitGame appelé !");
        Application.Quit();
    }
}
