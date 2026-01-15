/**
 * -------------------------------------------------------------
 * Auteur : Christophe Sossou
 * Contributeur : Ethan Guillot
 * -------------------------------------------------------------
 */

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelUpScript : MonoBehaviour
{

    public LevelUpGestionnaireScript UI;

    [Header("UI Elements")]
    public Button weapon1Button;
    public Button weapon2Button;
    public Button validButton;
    
    // Optional: UI to show details of selected weapon
    public Text weapon1name;
    public Text weapon2name;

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
        {
            weapon1Button.GetComponent<Image>().sprite = weapon1Data.icon;
            weapon1name.text = weapon1Data.weaponName;
        }
            
        if(weapon2Data != null && weapon2Button.GetComponent<Image>() != null)
        { 
            weapon2Button.GetComponent<Image>().sprite = weapon2Data.icon;
            weapon2name.text = weapon2Data.weaponName;
        }

    }

    private void SelectWeapon(WeaponDataSO weapon)
    {
        currentSelection = weapon;
        validButton.interactable = true;
        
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
                    ReRoll();
                    UI.UnActivate();
            }
            else
            {
                Debug.LogError("Something went wrong !");
                ReRoll();
                UI.UnActivate();         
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

        Debug.Log(totalWeight);

        float randomValue = Random.Range(0, totalWeight+1);
        float cumulative = 0f;

        foreach (var loot in lootWeapon.poolSpawn)
        {
            cumulative += loot.coef;

            if (randomValue <= cumulative)
            {
                return loot.WeaponSO;
            }
        }

        return lootWeapon.poolSpawn[0].WeaponSO;
    }

}
