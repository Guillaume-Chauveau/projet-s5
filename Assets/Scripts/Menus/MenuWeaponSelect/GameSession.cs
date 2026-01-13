/**
 * -------------------------------------------------------------
 * Auteur : Antoine Benjamin Pierrot
 * -------------------------------------------------------------
 */

using UnityEngine;

public class GameSession : MonoBehaviour
{
    public static GameSession Instance { get; private set; }
    public WeaponDataSO selectedWeapon;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetSelectedWeapon(WeaponDataSO weapon)
    {
        selectedWeapon = weapon;
    }
}
