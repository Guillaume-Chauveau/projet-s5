using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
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
    public GameObject fusionButtonFinal;
    public Transform fuseButtonParent;

    public Animator animatorShop;
    public Animator animatorDialogue;
    public Animator animatorForgue;
    public Animator animatorInventoryButton;

    [Header("Audio Settings")]
    public AudioSource shopAudioSource;
    public AudioClip purchaseSound;

    public Animator animatorWeapon1;
    public Animator animatorWeapon2;

    public GameObject weapon1DPrefab;
    public Transform weapon1DParent;
    public GameObject weapon2DPrefab;
    public Transform weapon2DParent;

    private int contentCurrentIndex = 0;

    private const int maxNbItems = 5;

    private Queue<string> sentences;

    public bool isShopInitialize;

    public static DialogueManager instance;

    public List<Items> itemsForThisLevel;
    public List<int> nbItermsForThisLevel;


    // pour la fusion
    public List<GameObject> weaponsToFuse = new List<GameObject>();

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogWarning("il a plus d'une instance de DialogueManager dans la sc ne");
            return;
        }
        instance = this;
        sentences = new Queue<string>();

        //weaponsToFuse = WeaponToFuse();

    }

    private void Start()
    {
        GameObject GO = GameObject.FindGameObjectWithTag("OpenInventory");
        if (GO != null)
        {
            animatorInventoryButton = GO.GetComponent<Animator>();
        }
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

//Guillaume Chauveau
    public List<GameObject> WeaponToFuse()
    {
        //on récupère player par son tag
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        // 1. Récupère tous les composants de type 'Weapon' (ou hérités)
        // Le paramètre 'true' est important : il inclut aussi les objets DÉSACTIVÉS (ex: armes dans le dos)
        Weapon[] foundWeapons = player.GetComponentsInChildren<Weapon>(true);

        List<GameObject> weaponGameObjects = new List<GameObject>();

        // 2. Pour chaque script trouvé, on récupère son GameObject
        foreach (Weapon w in foundWeapons)
        {
            weaponGameObjects.Add(w.gameObject);
        }

        return weaponGameObjects;
    }
    /*
    void UpdateWeaponToFuse()
    {
        for (int j = fuseButtonParent.childCount - 1; j >= 0; j--)
            {
                Destroy(fuseButtonParent.GetChild(j).gameObject);
            }
        WeaponFusion fusion = WeaponFusion.instance;

        List<GameObject> childWeapons = fusion.WeaponToFuse();
        Debug.LogWarning($"[DialogueManager] {childWeapons.Count} arme(s) détectée(s).");
        int i=0;
        foreach (GameObject weapon in childWeapons)
        {
            GameObject button = Instantiate(fuseButtonPrefab, fuseButtonParent);
            WeaponFusion buttonScript = button.GetComponent<WeaponFusion>();
            
            buttonScript.weaponName.text = weapon.name;
            /*
            buttonScript.weaponSprite.GameObject = weaponsToFuse[i].modelInstance;
            
            buttonScript.weapon = weapon;
            button.GetComponent<Button>().onClick.AddListener(delegate { buttonScript.OpenWeaponDetails(buttonScript.weapon, i, weapon1DPrefab, weapon1DParent, weapon2DPrefab, weapon2DParent); });
            i++;
            Image buttonImage = button.GetComponentInChildren<Image>();
            SpriteRenderer weaponSprite = weapon.GetComponentInChildren<SpriteRenderer>();
            
            // On vérifie que le bouton a une Image et que l'arme a un SpriteRenderer
            if (buttonImage != null && weaponSprite != null)
            {
                buttonImage.sprite = weaponSprite.sprite;
            }
        }
    }
*/
    public void OpenWeapon1Details()
    {
        animatorWeapon1.SetBool("isOpen", true);
    }

    public void OpenWeapon2Details()
    {
        animatorWeapon2.SetBool("isOpen", true);
    }

//Guillaume Chauveau
    public void UpdateWeaponToFuse()
    {
        
            for (int i = fuseButtonParent.childCount - 1; i >= 0; i--)
            {
                Destroy(fuseButtonParent.GetChild(i).gameObject);
            }
        
        //Trouver le script WeaponFusion
        WeaponFusion weaponFusion = FindObjectOfType<WeaponFusion>();
        if (weaponFusion == null)
        {
            Debug.LogError("Atelier: WeaponFusion introuvable dans la scène !");
            return;
        }

        //Récupérer la liste des armes
        List<GameObject> weapons = weaponFusion.WeaponToFuse();

        if (weapons == null || weapons.Count == 0)
        {
            return;
        }
        //Pour chaque arme, créer un bouton et afficher son nom
        foreach (GameObject weaponObj in weapons)
        {
            // Instancier le prefab (ArmeButtonPrefab assigné dans fuseButtonPrefab)
            GameObject newButton = Instantiate(fuseButtonPrefab, fuseButtonParent);

            // Récupérer le composant Text du bouton (ou de ses enfants)
            Text buttonText = newButton.GetComponentInChildren<Text>();
            GameObject weaponForThisButton = weaponObj;


            newButton.GetComponent<Button>().onClick.AddListener(() => 
            {
                // "this" fait référence au script DialogueManager actuel
                this.SelectWeaponToFuse(weaponForThisButton); 
            });
            if (buttonText != null)
            {
                // Récupérer le nom de l'objet arme
                string weaponName = weaponObj.name;

                // Optionnel : Retirer le "(Clone)" si l'objet a été instancié
                if (weaponName.Contains("(Clone)"))
                {
                    weaponName = weaponName.Replace("(Clone)", "").Trim();
                }

                // Assigner le texte
                buttonText.text = weaponName;
                //buttonText.SetActive(true);
            }
            else
            {
                Debug.LogWarning("Attention : Le prefab 'fuseButtonPrefab' n'a pas de composant Text !");
            }
            //Si tu veux aussi afficher l'image de l'arme
            Image buttonImage = newButton.GetComponentInChildren<Image>();
            SpriteRenderer weaponSprite = weaponObj.GetComponentInChildren<SpriteRenderer>();
            
            // On vérifie que le bouton a une Image et que l'arme a un SpriteRenderer
            if (buttonImage != null && weaponSprite != null)
            {
                buttonImage.sprite = weaponSprite.sprite;
                // S'assurer que le GameObject de l'image est actif
                buttonImage.gameObject.SetActive(true);
                buttonImage.enabled = true;
            }

            // S'assurer que le bouton et ses composants sont actifs
            Button button = newButton.GetComponent<Button>();
            if (button != null)
            {
                button.enabled = true;
                button.interactable = true;
            }
            
            // S'assurer que le GameObject du bouton est bien actif
            newButton.SetActive(true);

        }
        //GameObject button = Instantiate(BoutonFusionFinale, fuseButtonParent);
    }
    //Guillaume Chauveau
    public void fusion()
    {
            // récupération des deux armes sélectionné
            DialogueManager dialogueManager = FindObjectOfType<DialogueManager>();
            if (dialogueManager.weaponsToFuse.Count != 2)
            {
                Debug.LogError("Vous devez sélectionner deux armes avant de fusionner.");
                return;
            }

            // Récupère la référence à WeaponFusion
            WeaponFusion weaponFusion = FindObjectOfType<WeaponFusion>();
            if (weaponFusion == null)
            {
                Debug.LogError("WeaponFusion non trouvé dans la scène");
                return;
            }

            // Récupère les noms des deux armes (normalisés)
            string weaponName1 = NormalizeName(dialogueManager.weaponsToFuse[0].name);
            string weaponName2 = NormalizeName(dialogueManager.weaponsToFuse[1].name);
            Debug.LogWarning($"[ForgeButtonPrefab] Tentative de fusion: {weaponName1} + {weaponName2}");
            

            // Appelle la fonction Merge de WeaponFusion
            bool fusionResult = weaponFusion.Merge(weaponName1, weaponName2);
            if (fusionResult)
            {
                // Détruits les deux armes
                Destroy(dialogueManager.weaponsToFuse[0]);
                Destroy(dialogueManager.weaponsToFuse[1]);
            }
            UpdateWeaponToFuse();
    }
    //Guillaume Chauveau
    private string NormalizeName(string raw)
    {
        // Enlève suffixe (Clone) et espaces superflus (même logique que dans WeaponFusion)
        if (string.IsNullOrEmpty(raw)) return raw;
        string s = raw.Trim();
        int idx = s.IndexOf("(Clone)", System.StringComparison.Ordinal);
        if (idx >= 0) s = s.Substring(0, idx).Trim();
        return s;
    }
    //Guillaume Chauveau
    public void SelectWeaponToFuse(GameObject weapon)
    {
        //Modifier les variables du DialogueManager
        weaponsToFuse.Add(weapon);
        if (weaponsToFuse.Count > 2)
        {
            weaponsToFuse.RemoveAt(0);
        }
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
            UpdateWeaponToFuse();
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
        animatorWeapon1.SetBool("isOpen", false);
        animatorWeapon2.SetBool("isOpen", false);
        animatorForgue.SetBool("isOpen", false);
    }

}
