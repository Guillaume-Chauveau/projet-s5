using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
/*
public class WeaponSelectionManager : MonoBehaviour
{
    [Header("Références")]
    public WeaponData[] weapons;            // Liste des ScriptableObjects
    public GameObject buttonPrefab;         // Ton prefab de bouton
    public Transform contentParent;         // ScrollRect/Content
    public string gameSceneName = "GameScene";

    private WeaponData selectedWeapon;

    void Start()
    {
        // Pour chaque WeaponData, créer un bouton
        foreach (WeaponData weapon in weapons)
        {
            GameObject newButton = Instantiate(buttonPrefab, contentParent);
            WeaponButton wb = newButton.GetComponent<WeaponButton>();
            wb.Setup(weapon);

            // Ajouter l’événement OnClick
            wb.GetComponent<UnityEngine.UI.Button>().onClick.AddListener(() =>
            {
                SelectWeapon(weapon);
            });
        }
    }

    public void SelectWeapon(WeaponData weapon)
    {
        selectedWeapon = weapon;
        Debug.Log("Arme choisie : " + weapon.weaponName);

        // Sauvegarde le choix pour la prochaine scène
        WeaponHolder.selectedWeapon = selectedWeapon;

        // Charger la scène de jeu
        SceneManager.LoadScene(gameSceneName);
    }
}

*/