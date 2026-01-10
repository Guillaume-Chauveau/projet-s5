/**
 * -------------------------------------------------------------
 * Auteur : Antoine Benjamin Pierrot
 * -------------------------------------------------------------
 */

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class WeaponSelectManager : MonoBehaviour
{
    [Header("UI Elements")]
    public Button weapon1Button;
    public Button weapon2Button;
    public Button playButton;
    
    // Optional: UI to show details of selected weapon
    public Image selectedWeaponIcon;
    public TMPro.TextMeshProUGUI selectedWeaponName;
    public TMPro.TextMeshProUGUI selectedWeaponDescription;

    [Header("Data")]
    public WeaponDataSO weapon1Data;
    public WeaponDataSO weapon2Data;
    public string gameSceneName = "GameScene"; // Replace with your actual game scene name

    private WeaponDataSO currentSelection;

    private void Start()
    {
        // Initialize buttons
        weapon1Button.onClick.AddListener(() => SelectWeapon(weapon1Data));
        weapon2Button.onClick.AddListener(() => SelectWeapon(weapon2Data));
        
        playButton.onClick.AddListener(StartGame);
        playButton.interactable = false; // Disable play until weapon selected

        // Setup button visuals (optional, e.g. set icons on buttons)
        if(weapon1Data != null && weapon1Button.GetComponent<Image>() != null)
             weapon1Button.GetComponent<Image>().sprite = weapon1Data.icon;
             
        if(weapon2Data != null && weapon2Button.GetComponent<Image>() != null)
             weapon2Button.GetComponent<Image>().sprite = weapon2Data.icon;
    }

    private void SelectWeapon(WeaponDataSO weapon)
    {
        currentSelection = weapon;
        playButton.interactable = true;

        // Update UI feedback
        if (selectedWeaponIcon != null) selectedWeaponIcon.sprite = weapon.icon;
        if (selectedWeaponName != null) selectedWeaponName.text = weapon.weaponName;
        if (selectedWeaponDescription != null) selectedWeaponDescription.text = weapon.description;
        
        Debug.Log($"Selected: {weapon.weaponName}");
    }

    private void StartGame()
    {
        if (currentSelection != null)
        {
            // Save selection to GameSession
            if (GameSession.Instance != null)
            {
                GameSession.Instance.SetSelectedWeapon(currentSelection);
                SceneManager.LoadScene(gameSceneName);
            }
            else
            {
                Debug.LogError("GameSession instance not found!");
            }
        }
    }
}
