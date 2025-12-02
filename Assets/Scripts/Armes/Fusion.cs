using UnityEngine;

public class Fusion : MonoBehaviour
{
    // Liste des recettes assignables dans l'inspecteur
    public FusionData[] fusionRecipes;
    // Si true, les GameObjects des armes sources seront détruits après fusion réussie
    public bool consumeSources = true;

    void Start()
    {

    }

    // DoFusion crée une nouvelle GameObject/Weapon en combinant weaponA et weaponB.
    // Retourne le Weapon résultant (ou null si échec).
    public Weapon DoFusion(Weapon weaponA, Weapon weaponB)
    {
        if (weaponA == null || weaponB == null)
        {
            Debug.LogWarning("DoFusion: une des armes est nulle");
            return null;
        }

        // 1) Essayer de trouver une recette FusionData correspondant aux armes sources
        FusionData recipe = FindRecipeFor(weaponA, weaponB);
        if (recipe != null)
        {
            GameObject go = new GameObject("FusedWeapon_" + recipe.nomArme);
            Weapon fused = go.AddComponent<Weapon>();
            fused.ApplyFusionData(recipe);

            // Détruire les sources si demandé (sécurité : ne pas détruire le fused)
            if (consumeSources)
            {
                TryDestroySource(weaponA, fused);
                TryDestroySource(weaponB, fused);
            }

            return fused;
        }

        // 2) Si pas de recette, fallback vers la fusion heuristique
        int fusedDamage = weaponA.damage + weaponB.damage;
        float fusedCooldown = (weaponA.cooldown + weaponB.cooldown) / 2f;
        float fusedRange = Mathf.Max(weaponA.range, weaponB.range);

        GameObject go2 = new GameObject("FusedWeapon_");
        Weapon fused2 = go2.AddComponent<Weapon>();
        fused2.SetStats(fusedDamage, fusedCooldown, fusedRange);

        // Essayer d'instancier des modèles si présents dans les ArmeData
        if (weaponA.armeData != null && weaponA.armeData.armeModel != null)
        {
            Instantiate(weaponA.armeData.armeModel, fused2.transform);
        }
        if (weaponB.armeData != null && weaponB.armeData.armeModel != null)
        {
            Instantiate(weaponB.armeData.armeModel, fused2.transform);
        }

        fused2.gameObject.name = "FusedWeapon_" + weaponA.gameObject.name + "_" + weaponB.gameObject.name;

        if (consumeSources)
        {
            TryDestroySource(weaponA, fused2);
            TryDestroySource(weaponB, fused2);
        }

        return fused2;
    }

    private void TryDestroySource(Weapon source, Weapon fused)
    {
        if (source == null) return;
        // sécurité : si la source ou un de ses parents est le fused, ne pas détruire
        if (fused == null) return;
        if (source.gameObject == fused.gameObject) return;
        // Si fused est enfant de source (ou inverse), éviter la destruction
        if (source.transform.IsChildOf(fused.transform)) return;

        // Enfin, détruire le GameObject source
        Destroy(source.gameObject);
    }

    // Cherche une FusionData dans fusionRecipes qui correspond aux armes fournies.
    // Correspondance basée sur les références ArmeData (Arme1/Arme2) dans FusionData.
    private FusionData FindRecipeFor(Weapon a, Weapon b)
    {
        if (fusionRecipes == null) return null;
        foreach (var r in fusionRecipes)
        {
            if (r == null) continue;

            // Si la recette référence des ArmeData et que les deux armes ont un ArmeData assigné
            if (r.Arme1 != null && r.Arme2 != null)
            {
                bool matchAB = (a.armeData == r.Arme1 && b.armeData == r.Arme2);
                bool matchBA = (a.armeData == r.Arme2 && b.armeData == r.Arme1);
                if (matchAB || matchBA) return r;
            }
            else
            {
                // Optionnel: on peut matcher par nom
                if (a.armeData != null && b.armeData != null && !string.IsNullOrEmpty(r.nomArme))
                {
                    // ignore this branch for now
                }
            }
        }
        return null;
    }
}
