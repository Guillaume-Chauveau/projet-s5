using UnityEngine;

public class EnnemiDeadState : EnnemiState
{

    public EnnemiDeadState(Ennemi ennemi) : base(ennemi){}

    public override void Enter()
    {
        ennemi.JouerAnimation("Dead");
        ennemi.death();
    }

    public override void Update()
    {
        // Rien � faire, l'ennemi est mort
    }

    public override void Exit()
    {
        // drop XP
    }
}