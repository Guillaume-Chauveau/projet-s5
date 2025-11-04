using UnityEngine;
using UnityEngine.SceneManagement;
public class nextScene : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collision){
        string nextScene = "scene_marchand";
        if(collision.CompareTag("Player")){
            SceneManager.LoadScene(nextScene);
        }
    }
}
