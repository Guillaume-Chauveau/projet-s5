using UnityEngine;

public abstract class EnnemiState : State 
{

    public Ennemi ennemi;

    public EnnemiState(Ennemi ennemi)
    {
        this.ennemi = ennemi;
    }
    
}