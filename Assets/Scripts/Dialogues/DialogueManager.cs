using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public Text nameShop;
    public Text salemanText;
    

    public Text nameNPC;
    public Text NPCText;

    public Text shopSentence;

    public GameObject sellButtonPrefab;
    public Transform sellButtonParent;

    public GameObject fuseButtonPrefab;
    public GameObject fuseButtonParent;

    public Animator animatorShop;
    public Animator animatorDialogue;
    public Animator animatorForgue;
    public Animator animatorInventoryButton;

    [Header("Audio Settings")]
    public AudioSource shopAudioSource;
    public AudioClip purchaseSound;

    private const int maxNbItems = 5;

    private Queue<string> sentences;

    public bool isShopInitialize;

    public static DialogueManager instance;

    public List<Items> itemsForThisLevel;
    public List<int> nbItermsForThisLevel;

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogWarning("il a plus d'une instance de DialogueManager dans la sc�ne");
            return;
        }
        instance = this;

        sentences = new Queue<string>();
        
    }

    List<Items> initializeItemsToSell(Items[] item)
    {
        List<Items> allItems = new List<Items>();
        for (int i = 0; i < item.Length; i++)
        {
            for (int j = 0; j < item[i].value; j++)
            {
                allItems.Add(item[i]);
            }
        }

        List<Items> alreadyHaveItems = new List<Items>();
        for (int i = 0; i < 4; i++)
        {
            int rand = Random.Range(0, allItems.Count);
            Items currentItem = allItems[rand];
            while (alreadyHaveItems.Contains(currentItem))
            {
                rand = Random.Range(0, allItems.Count);
                currentItem = allItems[rand];

            }
            alreadyHaveItems.Add(currentItem);
            nbItermsForThisLevel.Add(Random.Range(1, maxNbItems));
        }
        itemsForThisLevel = alreadyHaveItems;
        isShopInitialize = true;
        return alreadyHaveItems;
    }

    void UpdateItemsToSell(Items[] item)
    {
        for(int i = 0; i<sellButtonParent.childCount; i++)
        {
            Destroy(sellButtonParent.GetChild(i).gameObject);
        }

        List<Items> items;
        if (isShopInitialize != true)
        {
            items= initializeItemsToSell(item);
        }
        else
        {
            items = itemsForThisLevel;
        }
        
        for (int i = 0; i<4; i++)
        {
            Items currentItem = items[i];


            GameObject button = Instantiate(sellButtonPrefab, sellButtonParent);
            sellButtonItem buttonScript = button.GetComponent<sellButtonItem>();
            buttonScript.itemName.text = currentItem.name;
            buttonScript.itemDescription.text = currentItem.description;
            buttonScript.itemSprite.sprite = currentItem.image;
            buttonScript.itemPrice.text = currentItem.prix.ToString();
            buttonScript.nbItem.text = nbItermsForThisLevel[i].ToString() ;
            buttonScript.indexNbItem = i;
            buttonScript.item = currentItem;
            
            // Configuration de l'audio
            if (shopAudioSource != null && purchaseSound != null)
            {
                buttonScript.audioSource = shopAudioSource;
                buttonScript.purchaseSound = purchaseSound;
            }
            
            button.GetComponent<Button>().onClick.AddListener(delegate { buttonScript.BuyItem(item); });
        }
    }

    public void itemSold(Items[] item)
    {
        shopSentence.text = "Merci pour votre achat";
        UpdateItemsToSell(item);
    }

    public void itemSoldOut()
    {
        shopSentence.text = "Désolé mon stokt est écoulé";
    }

    public void notEnoughMoney()
    {
        shopSentence.text = "Vous n'avez pas assez d'argent désolé";
    }

    void UpdateWeaponToFuse(Items[] item)
    {
        // a finir 
    }

    public void StartDialogue(Dialogue dialogue, Items[] itemsToSell, Items[] weaponToFuse, bool isAShop, bool isABS)
    {
        if (isAShop){
            animatorInventoryButton.SetBool("isHere", false);
            animatorShop.SetBool("isOpen", true);
            nameShop.text = dialogue.name; 
            UpdateItemsToSell(itemsToSell);
        }
        else if (isABS){
            animatorInventoryButton.SetBool("isHere", false);
            animatorForgue.SetBool("isOpen", true);
            UpdateWeaponToFuse(weaponToFuse);
        }
        else {
            animatorInventoryButton.SetBool("isHere", false);
            animatorDialogue.SetBool("isOpen", true);
            nameNPC.text = dialogue.name;
        }

        sentences.Clear();

        foreach (string sentence in dialogue.sentences)
        {
            sentences.Enqueue(sentence);
        }

        DisplayNextSentence();
    }


    public void DisplayNextSentence()
    {
        if (sentences.Count == 0)
        {
            EndDialogue();
            return;
        }

        string sentence = sentences.Dequeue();
        StopAllCoroutines();
        StartCoroutine(TypeSentence(sentence));
    }

    IEnumerator TypeSentence(string sentence)
    {
        NPCText.text = "";
        foreach(char letter in sentence.ToCharArray())
        {
            NPCText.text += letter;
            yield return new WaitForSeconds(0.01f);
        }
    }

    public void EndDialogue()
    {
        animatorInventoryButton.SetBool("isHere", true);
        animatorShop.SetBool("isOpen", false);
        animatorDialogue.SetBool("isOpen", false);
    }

}
