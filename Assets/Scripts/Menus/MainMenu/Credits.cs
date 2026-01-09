/**
 * -------------------------------------------------------------
 * Auteur : Antoine Benjamin Pierrot
 * -------------------------------------------------------------
 */

using UnityEngine;
using UnityEngine.SceneManagement;

// Classe Credits : gère le comportement de la scène des crédits
public class Credits : MonoBehaviour
{
    // Méthode publique appelée pour charger la scène du menu principal
    public void LoadMainMenu()
    {
        // Charge la scène nommée "MainMenu"
        SceneManager.LoadScene("MainMenu");
    }

    // Méthode appelée à chaque frame du jeu
    private void Update()
    {
        // Si le joueur appuie sur la touche Échap
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // Retourne automatiquement au menu principal
            LoadMainMenu();
        }
    }
}
