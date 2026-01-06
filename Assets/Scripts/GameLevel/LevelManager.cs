using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Collections.Generic;


public class LevelManager : MonoBehaviour
{

    public State currentState;
    public List<LevelData> datas;

    private Player player;

    public static LevelManager Instance;

    void Awake()
    {

        // Empêche les duplicatas au changement de scène

        GameObject balise = GameObject.FindGameObjectWithTag("BaliseLevel");
        if (balise == null)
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
            player.resetSave();
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }    


    public void Start()
    {
        if (datas == null || datas.Count == 0)
        {
            Debug.LogWarning("LevelManager: 'datas' est vide ou null — impossible d'initialiser la WavePhase.");
            return;
        }
        currentState = new WavePhase(datas[0]);
    }

    public void ChangeState(State newState)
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
    }

}