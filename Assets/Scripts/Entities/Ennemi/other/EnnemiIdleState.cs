using UnityEngine;

public class EnnemiIdleState : EnnemiState
{

    public EnnemiIdleState(Ennemi ennemi) : base(ennemi){}

    public override void Enter()
    {
        ennemi.JouerAnimation("Idle");
    }

    public override void Update()
    {
        if (ennemi.joueur.transform == null) {
            return;
        }

        float distance = Vector2.Distance(ennemi.transform.position, ennemi.joueur.transform.position);

        if (distance <= ennemi.distanceDetection)
        {
            ennemi.ChangerEtat(new EnnemiChaseState(ennemi));
        }
    }


    public override void Exit()
    {
        Debug.Log(" quitte l’Idle");
    }
}