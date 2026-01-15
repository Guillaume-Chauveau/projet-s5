using UnityEngine;
//Guillaume Chauveau
public abstract class Ieffet : MonoBehaviour
{
    [Header("Propriétés")]
    public string nom;
    public float dureeMax = 5f; // durée en secondes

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
        //a override
    }

    // Appelé lors de l'empilement (un effet existant reçoit un autre du même type)
    public virtual void OnStack(int addedStacks)
    {
        stacks = Mathf.Clamp(stacks + addedStacks, 1, maxStacks);
        // refresh duration on stack
        remainingDuration = dureeMax;
    }
}
