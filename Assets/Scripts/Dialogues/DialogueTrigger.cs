using UnityEngine;
using UnityEngine.UI;

public class DialogueTrigger : MonoBehaviour
{
    public Dialogue dialogue;

    public bool isInRange;

    private Text interactUI;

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
            interactUI.enabled = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isInRange = false;
            interactUI.enabled = false;
        }
    }
 
    void TriggerDialogue()
    {
        DialogueManager.instance.StartDialogue(dialogue, itemsToSell,weaponToFuse, isAShop, isABS);
    }
    
    
}

