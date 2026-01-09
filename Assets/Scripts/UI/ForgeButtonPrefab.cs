using UnityEngine;
using UnityEngine.UI;

public class ForgeButtonPrefab : MonoBehaviour
{
    public Text itemName;
    private GameObject weaponGameObject;
    
    // Variables statiques pour gérer la sélection de deux armes
    private static ForgeButtonPrefab selectedWeapon = null;
    private Button button;

    private void Start()
    {
        button = GetComponent<Button>();
    }

    public void FuseWeapon()
    {
        // Si c'est la première sélection
        if (selectedWeapon == null)
        {
            selectedWeapon = this;
            // Optionnel: Changer l'apparence du bouton pour indiquer la sélection
            button.image.color = new Color(1f, 1f, 0.5f);
            Debug.Log($"[ForgeButtonPrefab] Première arme sélectionnée: {weaponGameObject.name}");
        }
        // Si c'est la deuxième sélection
        else if (selectedWeapon != this)
        {
            // Récupère la référence à WeaponFusion
            WeaponFusion weaponFusion = FindObjectOfType<WeaponFusion>();
            if (weaponFusion == null)
            {
                Debug.LogError("WeaponFusion non trouvé dans la scène");
                ResetSelection();
                return;
            }

            // Récupère les noms des deux armes (normalisés)
            string weaponName1 = NormalizeName(selectedWeapon.weaponGameObject.name);
            string weaponName2 = NormalizeName(weaponGameObject.name);

            Debug.Log($"[ForgeButtonPrefab] Tentative de fusion: {weaponName1} + {weaponName2}");

            // Appelle la fonction Merge de WeaponFusion
            weaponFusion.Merge(weaponName1, weaponName2);

            // Détruit les deux armes
            Destroy(selectedWeapon.weaponGameObject);
            Destroy(weaponGameObject);

            Debug.Log($"[ForgeButtonPrefab] Fusion effectuée et armes détruites");

            // Réinitialise la sélection
            ResetSelection();
        }
        // Si on clique sur la même arme deux fois, on désélectionne
        else
        {
            ResetSelection();
        }
    }

    public void SetWeapon(GameObject weapon)
    {
        weaponGameObject = weapon;
    }

    private void ResetSelection()
    {
        if (selectedWeapon != null)
        {
            selectedWeapon.button.image.color = Color.white;
        }
        selectedWeapon = null;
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
