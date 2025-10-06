using UnityEngine;
using UnityEngine.UI;

public class sellButtonItem : MonoBehaviour
{
    public Text itemName;
    public Text itemDescription;
    public Text itemPrice;
    public Image itemSprite;


    public Items item;

    public DialogueManager manag;

    public void BuyItem()
    {
        Inventory inventory = Inventory.instance;


        if (inventory.money >= item.prix)
        {
            inventory.content.Add(item);
            inventory.money -= item.prix ;
            inventory.UpdateTextMoney();
        }
    }
}
