/**
 * -------------------------------------------------------------
 * Auteur : Naomie Fazer
 * -------------------------------------------------------------
 */

using UnityEngine;
using UnityEngine.UI;

public class DialogueTrigger : MonoBehaviour
{
    public Dialogue dialogue;

    public bool isInRange;

    //recupere les items sucebtible d'apparaitre dans le shop
    public Items[] itemsToSell;

    //definie si le png est un marchand ou un forgeron
    public bool isAShop;
    public bool isABS;

    void Update()
    {
        //lance un dialogue si le joueur est à proximité d'un png et si il appuie sur la touche E
        if (isInRange && Input.GetKeyDown(KeyCode.E))
        {
            TriggerDialogue();
        }
    }

    //verifie que l'interaction est avec le joueur 
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isInRange = true;
        }
    }

    //quitte le dialogue si le joueur quitte la zone de collision
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isInRange = false;
            DialogueManager.instance.EndDialogue();
        }
    }
 
 
    //appele l'instance de dialogue
    void TriggerDialogue()
    {
        DialogueManager.instance.StartDialogue(dialogue, itemsToSell,weaponToFuse, isAShop, isABS);
    }
    
    
}

