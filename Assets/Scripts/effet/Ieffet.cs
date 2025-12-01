using UnityEngine;

public abstract class Ieffet : MonoBehaviour
{
    [Header("Propriétés")]
    public string nom;
    public float dureeMax = 5f; // durée en secondes
    public float degat = 0f; // dégâts totaux / seconde ou par tick selon l'effet
    public float ralentisementDeplacement = 0f;
    public float ralentisementAttack = 0f;

    [Header("Stacking")]
    public bool stackable = true;
    public int maxStacks = 5;

    // état runtime
    [HideInInspector]
    public int stacks = 1;
    [HideInInspector]
    public float remainingDuration;

    // Appelé lorsque l'effet est initialement appliqué ou empilé
    public virtual void Initialize(int initialStacks = 1)
    {
        stacks = Mathf.Clamp(initialStacks, 1, maxStacks);
        remainingDuration = dureeMax;
    }

    // Appelé chaque frame par le manager avec deltaTime
    // Retourne true si l'effet est terminé et doit être supprimé
    public virtual bool Tick(float deltaTime, GameObject target)
    {
        remainingDuration -= deltaTime;
        return remainingDuration <= 0f;
    }

    // Appelé lorsque l'effet est retiré/expiré
    public virtual void OnEnd(GameObject target)
    {
        // override if needed
    }

    // Appelé lors de l'empilement (un effet existant reçoit un autre du même type)
    public virtual void OnStack(int addedStacks)
    {
        stacks = Mathf.Clamp(stacks + addedStacks, 1, maxStacks);
        // refresh duration on stack
        remainingDuration = dureeMax;
    }
}
