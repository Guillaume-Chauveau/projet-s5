using UnityEngine;
using UnityEngine.SceneManagement;

public class nextPhase : MonoBehaviour
{    

    public WavePhase phase;
    public LevelManager manger;

    public void Start()
    {
        manger = LevelManager.Instance;
    }

    void OnTriggerEnter2D(Collider2D collision){
        if(collision.CompareTag("Player")){
            manger.GoToNextWave();
            Destroy(gameObject);
        }
    }

}
