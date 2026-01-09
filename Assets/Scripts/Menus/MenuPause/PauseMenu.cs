/**
 * -------------------------------------------------------------
 * Auteur : Antoine Benjamin Pierrot
 * -------------------------------------------------------------
 */

using UnityEngine;
using UnityEngine.SceneManagement;

// Classe PauseMenu : gère le menu de pause du jeu
public class PauseMenu : MonoBehaviour
{
    // Variable statique indiquant si le jeu est actuellement en pause
    public static bool gameIsPaused = false;

    // Référence à l’interface utilisateur du menu de pause (assignée dans l’inspecteur)
    public GameObject pauseMenuUI;

    // Méthode appelée à chaque frame du jeu
    void Update()
    {
        // Vérifie si le joueur appuie sur la touche Échap
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // Si le jeu est déjà en pause → on le relance
            if (gameIsPaused)
            {
                Resume();
            }
            // Sinon → on le met en pause
            else
            {
                Paused();
            }
        }
    }

    // Méthode pour activer la pause du jeu
    void Paused()
    {
        // (optionnel) Désactive le mouvement du joueur — ici en commentaire
        // PlayerMovement.instance.enabled = false;

        // Affiche le menu de pause à l’écran
        pauseMenuUI.SetActive(true);

        // Met le temps du jeu à zéro → tout est gelé (mouvements, physique, etc.)
        Time.timeScale = 0;

        // Indique que le jeu est en pause
        gameIsPaused = true;
    }

    // Méthode pour reprendre la partie
    public void Resume()
    {
        // (optionnel) Réactive le mouvement du joueur — ici en commentaire
        // PlayerMovement.instance.enabled = true;

        // Cache le menu de pause
        pauseMenuUI.SetActive(false);

        // Remet le temps du jeu à la vitesse normale
        Time.timeScale = 1;

        // Indique que le jeu n’est plus en pause
        gameIsPaused = false;
    }
    
    // Méthode pour quitter la partie et retourner au menu principal
    public void LoadMainMenu()
    {
        // (optionnel) Supprimer certains objets persistants entre les scènes — ici en commentaire
        // DontDestroyOnLoadScene.instance.RemoveFromDontDestroyOnLoad();

        // Assure que le jeu reprend son cours normal avant de changer de scène
        Resume();

        // Charge la scène du menu principal
        SceneManager.LoadScene("MainMenu");
    }
}
