using UnityEngine;
using UnityEngine.SceneManagement;

// Ce script charge le menu principal dès qu'on clique sur l'écran
public class LaunchMenu : MonoBehaviour
{
    // Nom de la scène du menu principal (modifiable depuis l'inspecteur)
    [SerializeField] private string menuSceneName = "MainMenu";

    void Update()
    {
        // Si on clique avec la souris ou appuie sur l'écran tactile
        if (Input.GetMouseButtonDown(0))
        {
            LoadMenu();
        }
    }

    // Charge la scène du menu principal
    private void LoadMenu()
    {
        SceneManager.LoadScene(menuSceneName);
    }
}
