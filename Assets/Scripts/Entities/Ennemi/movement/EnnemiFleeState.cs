using UnityEngine;

public class EnnemiFleeState : EnnemiState
{

    public EnnemiFleeState(Ennemi ennemi) : base(ennemi){}

    public override void Enter()
    {
        Debug.Log("Ennemi entre de l�etat Chase");
        ennemi.agent.SetTarget(ennemi.joueur.transform);
        ennemi.agent.SetDistance(ennemi.porteeFuite);
        ennemi.JouerAnimation("Walk");
    }

    public override void Update()
    {
        if (ennemi.joueur.transform == null) return;

        ennemi.agent.SetDistance(ennemi.porteeFuite);

        float distance = Vector2.Distance(ennemi.transform.position, ennemi.joueur.transform.position);
        ennemi.FlipVersJoueur(false);
        if (distance > ennemi.porteeFuite)
        {
            ennemi.ChangerEtat(new EnnemiChaseState(ennemi));
        }
    }

    public override void Exit()
    {
        Debug.Log("Ennemi sort de l�etat Chase");
        ennemi.agent.ClearTarget();
    }
}