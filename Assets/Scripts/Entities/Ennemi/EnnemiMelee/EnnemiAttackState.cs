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
        if (ennemi.joueur.transform == null) return;

        float distance = Vector2.Distance(ennemi.transform.position, ennemi.joueur.transform.position);
        ennemi.FlipVersJoueur(true);
        if (Time.time >= ennemi.tempsDerniereAttaque + ennemi.delaiAttaque) {     
            if (distance > ennemi.porteeAttaque)
            {
                ennemi.ChangerEtat(new EnnemiChaseState(ennemi));
                return;
            }
            else if(distance < ennemi.porteeFuite){
                ennemi.ChangerEtat(new EnnemiFleeState(ennemi));
                return;
            }
            else {
                ennemi.JouerAnimation("Attack");
                ennemi.tempsDerniereAttaque = Time.time;
                


                if(ennemi.bulletPrefab != null){

                    Debug.Log("summon");

                    int bulletDefaultAngleAjustment = 0;
                    Vector2 direction = (Vector2)(ennemi.joueur.transform.position - ennemi.transform.position);

                    GameObject bullet = GameObject.Instantiate(ennemi.bulletPrefab, ennemi.transform.position, ennemi.transform.rotation * Quaternion.Euler(0, 0, bulletDefaultAngleAjustment));

                    if (bullet.TryGetComponent<BulletEnnemy>(out BulletEnnemy bulletScript))
                    {
                        bulletScript.damage = ennemi.degats;
                        bulletScript.direction = direction;

                    }
                    if (bullet.TryGetComponent<GuidedBulletEnnemy>(out GuidedBulletEnnemy guidedBulletScript))
                    {
                        guidedBulletScript.target = ennemi.joueur;
                    }

                }
                else{
                    Debug.Log("Ennemi "+ ennemi.nom +" attaque le joueur et inflige " + ennemi.degats + " degats !");
                    
                    // Vérifier que le joueur existe avant d'appliquer les dégâts
                    if (ennemi.joueur != null)
                    {
                        ennemi.joueur.dealDammage(ennemi.degats);

                        // Si l'ennemi possède un effet à appliquer au contact, l'appliquer au joueur
                        var effectOnHit = ennemi.GetComponent<EffectOnHit>();
                        if (effectOnHit != null && effectOnHit.effectPrefab != null)
                        {
                            var manager = ennemi.joueur.GetComponent<effetManager>();
                            if (manager != null)
                            {
                                manager.AddEffect(effectOnHit.effectPrefab, effectOnHit.stacks);
                            }
                        }
                    }
                    else
                    {
                        Debug.LogWarning("Joueur non trouvé pour l'ennemi!");
                    }

                }
            }
        }
        else{
            if (distance > ennemi.porteeAttaque)
            {
                ennemi.ChangerEtat(new EnnemiChaseState(ennemi));
                return;
            }
            else if(distance < ennemi.porteeFuite){
                ennemi.ChangerEtat(new EnnemiFleeState(ennemi));
                return;
            }
        }
    }

    public override void Exit()
    {
        Debug.Log("Ennemi sort de l��tat Attack");
    }
}