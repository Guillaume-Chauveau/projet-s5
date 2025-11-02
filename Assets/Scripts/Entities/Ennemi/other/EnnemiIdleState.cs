using UnityEngine;

public class EnnemiIdleState : EnnemiState
{

    public EnnemiIdleState(Ennemi ennemi) : base(ennemi){}

    public override void Enter()
    {
        Debug.Log("entre en Idle");
        ennemi.JouerAnimation("Idle");
    }

    public override void Update()
    {
        if (ennemi.joueur.transform == null) {
            return;
        }

        float distance = Vector2.Distance(ennemi.transform.position, ennemi.joueur.transform.position);
        Debug.Log("Distance joueur = " + distance);

        if (distance <= ennemi.distanceDetection)
        {
            Debug.Log(" Changement vers Chase");
            ennemi.ChangerEtat(new EnnemiChaseState(ennemi));
        }
    }


    public override void Exit()
    {
        Debug.Log(" quitte l’Idle");
    }
}