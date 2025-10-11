using UnityEngine;
using UnityEngine.InputSystem;

public class walkState : PlayerState
{

    public float walkSpeed = 10;
    private Vector2 m;

    

    public walkState(PlayerStateMachine stateMachine, Player player) : base(stateMachine, player){}

    public override void Enter() { 
        Debug.Log("Le joueur entre dans l'état walk.");
        player.animator.Play("Player_walk_R");
    }
   
    public override void Update() { 

        player.stamRegen(2.5f);

        m = stateMachine.moveAction.ReadValue<Vector2>();

        if (m.magnitude > 0)
        {
            animate_dirrection();

            player.direction = m.normalized;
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
        Debug.Log("Le joueur quitte l'état walk.");
    }

    public void animate_dirrection()
    {
        player.sprite.flipX = (m.x < 0);
        if(Mathf.Abs(m.x) < Mathf.Abs(m.y))
        {
            if(m.y < 0)
            {
                player.animator.Play("Player_walk_D");
            }
            else{
                player.animator.Play("Player_walk_U");
            }
        }
    }
}

