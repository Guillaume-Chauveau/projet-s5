using UnityEngine;
using UnityEngine.InputSystem;

public class WavePhase : State
{
    private float lastSpawn = 0; 
    private LevelData data;

    public WavePhase(LevelData data){
        this.data = data;
    }

    public override void Enter() { 
        
    }
   
    public override void Update() { 
        
        if(lastSpawn + data.spawn_rate < Time.time)
        {
            lastSpawn = Time.time;
            foreach (var entry in data.poolSpawn)
            {
                if(Random.value < entry.proba_spawn)
                {
                    Spawn(entry.entity);
                }   
            }
    
        }
    }

    public override void Exit()
    {
        
    }

    void Spawn(GameObject entity)
    {
        GameObject.Instantiate(entity, Vector3.zero, Quaternion.identity);
    }
}
