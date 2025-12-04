using UnityEngine;
using UnityEngine.SceneManagement;
public class nextMarchant : MonoBehaviour
{
    public GameObject portal;
    public levelNumber levelNumber;
    
    void OnTriggerEnter2D(Collider2D collision){
        levelNumber.increaseLevelNumber();
        string number = levelNumber.levelCount.ToString();
        string nextScene = "village" + number;
        if(collision.CompareTag("Player")){
            SceneManager.LoadScene(nextScene);
        }
    }
    void Start(){
        portal.SetActive(false);
    }

    public void portalAppear(){
        portal.SetActive(true);
    }
}
