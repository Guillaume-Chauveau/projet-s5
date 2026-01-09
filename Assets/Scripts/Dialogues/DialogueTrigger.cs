using UnityEngine;
using UnityEngine.UI;

public class DialogueTrigger : MonoBehaviour
{
    public Dialogue dialogue;

    public bool isInRange;


    public Items[] itemsToSell;
    public Items[] weaponToFuse; /*les armes ne sont pas des items, je ne sait pas encore comment elles sont gérer */

    public bool isAShop;
    public bool isABS;

    void Update()
    {
        if (isInRange && Input.GetKeyDown(KeyCode.E))
        {
            TriggerDialogue();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isInRange = false;
            Debug.LogWarning("le nombre d'enfant");
            DialogueManager.instance.EndDialogue();
        }
    }
 
 
    void TriggerDialogue()
    {
        DialogueManager.instance.StartDialogue(dialogue, itemsToSell,weaponToFuse, isAShop, isABS);
    }
    
    
}

