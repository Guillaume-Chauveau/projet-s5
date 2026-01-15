/**
 * -------------------------------------------------------------
 * Auteur : Ethan Guillot
 * -------------------------------------------------------------
 */

using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerStateMachine : StateMachine
{
    public InputAction moveAction;
    public InputAction sprintAction;

    public PlayerStateMachine(Player player) : base(player)
    {
        currentState = new idleState(this,player);
        moveAction = InputSystem.actions.FindAction("Move");
        sprintAction = InputSystem.actions.FindAction("Sprint");

    }

    

}