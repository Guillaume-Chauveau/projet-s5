/**
 * -------------------------------------------------------------
 * Auteur : Antoine Benjamin Pierrot
 * -------------------------------------------------------------
 */

using UnityEngine;
using UnityEngine.SceneManagement;

// Classe MainMenu : gère les interactions du menu principal du jeu
public class MainMenu : MonoBehaviour
{
    // Référence à la fenêtre des paramètres (assignée dans l’inspecteur Unity)
    public GameObject settingsWindowBorder;

    // Méthode appelée lorsqu’on clique sur le bouton "Jouer"
    public void StartGame()
    {
        // Charge la scène principale du jeu nommée "DebugEnvironnement"
        // (la scène doit être ajoutée dans les Build Settings)
        SceneManager.LoadScene("WeaponSelect");
    }
    public void StartGameCinematique()
    {
        //charge la cinematique de début de jeu
        SceneManager.LoadScene("story");
    }
    // Méthode appelée lorsqu’on clique sur le bouton "Paramètres"
    public void SettingsButton()
    {
        // Active la fenêtre des paramètres (rend l’objet visible)
        settingsWindowBorder.SetActive(true);
    }

    // Méthode appelée pour fermer la fenêtre des paramètres
    public void CloseSettingsWindow()
    {
        // Désactive la fenêtre des paramètres (la cache)
        settingsWindowBorder.SetActive(false);
    }

    // Méthode appelée lorsqu’on clique sur le bouton "Crédits"
    public void LoadCreditsScene()
    {
        // Charge la scène des crédits nommée "Credits"
        SceneManager.LoadScene("Credits");
    }

    // Méthode appelée lorsqu’on clique sur le bouton "Quitter"
    public void QuitGame()
    {
        // Ferme complètement l’application
        // (ne fonctionne pas dans l’éditeur Unity, seulement après le build)
        Application.Quit();
    }
}
