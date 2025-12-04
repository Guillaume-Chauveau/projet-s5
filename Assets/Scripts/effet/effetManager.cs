using System.Collections.Generic;
using UnityEngine;

public class effetManager : MonoBehaviour
{
    // Instances d'effets actifs (composants créés à l'exécution)
    private List<Ieffet> activeEffects = new List<Ieffet>();

    [Header("Effets combinés")]
    // Prefab pour la combinaison Brulure + Gel -> effet combiné
    public Ieffet prefabBrulureGel;
    public Ieffet prefabBrulurePara;
    public Ieffet prefabParaGel;

    // Petit accumulateur pour les ticks par seconde si certains effets sont basés sur le temps
    void Update()
    {
        float dt = Time.deltaTime;
        // We iterate a copy because effects may remove themselves
        for (int i = activeEffects.Count - 1; i >= 0; i--)
        {
            var eff = activeEffects[i];
            if (eff == null) continue;

            bool finished = eff.Tick(dt, this.gameObject);
            if (finished)
            {
                eff.OnEnd(this.gameObject);
                // remove and destroy component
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

    // Vérifie des règles simples de combinaison d'effets et les applique.
    // Actuellement : Brulure + Gel -> prefabBrulureGel (si renseigné)
    private void TryCombineEffects()
    {
        if (prefabBrulureGel == null) return;

        Ieffet burn = null;
        Ieffet gel = null;
        Ieffet para = null;

        // repérer les instances présentes
        foreach (var e in activeEffects)
        {
            if (e == null) continue;
            if (e is effet_Brulure) burn = e;
            if (e is effet_Gel) gel = e;
            if (e is effet_paralysi) para = e;
        }

        if (burn != null && gel != null)
        {
            // calcul simple des stacks pour l'effet combiné : somme des stacks des deux effets
            int combinedStacks = burn.stacks + gel.stacks;

            // retirer les effets de base
            burn.OnEnd(this.gameObject);
            Destroy(burn);
            activeEffects.Remove(burn);

            gel.OnEnd(this.gameObject);
            Destroy(gel);
            activeEffects.Remove(gel);

            Debug.Log(this.gameObject.name + " : combinaison d'effets détectée (Brulure + Gel) -> application de l'effet combiné");

            // appliquer l'effet combiné
            AddEffect(prefabBrulureGel, combinedStacks);
        }
        else if (burn != null && para != null){
            int combinedStacks = para.stacks + burn.stacks;
            burn.OnEnd(this.gameObject);
            Destroy(burn);
            activeEffects.Remove(burn);

            para.OnEnd(this.gameObject);
            Destroy(para);
            activeEffects.Remove(para);

            AddEffect(prefabBrulurePara, combinedStacks);
        }
        else if(gel != null && para != null){
            int combinedStacks = para.stacks + gel.stacks;
            gel.OnEnd(this.gameObject);
            Destroy(gel);
            activeEffects.Remove(gel);

            para.OnEnd(this.gameObject);
            Destroy(para);
            activeEffects.Remove(para);

            AddEffect(prefabParaGel, combinedStacks);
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
