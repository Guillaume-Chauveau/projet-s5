using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelUpScript : MonoBehaviour
{
    [Header("UI Elements")]
    public Button weapon1Button;
    public Button weapon2Button;
    public Button validButton;
    
    // Optional: UI to show details of selected weapon
    public Image selectedWeaponIcon;
    public TMPro.TextMeshProUGUI selectedWeaponName;
    public TMPro.TextMeshProUGUI selectedWeaponDescription;

    [Header("Data")]

    public LootWeaponData lootWeapon;

    public WeaponDataSO weapon1Data;
    public WeaponDataSO weapon2Data;
    public string gameSceneName = "GameScene"; // Replace with your actual game scene name

    private WeaponDataSO currentSelection;

    private void Start()
    {
        // Initialize buttons
        weapon1Button.onClick.AddListener(() => SelectWeapon(weapon1Data));
        weapon2Button.onClick.AddListener(() => SelectWeapon(weapon2Data));
        
        validButton.onClick.AddListener(GiveWeapon);
        validButton.interactable = false; // Disable play until weapon selected

        // Setup button visuals (optional, e.g. set icons on buttons)
        ReRoll();
    }

    public void ReRoll()
    {
        weapon1Data = GenerateWeapon();
        weapon2Data = GenerateWeapon();
        if(weapon1Data != null && weapon1Button.GetComponent<Image>() != null)
            weapon1Button.GetComponent<Image>().sprite = weapon1Data.icon;
            
        if(weapon2Data != null && weapon2Button.GetComponent<Image>() != null)
            weapon2Button.GetComponent<Image>().sprite = weapon2Data.icon;
    }

    private void SelectWeapon(WeaponDataSO weapon)
    {
        currentSelection = weapon;
        validButton.interactable = true;

        // Update UI feedback
        if (selectedWeaponIcon != null) selectedWeaponIcon.sprite = weapon.icon;
        if (selectedWeaponName != null) selectedWeaponName.text = weapon.weaponName;
        if (selectedWeaponDescription != null) selectedWeaponDescription.text = weapon.description;
        
        Debug.Log($"Selected: {weapon.weaponName}");
    }

    private void GiveWeapon()
    {
        if (currentSelection != null)
        {
            // Save selection to GameSession
            GameObject playerGO = GameObject.FindGameObjectWithTag("Player");
            if (playerGO != null)
            {
                Player joueur = playerGO.GetComponent<Player>();
                if (joueur == null)
                    Debug.LogError("Le GameObject Player existe mais n'a pas de composant Player !");
                else
                    joueur.GiveLoot(currentSelection.weaponPrefab);
            }
            else
            {
                Debug.LogError("Something went wrong !");
            }
        }
    }

    public WeaponDataSO GenerateWeapon()
    {
        int totalWeight = 0;
        foreach (var loot in lootWeapon.poolSpawn)
        {
            totalWeight += loot.coef;
        }

        float randomValue = Random.Range(0, totalWeight);
        float cumulative = 0f;

        foreach (var loot in lootWeapon.poolSpawn)
        {
            cumulative += loot.coef;

            if (randomValue <= cumulative)
            {
                return loot.WeaponSO;
            }
        }

        return null;
    }

    
}
