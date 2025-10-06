using UnityEngine;

public class IdleState : IState
{
    public void Enter(Ennemi ennemi)
    {
        Debug.Log("entre en Idle");
        ennemi.JouerAnimation("Idle");
    }

    public void Update(Ennemi ennemi)
    {
        if (ennemi.joueur == null) return;

        float distance = Vector2.Distance(ennemi.transform.position, ennemi.joueur.position);
        Debug.Log("Distance joueur = " + distance);

        if (distance <= ennemi.distanceDetection)
        {
            Debug.Log(" Changement vers Chase");
            ennemi.ChangerEtat(new ChaseState());
        }
    }


    public void Exit(Ennemi ennemi)
    {
        Debug.Log(" quitte l’Idle");
    }
}