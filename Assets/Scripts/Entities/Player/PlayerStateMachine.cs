using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerStateMachine : StateMachine
{
    public InputAction moveAction;
    public InputAction sprintAction;

    public PlayerStateMachine(Entity entity) : base(entity)
    {
        currentState = new idleState(this);
        moveAction = InputSystem.actions.FindAction("Move");
        sprintAction = InputSystem.actions.FindAction("Sprint");

    }

    

}