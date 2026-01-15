/**
 * -------------------------------------------------------------
 * Auteur : Ethan Guillot
 * -------------------------------------------------------------
 */

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class BossPhase : Phase
{
    

    private LevelManager manager;

    public string sceneName;

    public BossPhase(string sceneName, LevelManager manager){
        this.sceneName = sceneName;
        this.manager = manager;
    }

    public override void Enter() { 
        GameObject playerGO = GameObject.FindGameObjectWithTag("Player");
        if (playerGO != null)
        {
            Player joueur = playerGO.GetComponent<Player>();
            joueur.resetPosition();
        }
        SceneManager.LoadScene(sceneName);
    }
   
    public override void Update() 
    {     
        
    }

    public override void Exit()
    {
        
    }
}
