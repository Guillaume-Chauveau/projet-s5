using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
//Guillaume Chauveau
public class effetManager : MonoBehaviour
{
    // Instances d'effets actifs (composants créés à l'exécution)
    private List<Ieffet> activeEffects = new List<Ieffet>();

    [Header("Effets combinés")]
    // Données de combinaisons chargées depuis le JSON
    private EffectCombinationData combinationData;

    void Awake()
    {
        LoadCombinationData();
    }

    // Charge les données de combinaisons depuis le fichier JSON
    private void LoadCombinationData()
    {
        TextAsset jsonFile = Resources.Load<TextAsset>("effect_combinations");
        if (jsonFile == null)
        {
            Debug.LogError("Impossible de charger le fichier effect_combinations.json depuis Resources");
            combinationData = new EffectCombinationData();
            return;
        }

        try
        {
            combinationData = JsonUtility.FromJson<EffectCombinationData>(jsonFile.text);
            Debug.Log($"Données de combinaisons chargées avec succès ({combinationData.combinations.Count} combinaisons)");
        }
        catch (Exception e)
        {
            Debug.LogError("Erreur lors du parsing du JSON: " + e.Message);
            combinationData = new EffectCombinationData();
        }
    }

    // Petit accumulateur pour les ticks par seconde si certains effets sont basés sur le temps
    void Update()
    {
        float dt = Time.deltaTime;
        for (int i = activeEffects.Count - 1; i >= 0; i--)
        {
            var eff = activeEffects[i];
            if (eff == null) continue;

            bool finished = eff.Tick(dt, this.gameObject);
            if (finished)
            {
                eff.OnEnd(this.gameObject);
                activeEffects.RemoveAt(i);
                Destroy(eff);
            }
        }
    }

    // Applique un effet à ce GameObject. Passez un prefab Ieffet (composant) ou le type de composant.
    // Le prefab doit être placé dans Resources ou référencé directement dans l'inspecteur et passé en paramètre.
    public Ieffet AddEffect(Ieffet effectPrefab, int stacks = 1)
    {
        if (effectPrefab == null) return null;

    // Si empilable et qu'un effet du même type existe déjà, on l'empile
        foreach (var e in activeEffects)
        {
            if (e == null) continue;
            if (e.GetType() == effectPrefab.GetType())
            {
                if (e.stackable)
                {
                    int before = e.stacks;
                    e.OnStack(stacks);
                    Debug.Log(this.gameObject.name + " reçoit l'effet '" + e.nom + "' (empilé : " + before + " -> " + e.stacks + ")");
                    return e;
                }
                else
                {
                    // refresh duration
                    e.Initialize(1);
                    Debug.Log(this.gameObject.name + " reçoit l'effet '" + e.nom + "' (rafraîchi)");
                    return e;
                }
            }
        }

    // sinon, instancier une nouvelle instance du composant sur ce GameObject
        var newEff = this.gameObject.AddComponent(effectPrefab.GetType()) as Ieffet;
        if (newEff == null)
        {
            Debug.LogError("Failed to add effect component of type " + effectPrefab.GetType());
            return null;
        }

        // copier les paramètres depuis le prefab (champs)
        CopyEffectFields(effectPrefab, newEff);
        newEff.Initialize(stacks);
        activeEffects.Add(newEff);
        Debug.Log(this.gameObject.name + " reçoit un nouvel effet '" + newEff.nom + "' (stacks: " + newEff.stacks + ")");
        // Après ajout, essayer de combiner des effets (ex: brulure + gel)
        TryCombineEffects();
        return newEff;
    }

    // Vérifie des règles de combinaison d'effets définies dans le JSON et les applique.
    private void TryCombineEffects()
    {
        if (combinationData == null || combinationData.combinations.Count == 0)
            return;

        // Obtenir les types d'effets actifs
        List<string> activeEffectTypeNames = activeEffects
            .Where(e => e != null)
            .Select(e => e.GetType().Name)
            .ToList();

        // Parcourir les combinaisons définies dans le JSON
        foreach (var combination in combinationData.combinations)
        {
            // Vérifier si tous les effets d'entrée sont actifs
            bool allInputsPresent = combination.inputs.All(inputName => 
                activeEffectTypeNames.Contains(inputName));

            if (allInputsPresent)
            {
                // Trouver les instances des effets à combiner
                List<Ieffet> effectsToCombine = activeEffects
                    .Where(e => e != null && combination.inputs.Contains(e.GetType().Name))
                    .ToList();

                if (effectsToCombine.Count == combination.inputs.Count)
                {
                    // Calculer les stacks combinés
                    int combinedStacks = effectsToCombine.Sum(e => e.stacks);

                    // Supprimer les effets de base
                    foreach (var eff in effectsToCombine)
                    {
                        eff.OnEnd(this.gameObject);
                        Destroy(eff);
                        activeEffects.Remove(eff);
                    }

                    Debug.Log(this.gameObject.name + " : combinaison d'effets détectée (" + 
                        string.Join(" + ", combination.inputs) + ") -> application de " + combination.result);

                    // Chercher le type de l'effet combiné
                    var combinedEffectType = Type.GetType(combination.result);
                    if (combinedEffectType != null && typeof(Ieffet).IsAssignableFrom(combinedEffectType))
                    {
                        // Créer une instance temporaire pour obtenir les paramètres par défaut
                        var tempEffect = this.gameObject.AddComponent(combinedEffectType) as Ieffet;
                        if (tempEffect != null)
                        {
                            tempEffect.Initialize(combinedStacks);
                            activeEffects.Add(tempEffect);
                        }
                        else
                        {
                            Debug.LogError("Impossible de créer l'effet combiné de type " + combination.result);
                        }
                    }
                    else
                    {
                        Debug.LogError("Type d'effet non trouvé: " + combination.result);
                    }

                    // Après une combinaison, vérifier s'il y a d'autres combinaisons possibles
                    TryCombineEffects();
                    return;
                }
            }
        }
    }

    // Supprime tous les effets d'un type donné
    public void RemoveEffectsOfType<T>() where T : Ieffet
    {
        for (int i = activeEffects.Count - 1; i >= 0; i--)
        {
            if (activeEffects[i] is T)
            {
                var e = activeEffects[i];
                e.OnEnd(this.gameObject);
                Destroy(e);
                activeEffects.RemoveAt(i);
            }
        }
    }

    // Supprime tous les effets actuellement appliqués
    public void RemoveAllEffects()
    {
        for (int i = activeEffects.Count - 1; i >= 0; i--)
        {
            var e = activeEffects[i];
            if (e == null) continue;
            e.OnEnd(this.gameObject);
            Destroy(e);
            activeEffects.RemoveAt(i);
        }
    }

    // Retourne une copie de la liste d'effets actifs (lecture seule)
    public List<Ieffet> GetActiveEffects()
    {
        return new List<Ieffet>(activeEffects);
    }

    // Utilitaire : copie des champs sérialisés du prefab vers l'instance (copie superficielle)
    private void CopyEffectFields(Ieffet from, Ieffet to)
    {
        to.nom = from.nom;
        to.dureeMax = from.dureeMax;
    }
}
