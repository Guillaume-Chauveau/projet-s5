using UnityEngine;
using UnityEngine.InputSystem;

public class dashState : PlayerState
{

    private Player player;

    public float speedMultiplier = 5;
    public float dashMaxLength = 10;
    private float dashingLength = 0;
    private int staminaCost = 10;
    private Vector2 dashMove;

    public dashState(PlayerStateMachine stateMachine) : base(stateMachine)
    {
        player = (Player)stateMachine.entity;
    }

    public override void Enter() { 
        Debug.Log("Le joueur entre dans l'état dash.");

        if (player.lastDash + 0.5 > Time.time)
        {
            stateMachine.ChangeState(new walkState(stateMachine));
            return;
        }
        if (player.stamina < staminaCost)
        {
            stateMachine.ChangeState(new walkState(stateMachine));
            return;
        }
        
        player.ps.Play();
        player.lastDash = Time.time;
        player.stamina -= staminaCost;

        annim();
        
    }
   
    public override void Update() { 

        player.rb.linearVelocity = new Vector2(0, 0);;
        
        
        if (dashingLength < dashMaxLength)
        {
            dashMove = player.direction;
            if (dashMove.magnitude == 0){dashMove = new Vector2(1,0);}
            player.rb.linearVelocity = dashMove * player.speed * speedMultiplier;
            dashingLength += (dashMove * player.speed * speedMultiplier * Time.deltaTime).magnitude;
        }
        else
        {
            stateMachine.ChangeState(new idleState(stateMachine));
        }

        // Raycast 2D : utilisez la direction de dash (ou transform.right/transform.up selon votre orientation)
        Vector2 dir = dashMove.normalized;
        Vector2 origin = (Vector2)player.tr.position + dir;
        
        float maxDist = 0.2f;

        Debug.DrawLine(origin, origin + dir * maxDist); // visualiser dans la Scene view

        RaycastHit2D hit2D = Physics2D.Raycast(origin, dir, maxDist);
        if (hit2D.collider != null)
        {
            stateMachine.ChangeState(new onWallState(stateMachine));
        }
    }

    public override void Exit()
    {
        Debug.Log("Le joueur quitte l'état dash.");
    }

    public void annim()
    {
        Vector2 d = player.direction;

        if(Mathf.Abs(d.x) < 0.2)
        {
            if(d.y < 0)
            {
                player.animator.Play("Player_dash_down");
            }
            else{
                player.animator.Play("Player_dash_up");
            }
        }
        else{
            if(d.x > 0){
                if(d.y <= 0)
                {
                    player.animator.Play("Player_dash_right_down");
                }
                else{
                    player.animator.Play("Player_dash_right_up");
                }
            }
            else{
                if(d.y <= 0)
                {
                    player.animator.Play("Player_dash_left_down");
                }
                else{
                    player.animator.Play("Player_dash_left_up");
                }
            }
        }
    }

}

