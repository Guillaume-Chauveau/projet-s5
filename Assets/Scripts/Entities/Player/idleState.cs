using UnityEngine;
using UnityEngine.InputSystem;

public class idleState : PlayerState
{
    
    private Vector2 m;
    private Player player;

    public idleState(PlayerStateMachine stateMachine) : base(stateMachine)
    {
        player = (Player)stateMachine.entity;
    }

    public override void Enter() { 
        Debug.Log("Le joueur entre dans l'état Idle.");
        player.animator.Play("Player_idle_down");
    }
   
    public override void Update() { 

        player.stamRegen(5);

        player.rb.linearVelocity = new Vector2(0, 0);
        m = stateMachine.moveAction.ReadValue<Vector2>();
        
        if (m.magnitude != 0)
        {
            stateMachine.ChangeState(new walkState(stateMachine));
        }

        if (stateMachine.sprintAction.IsPressed())
        {
            
            stateMachine.ChangeState(new dashState(stateMachine));
        }
    }

    public override void Exit()
    {
        Debug.Log("Le joueur quitte l'état Idle.");
    }
}
