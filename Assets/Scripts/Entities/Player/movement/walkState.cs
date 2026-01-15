/**
 * -------------------------------------------------------------
 * Auteur : Ethan Guillot
 * -------------------------------------------------------------
 */

using UnityEngine;
using UnityEngine.InputSystem;

public class walkState : PlayerState
{

    public float walkSpeed = 10;
    private Vector2 m;

    

    public walkState(PlayerStateMachine stateMachine, Player player) : base(stateMachine, player){}

    public override void Enter() { 
        //Debug.Log("Le joueur entre dans l'état walk.");
        //player.animator.Play("Player_walk_right_down");
    }
   
    public override void Update() { 

        player.stamRegen(2.5f);

        m = stateMachine.moveAction.ReadValue<Vector2>();

        if (m.magnitude > 0)
        {

            player.direction = m.normalized;

            animate_dirrection();

            player.rb.linearVelocity = m * player.speed;

            if (stateMachine.sprintAction.IsPressed())
            {
                
                stateMachine.ChangeState(new dashState(stateMachine,player));
            }

        }
        else
        {
            stateMachine.ChangeState(new idleState(stateMachine,player));
        }
    }

    public override void Exit()
    {
        //Debug.Log("Le joueur quitte l'état walk.");
    }

    public void animate_dirrection()
    {

        Vector2 d = player.direction;

        //player.sprite.flipX = (d.x < 0);
        if(Mathf.Abs(d.x) < 0.2)
        {
            if(d.y < 0)
            {
                player.animator.Play("Player_walk_down");
            }
            else{
                player.animator.Play("Player_walk_up");
            }
        }
        else{
            if(d.x > 0){
                if(d.y <= 0)
                {
                    player.animator.Play("Player_walk_right_down");
                }
                else{
                    player.animator.Play("Player_walk_right_up");
                }
            }
            else{
                if(d.y <= 0)
                {
                    player.animator.Play("Player_walk_left_down");
                }
                else{
                    player.animator.Play("Player_walk_left_up");
                }
            }
        }
    }
}

