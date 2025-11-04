using UnityEngine;

public abstract class Entity : MonoBehaviour
{
    public int pv;
    public int pv_max;
    public int pc;
    public int pc_max;
    public float speed;
    public int def;
    public int luck;
    public float stamina;
    public float stamina_max;

    public EntityData data;
    public Vector2 direction;

    protected StateMachine stateMachine;

    public void Start()
    {
        if (data != null)
        {
            pv = data.pv_max;
            pv_max = data.pv_max;
            pc = data.pc_max;
            pc_max = data.pc_max;
            speed = data.speed;
            def = data.def;
            luck = data.luck;
            stamina = data.stamina_max;
            stamina_max = data.stamina_max;
            
        }
    }

    public void Update()
    {
        if (stateMachine != null)
            stateMachine.Update();
    }

    public void dealDammage(int dammage)
    {
        if(dammage >= pv)
        {
            Debug.Log("mort de joueur");
            this.death();
        }
        else
        {
            pv -= (dammage-(Mathf.Min(dammage, pv_max) /100 )* (100-def));
        }
    }

    public void death()
    {
        Debug.Log("death ToDo");
    }

    public void stamRegen(float quantity)
    {
        stamina = Mathf.Min(stamina + quantity*Time.deltaTime, stamina_max);
    }
}