using UnityEngine;
using UnityEngine.UI;

public class sellButtonItem : MonoBehaviour
{
    public Text itemName;
    public Text itemDescription;
    public Text itemPrice;
    public Text nbItem;
    public int indexNbItem;
    public Image itemSprite;


    public Items item;

    public DialogueManager manag;

    public void BuyItem(Items[] items)
    {
        
        Inventory inventory = Inventory.instance;
        DialogueManager shop = DialogueManager.instance;
        Debug.LogWarning(shop.nbItermsForThisLevel[indexNbItem]);
        if (inventory.money >= item.prix)
        {
            if (shop.nbItermsForThisLevel[indexNbItem] <= 0)
            {
                shop.itemSoldOut();
                return;
            }

            inventory.content.Add(item);
            inventory.money -= item.prix ;
            inventory.UpdateTextMoney();
            shop.nbItermsForThisLevel[indexNbItem] -= 1;
            shop.PlayPurchaseSound(); // Jouer le son d'achat
            shop.itemSold(items);
        }
        else { shop.notEnoughMoney(); }
    }
}
