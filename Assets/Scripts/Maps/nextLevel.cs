using UnityEngine;
using UnityEngine.SceneManagement;
public class nextScene : MonoBehaviour
{    

    public string scene = "testMap";

    void OnTriggerEnter2D(Collider2D collision){
        if(collision.CompareTag("Player")){
            SceneManager.LoadScene(scene);
        }
    }

}
