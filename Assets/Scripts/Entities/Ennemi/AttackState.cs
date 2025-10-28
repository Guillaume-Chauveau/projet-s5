using UnityEngine;

public class AttackState : IState
{
    public void Enter(Ennemi ennemi)
    {
        ennemi.agent.ClearTarget();
        
    }

    public void Update(Ennemi ennemi)
    {
        if (ennemi.joueur == null) return;

        if (Time.time >= ennemi.tempsDerniereAttaque + ennemi.delaiAttaque) { 
            float distance = Vector2.Distance(ennemi.transform.position, ennemi.joueur.position);
            ennemi.FlipVersJoueur();
            if (distance > ennemi.porteeAttaque)
            {
                ennemi.ChangerEtat(new ChaseState());
                return;
            }
            else {
                ennemi.JouerAnimation("Attack");
                ennemi.tempsDerniereAttaque = Time.time;
                Debug.Log("Ennemi attaque le joueur et inflige " + ennemi.degats + " d�g�ts !");
                var player = ennemi.joueur.GetComponent<Player>();
                player.dealDammage(ennemi.degats);

                // Si l'ennemi possède un effet à appliquer au contact, l'appliquer au joueur
                var effectOnHit = ennemi.GetComponent<EffectOnHit>();
                if (effectOnHit != null && effectOnHit.effectPrefab != null)
                {
                    var manager = player.GetComponent<effetManager>();
                    if (manager != null)
                    {
                        manager.AddEffect(effectOnHit.effectPrefab, effectOnHit.stacks);
                    }
                }

            }
        }
    }

    public void Exit(Ennemi ennemi)
    {
        Debug.Log("Ennemi sort de l��tat Attack");
    }
}