using UnityEngine;
using UnityEngine.UI;

public class ForgeButton : MonoBehaviour
{
    public Text itemName;
    private GameObject weaponGameObject;

    private void Start()
    {
  
    }
    public void OnClick()
    {
        Debug.LogWarning($"[ForgeButtonPrefab] Tentative de fusion: + ");
        // récupération des deux armes sélectionné
        DialogueManager dialogueManager = FindObjectOfType<DialogueManager>();
        if (dialogueManager.weaponsToFuse.Count != 2)
        {
            Debug.LogError("Vous devez sélectionner deux armes avant de fusionner.");
            return;
        }

        // Récupère la référence à WeaponFusion
        WeaponFusion weaponFusion = FindObjectOfType<WeaponFusion>();
        if (weaponFusion == null)
        {
            Debug.LogError("WeaponFusion non trouvé dans la scène");
            return;
        }

        // Récupère les noms des deux armes (normalisés)
        string weaponName1 = NormalizeName(dialogueManager.weaponsToFuse[0].name);
        string weaponName2 = NormalizeName(dialogueManager.weaponsToFuse[1].name);
        Debug.LogWarning($"[ForgeButtonPrefab] Tentative de fusion: {weaponName1} + {weaponName2}");
        

        // Appelle la fonction Merge de WeaponFusion
        weaponFusion.Merge(weaponName1, weaponName2);

        // Détruits les deux armes
        Destroy(dialogueManager.weaponsToFuse[0]);
        Destroy(dialogueManager.weaponsToFuse[1]);
    }

    private string NormalizeName(string raw)
    {
        // Enlève suffixe (Clone) et espaces superflus (même logique que dans WeaponFusion)
        if (string.IsNullOrEmpty(raw)) return raw;
        string s = raw.Trim();
        int idx = s.IndexOf("(Clone)", System.StringComparison.Ordinal);
        if (idx >= 0) s = s.Substring(0, idx).Trim();
        return s;
    }
}
