/**
 * -------------------------------------------------------------
 * Auteur : Naomie Fazer
 * -------------------------------------------------------------
 */

using UnityEngine;
using UnityEngine.UI;

public class UseButtonItem : MonoBehaviour
{
    ////definie les variables des boutons des items à utiliser
    public Text itemName;
    public Text itemDescription;
    public Image itemSprite;

    public int indexInventaire;

    public Items item;


    public DialogueManager manag;

    //ouvre l'ui pour permettre le joueur d'utiliser les items
    public void OpenItemDetails(Items it, int index, GameObject itemDPrefab, Transform itemDParent)
    {
        //ouvre les détails
        Inventory inventory = Inventory.instance;
        inventory.CloseStats();
        inventory.OpenInventoryDetails();
        Debug.LogWarning(index);
        //initialize l'ui
        Destroy(itemDParent.GetChild(0).gameObject);
        //crée le bouton 
        GameObject details = Instantiate(itemDPrefab, itemDParent);
        UseButtonItem buttonScript = details.GetComponent<UseButtonItem>();

        //définie les caractéristique de l'item sur le bout
        buttonScript.itemName.text = it.name;
        buttonScript.itemDescription.text = it.description;
        buttonScript.itemSprite.sprite = it.image;

        buttonScript.indexInventaire = index;
        

    }

    public void UseItem()
    {
        
        //recupere l'instance de l'inventaire et l'item à utiliser 
        Inventory inventory = Inventory.instance;
        Items currentItem = inventory.content[indexInventaire];

        Debug.LogWarning(indexInventaire);
        Debug.LogWarning(Player.Instance);
        
        //applique les fonctions de l'item
        Player.Instance.healDammage(currentItem.hpRecovered);
        Player.Instance.dealDammageItem(currentItem.damageMalus);
        Player.Instance.replenishStamina(currentItem.staminaBonus);
        Player.Instance.addDef(currentItem.defBonus);
        Player.Instance.addSpeed(currentItem.speedBonus);
        Player.Instance.addLuck(currentItem.luckBonus);
        Player.Instance.changePoisonReduction(currentItem.poisonNulifie);
        Player.Instance.recupExp(currentItem.expBonus);

        //ferme l'onglet
        inventory.content.Remove(currentItem);
        inventory.CloseInventoryDetails();
        inventory.OpenInventory();


    }
}
