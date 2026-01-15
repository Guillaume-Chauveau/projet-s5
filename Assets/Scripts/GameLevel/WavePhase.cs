/**
 * -------------------------------------------------------------
 * Auteur : Ethan Guillot
 * -------------------------------------------------------------
 */

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class WavePhase : Phase
{
    public string nScene = "level";

    public float startingTimeWave = 0;
    public float waveDuration = 0;

    public int mapWidth = 100;
    public int mapHeight = 100;

    private float lastSpawn = 0; 
    
    private LevelData data;

    private LevelManager manager;



    public WavePhase(LevelData data, LevelManager manager){
        this.data = data;
        this.manager = manager;
    }

    public override void Enter() { 
        GameObject playerGO = GameObject.FindGameObjectWithTag("Player");
        if (playerGO != null)
        {
            Player joueur = playerGO.GetComponent<Player>();
            joueur.resetPosition();
        }
        SceneManager.LoadScene(nScene);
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
            GoToNextShop();
        }
    }

    public void GoToNextShop()
    {
        manager.numShop += 1;
        ShopPhase nPhase = new ShopPhase(manager);
        manager.ChangeState(nPhase);
        
    }

    public override void Exit()
    {
        
    }

    void Spawn(GameObject entity)
    {
        int maxAttempts = 50;
        float radius = 0.4f; 
        LayerMask blockedLayers = LayerMask.GetMask("Obstacles", "Eau");

        for (int i = 0; i < maxAttempts; i++)
        {
            float x = Random.Range(-mapWidth/2, mapWidth/2);
            float y = Random.Range(-mapHeight/2, mapHeight/2);

            Vector3 position = new Vector3(x, y, 0f);

            Collider2D hit = Physics2D.OverlapCircle(position, radius, blockedLayers);

            if (hit == null)
            {
                GameObject.Instantiate(entity, position, Quaternion.identity);
                return;
            }
        }
    }
}
