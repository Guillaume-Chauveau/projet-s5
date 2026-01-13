using UnityEngine;

public class Fusion : MonoBehaviour
{
    [Header("Effets combinés")]
    // Données de combinaisons chargées depuis le JSON
    private ArmeCombinationData combinationDataDistance;
    private ArmeCombinationData combinationDataMelee;

    // Charge les données de combinaisons depuis le fichier JSON
    private void LoadCombinationData()
    {
        TextAsset armeDistance = Resources.Load<TextAsset>("armeDistance_combinaison");
        TextAsset armeMelee = Resources.Load<TextAsset>("armeMelee_combinaison");
        if (armeDistance == null)
        {
            Debug.LogError("Impossible de charger le fichier armeDistance_combinations.json depuis Resources");
            combinationDataMelee = new ArmeCombinationData();
            return;
        }
        if (armeMelee == null)
        {
            Debug.LogError("Impossible de charger le fichier armeMelee_combinaison.json depuis Resources");
            combinationDataMelee = new ArmeCombinationData();
            return;
        }

        combinationDataDistance = JsonUtility.FromJson<ArmeCombinationData>(armeDistance.text);
        combinationDataMelee =JsonUtility.FromJson<ArmeCombinationData>(armeMelee.text);
        Debug.Log($"Données de combinaisons chargées avec succès ({combinationDataDistance.combinations.Count} combinaisons)");
    }

}
