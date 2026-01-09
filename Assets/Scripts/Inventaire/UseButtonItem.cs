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
        Debug.LogWarning(it.name);

        Destroy(itemDParent.GetChild(0).gameObject);

        GameObject details = Instantiate(itemDPrefab, itemDParent);
        UseButtonItem buttonScript = details.GetComponent<UseButtonItem>();

        buttonScript.itemName.text = it.name;
        buttonScript.itemDescription.text = it.description;
        buttonScript.itemSprite.sprite = it.image;

        indexInventaire = index;
        

    }

    public void UseItem()
    {
        

        Inventory inventory = Inventory.instance;
        Items currentItem = inventory.content[indexInventaire];

        

        Player.instance.healDammage(currentItem.hpRecovered);
        Player.instance.dealDammageMalus(currentItem.damageMalus);
        Player.instance.replenishStamina(currentItem.staminaBonus);
        Player.instance.addDef(currentItem.defBonus);
        Player.instance.addSpeed(currentItem.speedBonus);
        Player.instance.addLuck(currentItem.luckBonus);

        inventory.content.Remove(currentItem);
        inventory.CloseInventoryDetails();
        inventory.OpenInventory();


    }
}
