using UnityEngine;
using UnityEngine.UI;

public class FusionManager : MonoBehaviour
{
    [Header("Références UI")]
    public Image slotArme1;
    public Image slotArme2;
    public Image slotFusion;

    [Header("Armes du joueur")]
    public GameObject lance;
    public GameObject lanceLongue;

    [Header("Référence au menu de fusion")]
    public GameObject fusionPanel; // <-- Assigne ton panel dans l'Inspector

    private Sprite firstSelected;
    private Sprite secondSelected;

    void Update()
    {
        // Si le joueur appuie sur E, on ferme le menu
        if (fusionPanel != null && fusionPanel.activeSelf && Input.GetKeyDown(KeyCode.E))
        {
            CloseMenu();
        }
    }

    public void CloseMenu()
    {
        if (fusionPanel != null)
        {
            fusionPanel.SetActive(false);
            Debug.Log("Menu de fusion fermé par le joueur (touche E).");
        }
    }

    public void SelectWeapon(Sprite weaponSprite)
    {
        if (firstSelected == null)
        {
            firstSelected = weaponSprite;
            slotArme1.sprite = firstSelected;
        }
        else if (secondSelected == null)
        {
            secondSelected = weaponSprite;
            slotArme2.sprite = secondSelected;

            // Optionnel : on affiche directement l'arme fusionnée
            ShowFusionResult();
        }
        else
        {
            // Si les 2 slots sont déjà remplis, on peut les reset
            ClearSelection();
            firstSelected = weaponSprite;
            slotArme1.sprite = firstSelected;
        }
    }

    void ShowFusionResult()
    {
        // Ici tu pourrais choisir une "arme fusionnée"
        // Pour l'instant, on affiche simplement l'image de la première arme
        slotFusion.sprite = firstSelected;

        SwapWeapons(); // s'occupe du swap des armes équipé et fusionné directement
    }

    public void ClearSelection()
    {
        firstSelected = null;
        secondSelected = null;
        slotArme1.sprite = null;
        slotArme2.sprite = null;
        slotFusion.sprite = null;
    }


    // fonction qui permet de remplacer l'arme du joueur actuellement équipé...
    // ...par l'arme fusionné directement.
    public void SwapWeapons()
{
    if (lance == null || lanceLongue == null)
    {
        Debug.LogWarning("Lance ou LanceLongue non assignées !");
        return;
    }

    // Sauvegarder la position et rotation locales de Lance
    Transform lanceParent = lance.transform.parent;
    Vector3 savedPos = lance.transform.localPosition;
    Quaternion savedRot = lance.transform.localRotation;

    // Activer LanceLongue
    lanceLongue.SetActive(true);

    // Changer son parent pour qu'il soit identique à Lance
    lanceLongue.transform.SetParent(lanceParent, false);

    // Appliquer les mêmes position/rotation locales
    lanceLongue.transform.localPosition = savedPos;
    lanceLongue.transform.localRotation = savedRot;

    // NE PAS toucher au scale → garde celui défini dans l'Inspector
    // lanceLongue.transform.localScale reste inchangé

    // Désactiver Lance
    lance.SetActive(false);

    Debug.Log("Swap effectué : LanceLongue activée et repositionnée correctement.");
}



}
