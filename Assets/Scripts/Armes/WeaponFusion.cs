using System;
using System.Collections.Generic;
using UnityEngine;

// Utilise la définition `ArmeCombinationData` déjà présente dans le projet

// Gestion simple de la fusion d'armes :
// - Charge les JSON `armeDistance_combinaisons.json` et `armeMelee_combinaisons.json` depuis Resources
// - Sur appui de la touche K, cherche si les deux armes d'une combinaison sont présentes
// - Si oui, détruit ces deux GameObjects et instancie le prefab résultant depuis Assets/Prefabs/Weapon/
public class WeaponFusion : MonoBehaviour
{
    // Racine sous laquelle se trouvent les armes du joueur (par défaut l'objet courant)
    public Transform weaponsRoot;

    // Dictionnaire clé = paire d'armes triées concaténées, valeur = prefab résultant (chargé à l'Awake)
    private Dictionary<string, GameObject> comboMap = new Dictionary<string, GameObject>();
    // Cache les noms des combinaisons pour les logs
    private Dictionary<string, string> comboNames = new Dictionary<string, string>();

    private void Awake()
    {
        if (weaponsRoot == null) weaponsRoot = transform;
        LoadCombinationData();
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
            string key = KeyForPair(c.inputs[0], c.inputs[1]);
            if (!comboMap.ContainsKey(key))
            {
                // Charge le prefab depuis Assets/Prefabs/Weapon/
                string prefabPath = "Prefabs/Weapon/" + c.result;
                GameObject prefab = Resources.Load<GameObject>(prefabPath);
                if (prefab != null)
                {
                    comboMap.Add(key, prefab);
                    comboNames.Add(key, c.result);
                    Debug.Log($"[WeaponFusion] Combinaison chargée: {c.inputs[0]} + {c.inputs[1]} -> {c.result}");
                }
                else
                {
                    Debug.LogWarning($"[WeaponFusion] Prefab '{c.result}' non trouvé dans Resources/Prefabs/Weapon/. Vérifiez que le prefab existe dans Assets/Resources/Prefabs/Weapon/");
                }
            }
        }
    }

    private string KeyForPair(string a, string b)
    {
        // clé indépendante de l'ordre
        if (string.CompareOrdinal(a, b) <= 0) return a + "|" + b;
        return b + "|" + a;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            Debug.Log("[WeaponFusion] Touche K appuyée - tentative de fusion d'armes.");
            TryFuse();
        }
    }

    private void TryFuse()
    {
        // Récupère toutes les armes enfants actives
        List<GameObject> childWeapons = new List<GameObject>();
        for (int i = 0; i < weaponsRoot.childCount; i++)
        {
            var child = weaponsRoot.GetChild(i).gameObject;
            if (child.activeInHierarchy)
                childWeapons.Add(child);
        }

        Debug.Log($"[WeaponFusion] {childWeapons.Count} arme(s) équipée(s) détectée(s).");

        // Pour chaque paire d'armes équipées, vérifie si une combinaison existe
        for (int i = 0; i < childWeapons.Count; i++)
        {
            for (int j = i + 1; j < childWeapons.Count; j++)
            {
                string nameA = NormalizeName(childWeapons[i].name);
                string nameB = NormalizeName(childWeapons[j].name);
                string key = KeyForPair(nameA, nameB);
                if (comboMap.TryGetValue(key, out GameObject resultPrefab))
                {
                    // On a une combinaison trouvée
                    string resultName = comboNames[key];
                    Debug.Log($"[WeaponFusion] Combinaison trouvée: {nameA} + {nameB} -> {resultName}");

                    // Mémorise positions/parent si nécessaire
                    Vector3 spawnPos = Vector3.zero;
                    Transform parent = weaponsRoot;

                    // Détruire les deux objets
                    Debug.Log($"[WeaponFusion] Destruction de '{nameA}' et '{nameB}'...");
                    Destroy(childWeapons[i]);
                    Destroy(childWeapons[j]);
                    Debug.Log($"[WeaponFusion] Armes détruites avec succès.");

                    Debug.Log($"[WeaponFusion] Instanciation de '{resultName}' en cours...");
                    GameObject newWeapon = Instantiate(resultPrefab, parent);
                    newWeapon.transform.localPosition = spawnPos;
                    Debug.Log($"[WeaponFusion] ✓ Nouvelle arme '{resultName}' créée et équipée sous {parent.name}.");
                    return;
                }
            }
        }

        Debug.Log("[WeaponFusion] Aucune combinaison valide trouvée avec les armes équipées.");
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
