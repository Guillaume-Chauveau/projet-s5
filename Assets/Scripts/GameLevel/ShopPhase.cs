using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ShopPhase : Phase
{
    public string nScene = "marchant";

    private LevelManager manager;

    public ShopPhase(LevelManager manager){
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
    }
   
    public override void Update() { 
   
    }

    public override void Exit()
    {
        
    }

    public void QuitScene()
    {
        
    }
}
