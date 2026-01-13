/**
 * -------------------------------------------------------------
 * Auteur : Antoine Benjamin Pierrot
            Bryan Leclerc
 * -------------------------------------------------------------
 */

using UnityEngine;
using UnityEngine.UI;

public class UIButton : MonoBehaviour
{
    private Button button;

    private void Start()
    {
        // Récupère le composant Button
        button = GetComponent<Button>();
        
        if (button == null)
        {
            Debug.LogError("UIButton: Aucun composant Button trouvé sur " + gameObject.name);
            return;
        }
        
        // Ajoute automatiquement le son de clic au bouton
        button.onClick.AddListener(PlayClickSound);
    }

    private void PlayClickSound()
    {
        if (UIAudioManager.Instance != null)
        {
            UIAudioManager.Instance.PlayButtonClick();
        }
        else
        {
            Debug.LogWarning("UIButton: UIAudioManager.Instance est null!");
        }
    }

    private void OnDestroy()
    {
        // Nettoie le listener pour éviter les fuites mémoire
        if (button != null)
        {
            button.onClick.RemoveListener(PlayClickSound);
        }
    }
}
