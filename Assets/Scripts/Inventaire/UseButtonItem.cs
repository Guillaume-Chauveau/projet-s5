using UnityEngine;
using UnityEngine.UI;

public class UseButtonItem : MonoBehaviour
{
    public Text itemName;
    public Text itemDescription;
    public Image itemSprite;

    public int indexInventaire;

    public Items item;


    public DialogueManager manag;


    public void OpenItemDetails(Items it, int index, GameObject itemDPrefab, Transform itemDParent)
    {
        Inventory inventory = Inventory.instance;
        inventory.CloseStats();
        inventory.OpenInventoryDetails();
        Debug.LogWarning(index);

        Destroy(itemDParent.GetChild(0).gameObject);

        GameObject details = Instantiate(itemDPrefab, itemDParent);
        UseButtonItem buttonScript = details.GetComponent<UseButtonItem>();

        buttonScript.itemName.text = it.name;
        buttonScript.itemDescription.text = it.description;
        buttonScript.itemSprite.sprite = it.image;

        buttonScript.indexInventaire = index;
        

    }

    public void UseItem()
    {
        

        Inventory inventory = Inventory.instance;
        Items currentItem = inventory.content[indexInventaire];

        Debug.LogWarning(indexInventaire);
        Debug.LogWarning(Player.Instance);
        

        Player.Instance.healDammage(currentItem.hpRecovered);
        Player.Instance.dealDammageItem(currentItem.damageMalus);
        Player.Instance.replenishStamina(currentItem.staminaBonus);
        Player.Instance.addDef(currentItem.defBonus);
        Player.Instance.addSpeed(currentItem.speedBonus);
        Player.Instance.addLuck(currentItem.luckBonus);
        Player.Instance.changePoisonReduction(currentItem.poisonNulifie);
        Player.Instance.recupExp(currentItem.expBonus);

        inventory.content.Remove(currentItem);
        inventory.CloseInventoryDetails();
        inventory.OpenInventory();


    }
}
