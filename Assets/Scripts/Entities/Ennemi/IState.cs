using UnityEngine;

public interface IState
{
    void Enter(Ennemi ennemi);
    void Update(Ennemi ennemi);
    void Exit(Ennemi ennemi);
}