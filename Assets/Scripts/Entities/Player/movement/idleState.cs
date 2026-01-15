/**
 * -------------------------------------------------------------
 * Auteur : Ethan Guillot
 * -------------------------------------------------------------
 */

using UnityEngine;
using UnityEngine.InputSystem;

public class idleState : PlayerState
{
    
    private Vector2 m;

    public idleState(PlayerStateMachine stateMachine, Player player) : base(stateMachine, player){}

    public override void Enter() { 
        //Debug.Log("Le joueur entre dans l'état Idle.");
        player.animator.Play("Player_idle_down");
    }
   
    public override void Update() { 

        player.stamRegen(5);

        player.rb.linearVelocity = new Vector2(0, 0);
        m = stateMachine.moveAction.ReadValue<Vector2>();
        
        if (m.magnitude != 0)
        {
            stateMachine.ChangeState(new walkState(stateMachine,player));
        }

        if (stateMachine.sprintAction.IsPressed())
        {
            
            stateMachine.ChangeState(new dashState(stateMachine,player));
        }
    }

    public override void Exit()
    {
        //Debug.Log("Le joueur quitte l'état Idle.");
    }
}
