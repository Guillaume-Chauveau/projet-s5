/**
 * -------------------------------------------------------------
 * Auteur : Christophe Sossou
 * Contributeur : Ethan Guillot
 * -------------------------------------------------------------
 */

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelUpGestionnaireScript : MonoBehaviour
{
    public static bool gameIsPaused = false;
    public GameObject UI;
    private void Start()
    {
        UnActivate();
    }

    // Méthode pour activer la pause du jeu
    public void Activate()
    {
        // (optionnel) Désactive le mouvement du joueur — ici en commentaire
        // PlayerMovement.instance.enabled = false;

        // Affiche le menu de pause à l’écran
        UI.SetActive(true);

        // Met le temps du jeu à zéro → tout est gelé (mouvements, physique, etc.)
        Time.timeScale = 0;

        // Indique que le jeu est en pause
        gameIsPaused = true;
    }

    // Méthode pour reprendre la partie
    public void UnActivate()
    {
        // (optionnel) Réactive le mouvement du joueur — ici en commentaire
        // PlayerMovement.instance.enabled = true;

        // Cache le menu de pause
        UI.SetActive(false);

        // Remet le temps du jeu à la vitesse normale
        Time.timeScale = 1;

        // Indique que le jeu n’est plus en pause
        gameIsPaused = false;
    }

    
}
