using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using System.Collections;


public class Inventory : MonoBehaviour
{
    public int money;
    public Text moneyText;

    public Text hp;
    public Text vitesse;
    public Text stamina;
    public Text defense;
    public Text chance;

    public GameObject inventoryButtonPrefab;
    public Transform inventoryButtonParent;

    public GameObject itemDPrefab;
    public Transform itemDParent;

    public Animator animatorInventory;
    public Animator animatorItemDetails;
    public Animator animatorInventoryButton;
    public Animator animatorStats;

    public Button useItemButton;

    public List<Items> content = new List<Items>();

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

    public void OpenInventory ()
    {
        animatorInventoryButton.SetBool("isHere", false);
        animatorInventory.SetBool("isOpen", true);
        
        UpdateInventory();
        
        Time.timeScale = 0;
        
    }

    public void OpenInventoryDetails()
    {
        animatorItemDetails.SetBool("isOpen", true);
    }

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


    void UpdateInventory ()
    {
        
        for (int i = 0; i < inventoryButtonParent.childCount; i++)
        {
            Destroy(inventoryButtonParent.GetChild(i).gameObject);
        }
        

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
            button.GetComponent<Button>().onClick.AddListener(delegate { buttonScript.OpenItemDetails(buttonScript.item, index, itemDPrefab, itemDParent); });
        }
    }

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

    public void CloseInventoryDetails()
    {
        animatorItemDetails.SetBool("isOpen", false);
    }

    public void CloseInventory ()
    {
        animatorItemDetails.SetBool("isOpen", false);
        animatorInventory.SetBool("isOpen", false);
        animatorStats.SetBool("isOpen", false);
        animatorInventoryButton.SetBool("isHere", true);
        Time.timeScale = 1;
    }

    

   
    public void UpdateMoney(int newMoney)
    {
        money += newMoney;
    }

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


    public void CloseStats()
    {
        animatorStats.SetBool("isOpen", false);
    }

}
