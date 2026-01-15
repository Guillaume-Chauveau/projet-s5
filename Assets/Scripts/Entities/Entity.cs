/**
 * -------------------------------------------------------------
 * Auteur : Ethan Guillot
 * -------------------------------------------------------------
 */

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

    public int poisonReduction = 1;

    /*
    [Header("Centralized Stats")]
    [SerializeField]
    private CharacterStats statsDefinition;

    [SerializeField]
    private bool applyStatsOnStart;

    */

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

        /*
        if (applyStatsOnStart && statsDefinition != null)
        {
            ApplyCharacterStats(statsDefinition, true);
        }
        */
        

    }

    public virtual void Update()
    {
        if (stateMachine != null)
            stateMachine.Update();
    }

    public virtual void dealDammage(int dammage)
    {
        // Calculate damage after defense
        int damageTaken = Mathf.Max(1, dammage - def);
        pv -= damageTaken;

        if (pv <= 0)
        {
            death();
        }
    }

    public virtual void changePoisonReduction(int poisonNulifie)
    {
        poisonReduction += poisonNulifie; 
    }

    public virtual void dealPoisonDammage(int dammage)
    {
        int damageTaken = dammage/poisonReduction;
        pv -= damageTaken;

        if (pv <= 0)
        {
            death();
        }
    }

    public virtual void death()
    {
        // retire les effet a la mort
        if (effetManager != null)
        {
            effetManager.RemoveAllEffects();
        }
        Destroy(gameObject);
    }
    
    public virtual void heal(int healAmount)
    {
        pv = Mathf.Min(pv + healAmount, pv_max);
    }

    public virtual void healDammage(int heal)
    {
        if (pv + heal < pv_max)
        {
            pv += heal;
        }
        else
        {
            pv = pv_max;
        }
    }

    public virtual void dealDammageMalus(int damage)
    {
        pv -= damage;

        if (pv <= 0)
        {
            death();
        }
    }

    public virtual void dealDammageItem(int damage)
    {
        pv -= damage;

        if (pv <= 0)
        {
            death();
        }
    }

    public virtual void addDef(int bonusDef)
    {
        def += bonusDef;
    }

    public virtual void addSpeed (float bonusSpeed)
    {
        if (speed + bonusSpeed > 1){
           speed += bonusSpeed; 
        }
        
    }

    public virtual void replenishStamina(float bonusStamina)
    {
        if (stamina + bonusStamina < stamina_max)
        {
            stamina += bonusStamina;
        }
        else
        {
            stamina = stamina_max;
        }
    }

    public virtual void addLuck(int bonusLuck)
    {
        luck += bonusLuck;
    }
    public void stamRegen(float quantity)
    {
        stamina = Mathf.Min(stamina + quantity*Time.deltaTime, stamina_max);
    }


    /*
    public void ApplyCharacterStats(CharacterStats stats, bool overwriteExisting = true)
    {
        if (stats == null)
        {
            return;
        }

        statsDefinition = stats;

        if (stats.LegacyEntityData != null)
        {
            data = stats.LegacyEntityData;
        }

        if (overwriteExisting || pv_max == 0)
        {
            pv_max = stats.MaxHealth;
        }

        if (overwriteExisting || pv == 0)
        {
            pv = pv_max;
        }
        else
        {
            pv = Mathf.Min(pv, pv_max);
        }

        if (overwriteExisting || pc_max == 0)
        {
            pc_max = stats.MaxMana;
        }

        if (overwriteExisting || pc == 0)
        {
            pc = pc_max;
        }
        else
        {
            pc = Mathf.Min(pc, pc_max);
        }

        if (overwriteExisting || speed == 0f)
        {
            speed = stats.MoveSpeed;
        }

        if (overwriteExisting || def == 0)
        {
            def = stats.Defense;
        }

        if (overwriteExisting || luck == 0)
        {
            luck = stats.Luck;
        }

        if (overwriteExisting || stamina_max == 0f)
        {
            stamina_max = stats.MaxStamina;
        }

        if (overwriteExisting || stamina == 0f)
        {
            stamina = stamina_max;
        }
        else
        {
            stamina = Mathf.Min(stamina, stamina_max);
        }

        ApplyExtendedCharacterStats(stats, overwriteExisting);
    }

    protected virtual void ApplyExtendedCharacterStats(CharacterStats stats, bool overwriteExisting)
    {
    }

#if UNITY_EDITOR
    [ContextMenu("Apply Centralized Character Stats (Editor)")]
    private void ApplyStatsFromContext()
    {
        if (statsDefinition != null)
        {
            ApplyCharacterStats(statsDefinition, true);
        }
    }
#endif

*/


}