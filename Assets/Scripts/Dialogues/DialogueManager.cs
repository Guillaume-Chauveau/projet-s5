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
    public Transform fuseButtonParent;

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
        for(int i = 0; i<fuseButtonParent.childCount; i++)
        {
            Destroy(fuseButtonParent.GetChild(i).gameObject);
        }
        // Récupère la référence au WeaponFusion
        WeaponFusion weaponFusion = FindObjectOfType<WeaponFusion>();
        if (weaponFusion == null)
        {
            Debug.LogWarning("WeaponFusion non trouvé dans la scène");
            return;
        }

        // Vérifie que fuseButtonParent existe
        if (fuseButtonParent == null)
        {
            Debug.LogError("UpdateWeaponToFuse: fuseButtonParent n'est pas assigné");
            return;
        }

        // Vérifie que le prefab de bouton est assigné
        if (fuseButtonPrefab != null)
        {
            // Tente de charger un prefab depuis Resources (nom probable : "forgeButtonPrefab")
            string[] candidates = new string[] {
                "forgeButtonPrefab",
                "ForgeButtonPrefab",
                "Prefabs/forgeButtonPrefab",
                "Prefabs/ForgeButtonPrefab",
                "UI/forgeButtonPrefab",
                "Buttons/forgeButtonPrefab"
            };
            foreach (var c in candidates)
            {
                GameObject loaded = Resources.Load<GameObject>(c);
                if (loaded != null)
                {
                    fuseButtonPrefab = loaded;
                    Debug.Log("UpdateWeaponToFuse: fuseButtonPrefab chargé depuis Resources/" + c);
                    break;
                }
            }

            // Si toujours null, tenter de trouver un objet existant dans la scène portant ce nom
            if (fuseButtonPrefab == null)
            {
                GameObject sceneObj = GameObject.Find("forgeButtonPrefab") ?? GameObject.Find("ForgeButtonPrefab");
                if (sceneObj != null)
                {
                    fuseButtonPrefab = sceneObj;
                    Debug.Log("UpdateWeaponToFuse: fuseButtonPrefab assigné depuis un objet de scène nommé 'forgeButtonPrefab'.");
                }
            }

            if (fuseButtonPrefab == null)
            {
                Debug.LogError("UpdateWeaponToFuse: fuseButtonPrefab n'est pas assigné et n'a pas été trouvé automatiquement. Placez le prefab dans un dossier Resources ou nommez-le 'forgeButtonPrefab' dans la scène.");
                return;
            }
        }

        // Récupère les armes équipées
        List<GameObject> weapons = weaponFusion.WeaponToFuse();

        // Détruit les boutons précédents
        Transform parent = fuseButtonParent.transform;
        // Crée les boutons pour chaque arme
        for (int i = 0; i < weapons.Count; i++)
        {
            GameObject button = Instantiate(fuseButtonPrefab, parent);
            ForgeButtonPrefab buttonScript = button.GetComponent<ForgeButtonPrefab>();
            if (buttonScript == null)
            {
                buttonScript = button.AddComponent<ForgeButtonPrefab>();
            }

            Text textComponent = button.GetComponentInChildren<Text>();
            if (textComponent != null)
            {
                buttonScript.itemName = textComponent;
                textComponent.text = weapons[i].name;
            }

            buttonScript.SetWeapon(weapons[i]);

            Button btn = button.GetComponent<Button>();
            if (btn != null)
                btn.onClick.AddListener(delegate { buttonScript.FuseWeapon(); });
        }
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
