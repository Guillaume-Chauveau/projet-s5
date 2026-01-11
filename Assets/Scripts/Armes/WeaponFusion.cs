using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


// Utilise la définition `ArmeCombinationData` déjà présente dans le projet

// Structure pour stocker une combinaison d'armes avec ses inputs et son résultat
[System.Serializable]
public class ArmeCombination
{
    public List<string> inputs;
    public string result;
    public GameObject prefab;

    


}

// Gestion simple de la fusion d'armes :
// - Charge les JSON `armeDistance_combinaisons.json` et `armeMelee_combinaisons.json` depuis Resources
// - Sur appui de la touche K, cherche si les deux armes d'une combinaison sont présentes
// - Si oui, détruit ces deux GameObjects et instancie le prefab résultant depuis Assets/Prefabs/Weapon/
public class WeaponFusion : MonoBehaviour
{
    public Text weaponName;
    public GameObject weaponSprite;

    public GameObject weapon;

    // Racine sous laquelle se trouvent les armes du joueur (par défaut l'objet courant)
    public Transform weaponsRoot;

    GameObject weapon1;
    GameObject weapon2;

    public static WeaponFusion instance;

    // Liste des combinaisons chargées depuis les JSON
    public List<ArmeCombination> combinations = new List<ArmeCombination>();

    private void Awake()
    {
        instance = this;
        if (weaponsRoot == null) weaponsRoot = transform;
        LoadCombinationData();
    }

    public void OpenWeaponDetails(GameObject wea, int index, GameObject Weapon1DPrefab, Transform Weapon1DParent, GameObject Weapon2DPrefab, Transform Weapon2DParent)
    {
        DialogueManager manag = DialogueManager.instance;;
        manag.OpenWeapon1Details();

        if (weapon1 != null)
        {
            manag.OpenWeapon1Details();
            Destroy(Weapon1DParent.GetChild(0).gameObject);

            GameObject details = Instantiate(Weapon1DPrefab, Weapon1DParent);
            WeaponFusion buttonScript = details.GetComponent<WeaponFusion>();
            /*
            buttonScript.weaponName.text = wea.name;
            buttonScript.weaponSprite.sprite = wea.image;

            */
            buttonScript.weapon1 = wea;

        }
        else if  (weapon2 != null)
        {
            manag.OpenWeapon2Details();
            Destroy(Weapon2DParent.GetChild(0).gameObject);

            GameObject details = Instantiate(Weapon2DPrefab, Weapon2DParent);
            WeaponFusion buttonScript = details.GetComponent<WeaponFusion>();
            /*
            buttonScript.weaponName.text = wea.name;
            buttonScript.weaponSprite.sprite = wea.image;

            */
            buttonScript.weapon1 = wea;
        }
    }

    private void LoadCombinationData()
    {
        try
        {
            TextAsset dist = Resources.Load<TextAsset>("armeDistance_combinaisons");
            TextAsset mele = Resources.Load<TextAsset>("armeMelee_combinaisons");

            if (dist != null)
            {
                var data = JsonUtility.FromJson<ArmeCombinationData>(dist.text);
                if (data != null && data.combinations != null)
                    RegisterCombinations(data);
            }
            else
            {
                Debug.LogWarning("Resources: 'armeDistance_combinaisons.json' introuvable.");
            }

            if (mele != null)
            {
                var data = JsonUtility.FromJson<ArmeCombinationData>(mele.text);
                if (data != null && data.combinations != null)
                    RegisterCombinations(data);
            }
            else
            {
                Debug.LogWarning("Resources: 'armeMelee_combinaisons.json' introuvable.");
            }
        }
        catch (Exception e)
        {
            Debug.LogError("Erreur lors du chargement des combinaisons: " + e.Message);
        }
    }

    private void RegisterCombinations(ArmeCombinationData data)
    {
        foreach (var c in data.combinations)
        {
            if (c.inputs == null || c.inputs.Count < 2 || string.IsNullOrEmpty(c.result)) continue;
            // Tente de charger le prefab depuis plusieurs emplacements possibles dans Resources
            GameObject prefab = LoadPrefabFromResources(c.result);
            
            var combo = new ArmeCombination
            {
                inputs = new List<string>(c.inputs),
                result = c.result,
                prefab = prefab
            };
            combinations.Add(combo);
            Debug.Log($"[WeaponFusion] Combinaison enregistrée: {c.inputs[0]} + {c.inputs[1]} -> {c.result} (prefab {(prefab!=null?"chargé":"MANQUANT")})");
            if (prefab == null)
            {
                Debug.LogWarning($"[WeaponFusion] Prefab '{c.result}' introuvable dans Resources (vérifiez les chemins attendus). La combinaison est enregistrée mais l'arme ne pourra pas être instanciée tant que le prefab est absent dans un dossier Resources.");
            }
        }
    }


