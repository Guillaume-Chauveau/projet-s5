using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class InventoryButton : MonoBehaviour
{
    public FusionManager fusionManager;
    public Image weaponImage; // <-- on va l'assigner dans l'inspector

    public void OnClick()
    {
        if (fusionManager != null && weaponImage != null && weaponImage.sprite != null)
        {
            fusionManager.SelectWeapon(weaponImage.sprite);
            Debug.Log($"Clicked {gameObject.name}, sent sprite: {weaponImage.sprite.name}");
        }
        else
        {
            Debug.LogWarning($"No sprite or FusionManager missing on {gameObject.name}");
        }
    }
}
