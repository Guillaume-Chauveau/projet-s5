using UnityEngine;
using UnityEngine.SceneManagement;

public class nextPhase : MonoBehaviour
{    

    public WavePhase phase;
    public LevelManager manger;

    public void Start()
    {
        phase = new WavePhase(manger.datas[manger.numPhase-1] ,manger);
        phase.waveDuration = 120;
    }

    void OnTriggerEnter2D(Collider2D collision){
        if(collision.CompareTag("Player")){
            manger.ChangeState(phase);
        }
    }

}
