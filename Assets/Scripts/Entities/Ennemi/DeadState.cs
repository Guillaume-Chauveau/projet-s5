using UnityEngine;

public class DeadState : IState
{
    public void Enter(Ennemi ennemi)
    {
        ennemi.JouerAnimation("Dead");
        ennemi.death();
    }

    public void Update(Ennemi ennemi)
    {
        // Rien à faire, l'ennemi est mort
    }

    public void Exit(Ennemi ennemi)
    {
        // drop XP
    }
}