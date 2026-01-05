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

    public GameObject sellButtonPrefab;
    public Transform sellButtonParent;

    public GameObject fuseButtonPrefab;
    public GameObject fuseButtonParent;

    public Animator animatorShop;
    public Animator animatorDialogue;
    public Animator animatorForgue;

    

    private Queue<string> sentences;

    public static DialogueManager instance;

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

    void UpdateItemsToSell(Items[] item)
    {
        for(int i = 0; i<sellButtonParent.childCount; i++)
        {
            Destroy(sellButtonParent.GetChild(i).gameObject);
        }
        for (int i = 0; i<item.Length; i++)
        {
            GameObject button = Instantiate(sellButtonPrefab, sellButtonParent);
            sellButtonItem buttonScript = button.GetComponent<sellButtonItem>();
            buttonScript.itemName.text = item[i].name;
            buttonScript.itemDescription.text = item[i].description;
            buttonScript.itemSprite.sprite = item[i].image;
            buttonScript.itemPrice.text = item[i].prix.ToString();

            buttonScript.item = item[i];

            button.GetComponent<Button>().onClick.AddListener(delegate { buttonScript.BuyItem(); });
        }
    }

    void UpdateWeaponToFuse(Items[] item)
    {
        // a finir 
    }

    public void StartDialogue(Dialogue dialogue, Items[] itemsToSell, Items[] weaponToFuse, bool isAShop, bool isABS)
    {
        if (isAShop){
            animatorShop.SetBool("isOpen", true);
            nameShop.text = dialogue.name; 
            UpdateItemsToSell(itemsToSell);
        }
        else if (isABS){
            animatorForgue.SetBool("isOpen", true);
            UpdateWeaponToFuse(weaponToFuse);
        }
        else {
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
        animatorShop.SetBool("isOpen", false);
        animatorDialogue.SetBool("isOpen", false);
    }

}
