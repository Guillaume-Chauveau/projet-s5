/**
 * -------------------------------------------------------------
 * Auteur : Ethan Guillot
 * -------------------------------------------------------------
 */

using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Collections.Generic;
using System.Collections;



public class LevelManager : MonoBehaviour
{
    public float waveDuration = 120;

    public Phase currentState;
    public List<LevelData> datas;
    public int mapWidth = 100;
    public int mapHeight = 100;

    private Player player;

    public static LevelManager Instance;

    public int numPhase = 0;
    public int numBoss = 0;
    public int numShop = 0; 

    public string SceneWin = "WinMenu";
    public string nScene = "level";
    public string LoadingScene = "Chargement";


    void Awake()
    {

        // Empêche les duplicatas au changement de scène

        GameObject balise = GameObject.FindGameObjectWithTag("BaliseLevel");
        GameObject balise2 = GameObject.FindGameObjectWithTag("BaliseShop");
        if (balise == null && balise2 == null)
        {
            Destroy(gameObject);
        }

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        if (Instance == null)
        {
            player = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }    


    public void Start()
    {
        /*
        WavePhase s = new WavePhase(datas[0],this);
        s.waveDuration = waveDuration;
        currentState = s;
        currentState.Enter();
        */
    }

    public void ChangeState(Phase newState)
    {
        if (currentState != null)
            currentState.Exit();

        currentState = newState;

        if (currentState != null)
            currentState.Enter();
    }

    public void Update()
    {
        if (currentState != null)
            currentState.Update();
        else
            Debug.Log("pas de Phase");

        GameObject balise = GameObject.FindGameObjectWithTag("BaliseLevel");
        GameObject balise2 = GameObject.FindGameObjectWithTag("BaliseShop");
        if (balise == null && balise2 == null)
        {
            Destroy(gameObject);
        }
    }

    public void StartWave()
    {
        int i = numPhase;
        if (i >= datas.Count)
        {
            SceneManager.LoadScene(SceneWin);
            return;
        }

        WavePhase wave = new WavePhase(datas[i], this);
        wave.waveDuration = waveDuration;
        ChangeState(wave);
    }


    public void GoTOBossWave()
    {
        numBoss += 1;
        switch (numBoss)
        {
            case 1:
                // Instructions
                BossPhase boss = new BossPhase("Boss1", this);
                ChangeState(boss);
                break;

            case 2:
                // Instructions
                BossPhase boss2 = new BossPhase("Boss2", this);
                ChangeState(boss2);
                break;

            case 3:
                // Instructions
                BossPhase boss3 = new BossPhase("BossFinale", this);
                ChangeState(boss3);
                break;

            default:
                // Instructions si aucune valeur ne correspond
                GoToNextWave();
                break;
        }
    }

    public void GoToNextWave()
    {
        if ((numPhase) % 2 == 0 && numPhase/2 != numBoss){
            GoTOBossWave();
        }
        else
        {
            StartWave();
            numPhase += 1;
        }
        
    }



    public IEnumerator LoadWithLoadingScreen()
    {
        // Chargement de l'écran de chargement
        SceneManager.LoadScene(LoadingScene);

        // Laisse le temps à la scène de chargement de s'afficher
        yield return null;

        // Chargement asynchrone de la scène finale
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(nScene);
        asyncLoad.allowSceneActivation = false;

        // Attente minimale (optionnelle, pour forcer un temps d'écran)
        yield return new WaitForSeconds(2f);

        // Attente de la fin réelle du chargement
        while (asyncLoad.progress < 0.9f)
        {
            yield return null;
        }

        // Activation de la scène finale
        asyncLoad.allowSceneActivation = true;
    }


}