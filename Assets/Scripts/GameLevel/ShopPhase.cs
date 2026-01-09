using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ShopPhase : Phase
{
    public string nScene = "village";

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
        chooseVillage();
        SceneManager.LoadScene(nScene);
    }
    public void chooseVillage(){
        int numShop = manager.numShop;
        if(numShop==1){
            nScene= "village1";
        }
        else{
            int rand = UnityEngine.Random.Range(0,50);
            if(numShop < rand){
                nScene="village1";
            }
            else{
                nScene="village2";
            }
        }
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
