/**
 * -------------------------------------------------------------
 * Auteur : Antoine Benjamin Pierrot
 * -------------------------------------------------------------
 */

using UnityEngine;
using UnityEngine.UI;

public class GlossaryManager : MonoBehaviour
{
    private GameObject currentPanel;

    public void TogglePanel(GameObject newPanel)
    {
        // 1. Si on clique sur un bouton alors qu'un panneau est déjà ouvert
        if (currentPanel != null)
        {
            // Si le panneau qu'on veut ouvrir est déjà celui qui est affiché
            if (currentPanel == newPanel)
            {
                currentPanel.SetActive(false);
                currentPanel = null;
                return; // On s'arrête là (on a juste fermé le panneau)
            }
            else
            {
                // Sinon, on ferme l'ancien panneau avant d'ouvrir le nouveau
                currentPanel.SetActive(false);
            }
        }

        // 2. Ouvrir le nouveau panneau
        newPanel.SetActive(true);
        currentPanel = newPanel;
    }

public void CloseAllPanels()
{
    if (currentPanel != null)
    {
        currentPanel.SetActive(false);
        currentPanel = null;
    }
}
}

