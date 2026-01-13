using UnityEngine;

public class EnnemiFrozenState : EnnemiState
{
    private float duration;

    public EnnemiFrozenState(Ennemi ennemi, float duration) : base(ennemi)
    {
        this.duration = duration;
    }

    public override void Enter()
    {
        // Stop movement
        if (ennemi.agent != null)
        {
            ennemi.agent.ClearTarget();
        }

        // Play Idle animation (or a specific frozen animation if available, here we use Idle as fallback)
        ennemi.JouerAnimation("Idle");
    }

    public override void Update()
    {
        duration -= Time.deltaTime;

        if (duration <= 0f)
        {
            ennemi.ChangerEtat(new EnnemiIdleState(ennemi));
        }
    }

    public override void Exit()
    {
        // Optional: Logic when unfreezing, if any specific cleanup is needed
    }
}
