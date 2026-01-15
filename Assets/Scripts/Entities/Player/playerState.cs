/**
 * -------------------------------------------------------------
 * Auteur : Ethan Guillot
 * -------------------------------------------------------------
 */

using UnityEngine;

public abstract class PlayerState : State 
{

    protected PlayerStateMachine stateMachine;
    protected Player player;

    public PlayerState(PlayerStateMachine stateMachine, Player player)
    {
        this.stateMachine = stateMachine;
        this.player = player;
    }
    
}