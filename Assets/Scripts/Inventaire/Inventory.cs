/**
 * -------------------------------------------------------------
 * Auteur : Naomie Fazer
 * -------------------------------------------------------------
 */

using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using System.Collections;


public class Inventory : MonoBehaviour
{
    public int money;
    public Text moneyText;

    //definie les zones de textes des variable de stats
    public Text hp;
    public Text vitesse;
    public Text stamina;
    public Text defense;
    public Text chance;

    //definie les zones et le prefab des boutons de l'inventaire
    public GameObject inventoryButtonPrefab;
    public Transform inventoryButtonParent;

    //definie les zones et le prefab du boutons des details des items
    public GameObject itemDPrefab;
    public Transform itemDParent;

    //definie les animation de l'ui
    public Animator animatorInventory;
    public Animator animatorItemDetails;
    public Animator animatorInventoryButton;
    public Animator animatorStats;

    //definie le boutons pour utiliser les objets
    public Button useItemButton;

    //le contenue de l'inventaire
    public List<Items> content = new List<Items>();

    //la page actuel de l'inventaire
    private int contentCurrentIndex = 0;

    public static Inventory instance;

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogWarning("Il y a plus d'une instance de Inventory dans la sc�ne");
            return;
        }

        instance = this;
        UpdateTextMoney();
    }
    //ouvre l'inventaire et met le jeu en pause
    public void OpenInventory ()
    {
        animatorInventoryButton.SetBool("isHere", false);
        animatorInventory.SetBool("isOpen", true);
        
        UpdateInventory();
        
        Time.timeScale = 0;
        
    }
    //ouvre les détail de l'items séléctionner
    public void OpenInventoryDetails()
    {
        animatorItemDetails.SetBool("isOpen", true);
    }
    
    //ouvre et initialise les statistiques du joueur 
    public void OpenStats()
    {
        CloseInventoryDetails();
        animatorStats.SetBool("isOpen", true);
        hp.text = Player.Instance.pv.ToString();
        vitesse.text = Player.Instance.speed.ToString();
        defense.text = Player.Instance.def.ToString();
        chance.text = Player.Instance.luck.ToString();
        stamina.text = Player.Instance.stamina.ToString();
    }

    //recharge l'inventaire
    void UpdateInventory ()
    {
        //nettoie l'ui
        for (int i = 0; i < inventoryButtonParent.childCount; i++)
        {
            Destroy(inventoryButtonParent.GetChild(i).gameObject);
        }
        
        //definie et initialize un bouton pour chaque items de linventaire qui rentrent sur cette page
        for (int i = contentCurrentIndex; i < content.Count && i < contentCurrentIndex + 12; i++)
        {
            GameObject button = Instantiate(inventoryButtonPrefab, inventoryButtonParent);
            UseButtonItem buttonScript = button.GetComponent<UseButtonItem>();
            buttonScript.itemName.text = content[i].name;
            buttonScript.itemSprite.sprite = content[i].image;
            buttonScript.itemDescription.text = content[i].description;

            buttonScript.item = content[i];
            int index = i;
            Debug.LogWarning(i);
            //cree un appel au script useButton quand le bouton est cliqué
            button.GetComponent<Button>().onClick.AddListener(delegate { buttonScript.OpenItemDetails(buttonScript.item, index, itemDPrefab, itemDParent); });
        }
    }
    //passe à la page suivante de l'inventaire
    public void GetNextItem()
    {
        if (content.Count == 0)
        {
            return;
        }
        else if (contentCurrentIndex + 12 <= content.Count)
        {
            contentCurrentIndex += 12;
        }
        else { return; }

        UpdateInventory();
    }
    //passe à la page précèdente de l'inventaire
    public void GetPreviousItem()
    {
        if (content.Count == 0)
        {
            return;
        }

        else if (contentCurrentIndex - 12 >= 0)
        {
            contentCurrentIndex -= 12;
        }
        else { return; }
    
        UpdateInventory();
    }
    //ferme les détails de l'item
    public void CloseInventoryDetails()
    {
        animatorItemDetails.SetBool("isOpen", false);
    }

    //ferme l'inventaire et ses onglets
    public void CloseInventory ()
    {
        animatorItemDetails.SetBool("isOpen", false);
        animatorInventory.SetBool("isOpen", false);
        animatorStats.SetBool("isOpen", false);
        animatorInventoryButton.SetBool("isHere", true);
        Time.timeScale = 1;
    }

    //met à jour l'argent dans l'inventaire   
    public void UpdateMoney(int newMoney)
    {
        money += newMoney;
    }

    //met à jour le texte de l'argent contenue dans l'inventaire
    public void UpdateTextMoney()
    {
        GameObject GO = GameObject.FindGameObjectWithTag("MoneyShop");
        if (GO != null)
        {
            moneyText = GO.GetComponent<Text>();
            if (moneyText == null)
                return;
        }
        moneyText.text = money.ToString();
    }

    //ferme les statistique du joueur 
    public void CloseStats()
    {
        animatorStats.SetBool("isOpen", false);
    }

}
