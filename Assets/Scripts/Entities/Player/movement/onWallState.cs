/**
 * -------------------------------------------------------------
 * Auteur : Ethan Guillot
 * -------------------------------------------------------------
 */

using UnityEngine;
using UnityEngine.InputSystem;

public class onWallState : PlayerState
{
    private Vector2 m;

    public onWallState(PlayerStateMachine stateMachine, Player player) : base(stateMachine, player){}

    public override void Enter() { 
        //Debug.Log("Le joueur entre dans l'état onWall.");

        player.direction = - player.direction;
        player.lastDash = 0;
    }
   
    public override void Update() { 

        player.rb.linearVelocity = new Vector2(0, 0);;
        m = stateMachine.moveAction.ReadValue<Vector2>();
        
        if (m.magnitude != 0)
        {
            player.direction = m.normalized;
        }

        if (stateMachine.sprintAction.WasPressedThisFrame())
        {
            stateMachine.ChangeState(new dashState(stateMachine,player));
        }
    }

    public override void Exit()
    {
        //Debug.Log("Le joueur quitte l'état onWall.");
    }


}

