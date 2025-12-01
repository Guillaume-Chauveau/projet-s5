using UnityEngine;

public class EnnemiAttackSnip : EnnemiState
{

    public EnnemiAttackSnip(Ennemi ennemi) : base(ennemi) { }

    public override void Enter()
    {
        ennemi.agent.ClearTarget();
    }

    public override void Update()
    {
        if (ennemi.joueur.transform == null) return;

        float distance = Vector2.Distance(ennemi.transform.position, ennemi.joueur.transform.position);
        ennemi.FlipVersJoueur(true);
        if (Time.time >= ennemi.tempsDerniereAttaque + ennemi.delaiAttaque) {
            if (distance > ennemi.porteeAttaque)
            {
                ennemi.ChangerEtat(new EnnemiChaseState(ennemi));
                return;
            }
            else
            {
                ennemi.JouerAnimation("Attack");
                ennemi.tempsDerniereAttaque = Time.time;




            }
        }
        else{

            ennemi.JouerAnimation("Loading");

            if (distance > ennemi.porteeAttaque)
            {
                ennemi.ChangerEtat(new EnnemiChaseState(ennemi));
                return;
            }
        }
    }

    public override void Exit()
    {
        Debug.Log("Ennemi sort de l��tat Attack");
    }
}