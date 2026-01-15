using UnityEngine;
using UnityEngine.AI;
//Guillaume Chauveau
public class effet_paralysi : Ieffet
{
    // Conserve la vitesse originale pour restauration
    public float puissance= 1;
    private float vitesseOriginale = 0f;
    private GameObject targetObject;

    private StatusEffectController statusController;

    private void OnEnable()
	{
		// Cherche le controller sur ce GameObject ou ses enfants (le script est enfant du Player)
		statusController = GetComponentInChildren<StatusEffectController>();
		statusController?.ApplyEffect(StatusEffectType.Paralysis);
	}

	private void OnDisable()
	{
		statusController?.StopEffect(StatusEffectType.Paralysis);
	}

    public override void Initialize(int initialStacks = 1)
    {
        base.Initialize(initialStacks);
        Debug.LogWarning("Effet paralysi initialisé");
        targetObject = gameObject;
        //vérifi si la cible a le tag "Enemy"
        if (targetObject.tag == "Enemy")
        {
            //appel la fonction freeze de l'ennemi
            targetObject.GetComponent<Ennemi>().Freeze(puissance);
        }
        else{
            //vérifi si la cible a le composen "BossController"
            if (targetObject.GetComponent<BossController>())
            {
                //appel la fonction freeze de l'ennemi
                targetObject.GetComponent<BossController>().Freeze(puissance/2);
            }
            // Réinitialiser les cooldowns de toutes les armes attachées au joueur/cible
            var armes = targetObject.GetComponentsInChildren<Weapon>(true);
            foreach (var arme in armes)
            {
                if (arme != null)
                {
                    arme.addCooldown(puissance);
                    Debug.Log($"Reset cooldown for weapon {arme.name} on {targetObject.name}");
                }
            }
        }
    }

    public override bool Tick(float deltaTime, GameObject target)
    {
        // Décrémente la durée
        remainingDuration -= deltaTime;
        return remainingDuration <= 0f;
    }

    public override void OnEnd(GameObject target)
    {
        if (targetObject.tag == "Ennemi")
        {
            return;
        }
        else{
            var armes = targetObject.GetComponentsInChildren<Weapon>(true);
            foreach (var arme in armes)
            {
                if (arme != null)
                {
                    arme.addCooldown(-puissance);
                Debug.Log($"Reset cooldown for weapon {arme.name} on {targetObject.name}");
            }
            }
        }
    }

    public override void OnStack(int addedStacks)
    {
        // Empilement rafraîchit la durée mais ne cumule pas d'effet supplémentaire (immobilisation reste totale)
        base.OnStack(addedStacks);
    }
}
