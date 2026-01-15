using UnityEngine;

/////////////////////////////////
// Auteur : Simon LESIRE-OGREL //
/////////////////////////////////

// C'est un script "pont" pour contourner une limitation technique d'Unity. 
// Dans Unity, les Animation Events (les petits marqueurs sur la timeline d'animation pour déclencher une attaque) sont "myopes". 
// Ils ne peuvent appeler QUE des fonctions qui se trouvent sur le MÊME GameObject que l'Animator.
// En résumé : Il sert à transférer un ordre venant de l'animation (visuel) vers la logique du jeu (ton script d'arme), quand ils ne sont pas sur le même objet.

// Ce script est placé sur l'objet(l'arme) qui contient un Animator.
public class AnimationEventRelay : MonoBehaviour
{
    private MeleeWeapon meleeWeaponScript; // Référence au script MeleeWeapon sur le parent (WeaponPivot).
    // public Ieffet effectOnHitPrefab;
    // public int effectStacks = 1;

    void Awake() 
    {
        // Recherche automatique du composant :
        // Cherche d'abord sur cet objet même. Si pas trouvé, monte au parent, puis au grand-parent, etc.
        meleeWeaponScript = GetComponentInParent<MeleeWeapon>();

        // On s'assure que la recherche a réussi pour éviter un crash (NullReferenceException) plus tard.
        if (meleeWeaponScript == null)
        {
            Debug.LogError("Erreur: Le script MeleeWeapon n'a pas été trouvé dans les parents!");
        }
    }

    // Quand le "cooldown" de l'arme est termineé il apparaît.
    public void MakeItVisible()
    {
        gameObject.GetComponentInChildren<Renderer>().enabled = true;
    }

    // Fonction appelée par l'Animation Event pour déclencher DoDamage()
    public void RelayDoDamage()
    {
        if (meleeWeaponScript != null)
        {
            meleeWeaponScript.DoDamage();
        }

        // if (meleeWeaponScript != null)
        // {
        //     if (effectOnHitPrefab != null)
        //     {
        //         meleeWeaponScript.effectOnHitPrefab = effectOnHitPrefab;
        //         meleeWeaponScript.effectStacks = effectStacks;
        //     }
            
        // }
        // else
        // {
        //     Debug.LogError("Bullet script not found on bullet prefab!"); // Message d'erreur si le script Bullet n'est pas trouvé
        // }

    }

    // Fonction appelée par l'Animation Event pour déclencher EndDamage()
    public void RelayEndDamage()
    {
        if (meleeWeaponScript != null)
        {
            meleeWeaponScript.EndDamage();
        }
    }

    // Quand l'arme a fini d'attaquer, il passe en "cooldown" et devient invisible.
    public void MakeItInvisible()
    {
        //gameObject.GetComponentInChildren<Renderer>().enabled = false;
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        meleeWeaponScript.OnTriggerEnter2D(collision);
    }

    // public void RelayCooldown()
    // {
    //     meleeWeaponScript.Cooldown();
    // }

    
}