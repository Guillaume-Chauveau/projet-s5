using UnityEngine;

public class EnnemiChaseState : EnnemiState
{

    public EnnemiChaseState(Ennemi ennemi) : base(ennemi){}

    public override void Enter()
    {
        Debug.Log("Ennemi entre de l�etat Chase");
        ennemi.agent.SetTarget(ennemi.joueur);
        ennemi.JouerAnimation("Walk");
    }

    public override void Update()
    {
        if (ennemi.joueur == null) return;

        float distance = Vector2.Distance(ennemi.transform.position, ennemi.joueur.position);
        ennemi.FlipVersJoueur();
        if (distance <= ennemi.porteeAttaque)
        {
            ennemi.ChangerEtat(new EnnemiAttackState(ennemi));
        }
    }

    public override void Exit()
    {
        Debug.Log("Ennemi sort de l�etat Chase");
        ennemi.agent.ClearTarget();
    }
}