    private GameObject LoadPrefabFromResources(string result)
    {
        string[] candidates = new string[] {
            "Prefabs/Weapon/" + result,
            "Prefabs/Weapon/WeaponFusionne/" + result,
            "Weapon/WeaponFusionne/" + result,
            "Weapon/" + result,
            result
        };
        foreach (var p in candidates)
        {
            if (string.IsNullOrEmpty(p)) continue;
            GameObject pf = Resources.Load<GameObject>(p);
            if (pf != null)
            {
                return pf;
            }
        }
        return null;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            Debug.Log("[WeaponFusion] Touche K appuyée - tentative de fusion d'armes.");
            TryFuse();
        }
    }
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

    public List<GameObject> getListWeapon()
    {
// Récupère toutes les armes enfants actives
        List<GameObject> childWeapons = new List<GameObject>();
        for (int i = 0; i < weaponsRoot.childCount; i++)
        {
            var child = weaponsRoot.GetChild(i).gameObject;
            if (child.activeInHierarchy)
                childWeapons.Add(child);
        }
        for (int i=0; i<childWeapons.Count;i++){
            Debug.Log($"[WeaponFusion] {childWeapons[i].name}.");
        }
        Debug.Log($"[WeaponFusion] {childWeapons.Count} arme(s) équipée(s) détectée(s).");
        Debug.Log($"[WeaponFusion] {combinations.Count} combinaison(s) chargée(s).");
        // Pour chaque paire d'armes équipées, vérifie si une combinaison existe
        return childWeapons;
    }

    private void TryFuse()
    {
        //rajouter cas ou deux armes ne sont pas selectionner 
        GameObject weapon1 = WeaponFusion.weapon1;
        GameObject weapon2 = WeaponFusion.weapon2;
        string nameA = NormalizeName(weapon1.name);
                string nameB = NormalizeName(weapon2.name);
                Debug.Log($"[WeaponFusion] Vérification de la combinaison: {nameA} + {nameB}");
                Merge(nameA, nameB);
                
                // Détruire les deux objets
                GameObject objA = weapon1;
                GameObject objB = weapon2;           
                Debug.Log($"[WeaponFusion] Destruction de '{nameA}' et '{nameB}'...");
                Destroy(objA);
                Destroy(objB);
                Debug.Log($"[WeaponFusion] Armes détruites avec succès.");
            
        
    }

    public void Merge(string nameA, string nameB)
    {
        nameA = NormalizeName(nameA);
        nameB = NormalizeName(nameB);
        Debug.Log($"[WeaponFusion] Vérification de la combinaison: {nameA} + {nameB}");
        
        // Cherche dans les combinaisons si nameA et nameB correspondent aux inputs
        foreach (var combo in combinations)
        {
            if (combo.inputs.Count >= 2 &&
                ((combo.inputs[0] == nameA && combo.inputs[1] == nameB) ||
                    (combo.inputs[0] == nameB && combo.inputs[1] == nameA)))
            {
                // Combinaison trouvée
                Debug.Log($"[WeaponFusion] Combinaison trouvée: {nameA} + {nameB} -> {combo.result}");

                // Mémorise positions/parent si nécessaire
                Vector3 spawnPos = Vector3.zero;
                Transform parent = weaponsRoot;

                // Prépare le prefab à instancier : utilise le prefab préchargé si présent,
                GameObject prefabToUse = combo.prefab;
                if (prefabToUse == null)
                {
                    prefabToUse = LoadPrefabFromResources(combo.result);
                    if (prefabToUse == null)
                    {
                        Debug.LogError($"[WeaponFusion] Impossible d'instancier '{combo.result}': prefab introuvable dans Resources (chemins testés). Abandon de la fusion.");
                        return;
                    }
                }
                Debug.Log($"[WeaponFusion] Instanciation de '{combo.result}' en cours...");
                GameObject newWeapon = Instantiate(prefabToUse, parent);
                newWeapon.transform.localPosition = spawnPos;
                Debug.Log($"[WeaponFusion] ✓ Nouvelle arme '{combo.result}' créée et équipée sous {parent.name}.");
                return;
            }
        }
    }

    private string NormalizeName(string raw)
    {
        // Enlève suffixe (Clone) et espaces superflus
        if (string.IsNullOrEmpty(raw)) return raw;
        string s = raw.Trim();
        int idx = s.IndexOf("(Clone)", StringComparison.Ordinal);
        if (idx >= 0) s = s.Substring(0, idx).Trim();
        return s;
    }
}
