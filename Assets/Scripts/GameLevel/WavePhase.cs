using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class WavePhase : State
{
    public string nScene = "marchant";

    public float startingTimeWave = 0;
    public float waveDuration = 0;
    private float lastSpawn = 0; 
    private LevelData data;



    public WavePhase(LevelData data){
        this.data = data;
    }

    public override void Enter() { 
        startingTimeWave = Time.time;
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
        if(startingTimeWave + waveDuration < Time.time)
        {
            SceneManager.LoadScene(nScene);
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
