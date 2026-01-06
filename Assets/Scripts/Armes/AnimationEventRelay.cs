using UnityEngine;

// Ce script est placé sur l'objet qui contient l'Animator (la Lance)
public class AnimationEventRelay : MonoBehaviour
{
    // Référence au script MeleeWeapon sur le parent (WeaponPivot)
    private MeleeWeapon meleeWeaponScript;

    void Awake()
    {
        // On récupère le script MeleeWeapon sur un parent (pas forcément le direct)
        meleeWeaponScript = GetComponentInParent<MeleeWeapon>();

        if (meleeWeaponScript == null)
        {
            Debug.LogError("Erreur: Le script MeleeWeapon n'a pas été trouvé dans les parents!");
        }
    }

    public void MakeItVisible()
    {
        // Quand le cooldown de l'arme est termineé il apparaît.
        gameObject.GetComponentInChildren<Renderer>().enabled = true;
    }

    // Fonction appelée par l'Animation Event pour déclencher DoDamage()
    // Le nom de cette fonction sera utilisé dans l'Animation Window.
    public void RelayDoDamage()
    {
        if (meleeWeaponScript != null)
        {
            meleeWeaponScript.DoDamage();
        }

    }

    // Fonction appelée par l'Animation Event pour déclencher EndDamage()
    public void RelayEndDamage()
    {
        if (meleeWeaponScript != null)
        {
            meleeWeaponScript.EndDamage();
        }
        
    }

    public void MakeItInvisible()
    {
        // Quand l'arme a fini d'attaquer, il passe en cooldown est devient invisible.
        gameObject.GetComponentInChildren<Renderer>().enabled = false;
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        meleeWeaponScript.OnTriggerEnter2D(collision);
    }
}

