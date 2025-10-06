using UnityEngine;

public class ChaseState : IState
{
    public void Enter(Ennemi ennemi)
    {
        Debug.Log("Ennemi entre de l’etat Chase");
        ennemi.agent.SetTarget(ennemi.joueur);
        ennemi.JouerAnimation("Walk");
    }

    public void Update(Ennemi ennemi)
    {
        if (ennemi.joueur == null) return;

        float distance = Vector2.Distance(ennemi.transform.position, ennemi.joueur.position);
        ennemi.FlipVersJoueur();
        if (distance <= ennemi.porteeAttaque)
        {
            ennemi.ChangerEtat(new AttackState());
        }
    }

    public void Exit(Ennemi ennemi)
    {
        Debug.Log("Ennemi sort de l’etat Chase");
        ennemi.agent.ClearTarget();
    }
}