using UnityEngine;
using UnityEngine.SceneManagement;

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

    // Référence au gestionnaire d'effets qui sera ajoutée automatiquement
    public effetManager effetManager;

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

        // S'assurer qu'un effetManager est présent sur cette entité
        effetManager = GetComponent<effetManager>();
        if (effetManager == null)
        {
            effetManager = gameObject.AddComponent<effetManager>();
        }
    }

    public void Update()
    {
        if (stateMachine != null)
            stateMachine.Update();
    }

    public virtual void dealDammage(int dammage)
    {
        // Calculate damage after defense
        int damageTaken = Mathf.Max(0, dammage - def);
        pv -= damageTaken;

        if (pv <= 0)
        {
            death();
        }
    }

    public void death()
    {
        // retire les effet a la mort
        if (effetManager != null)
        {
            effetManager.RemoveAllEffects();
        }

        GameOverManager.instance.OnPlayerDeath();
    }

    public void stamRegen(float quantity)
    {
        stamina = Mathf.Min(stamina + quantity*Time.deltaTime, stamina_max);
    }
}