using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public Text nameText;
    public Text dialogueText;

    public GameObject sellButtonPrefab;
    public Transform sellButtonParent;

    public Animator animator;

    private Queue<string> sentences;

    public static DialogueManager instance;

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogWarning("il a plus d'une instance de DialogueManager dans la scène");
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

    public void StartDialogue(Dialogue dialogue, Items[] itemsToSell)
    {
        animator.SetBool("isOpen", true);
        nameText.text = dialogue.name;

        if (itemsToSell != null)
        {
            UpdateItemsToSell(itemsToSell);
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
        dialogueText.text = "";
        foreach(char letter in sentence.ToCharArray())
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(0.05f);
        }
    }

    public void EndDialogue()
    {
        animator.SetBool("isOpen", false);
    }

}
