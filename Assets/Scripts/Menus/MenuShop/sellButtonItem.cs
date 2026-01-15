/**
 * -------------------------------------------------------------
 * Auteur : Naomie Fazer
 * -------------------------------------------------------------
 */

using UnityEngine;
using UnityEngine.UI;

public class sellButtonItem : MonoBehaviour
{
    //definie les variables des boutons des items à vendre 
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
        //recupere l'instance de l'inventaire et du manager de dialogue
        Inventory inventory = Inventory.instance;
        DialogueManager shop = DialogueManager.instance;
        Debug.LogWarning(shop.nbItermsForThisLevel[indexNbItem]);
        //verifie si le jouer à assez d'agent 
        if (inventory.money >= item.prix)
        {
            //verifie si il reste assez d'item dans le shop 
            if (shop.nbItermsForThisLevel[indexNbItem] <= 0)
            {
                shop.itemSoldOut();
                return;
            }

            //modifie l'ui du shop et ajoute l'item à l'inventaire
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
