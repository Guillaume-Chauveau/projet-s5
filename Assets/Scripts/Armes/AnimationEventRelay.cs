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

    // Fonction appelée par l'Animation Event pour déclencher DoDamage()
    // Le nom de cette fonction sera utilisé dans l'Animation Window.
    public void RelayDoDamage()
    {
        gameObject.GetComponentInChildren<Renderer>().enabled = true;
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
        gameObject.GetComponentInChildren<Renderer>().enabled = false;
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        meleeWeaponScript.OnTriggerEnter2D(collision);
    }
}

