using UnityEngine;

public class EnnemiAttackState : EnnemiState
{

    public EnnemiAttackState(Ennemi ennemi) : base(ennemi){}

    public override void Enter()
    {
        ennemi.agent.ClearTarget();
        
    }

    public override void Update()
    {
        if (ennemi.joueur == null) return;

        if (Time.time >= ennemi.tempsDerniereAttaque + ennemi.delaiAttaque) { 
            float distance = Vector2.Distance(ennemi.transform.position, ennemi.joueur.position);
            ennemi.FlipVersJoueur();
            if (distance > ennemi.porteeAttaque)
            {
                ennemi.ChangerEtat(new EnnemiChaseState(ennemi));
                return;
            }
            else {
                ennemi.JouerAnimation("Attack");
                ennemi.tempsDerniereAttaque = Time.time;
                Debug.Log("Ennemi attaque le joueur et inflige " + ennemi.degats + " d�g�ts !");
                ennemi.joueur.GetComponent<Player>().dealDammage(ennemi.degats);

            }
        }
    }

    public override void Exit()
    {
        Debug.Log("Ennemi sort de l��tat Attack");
    }
}