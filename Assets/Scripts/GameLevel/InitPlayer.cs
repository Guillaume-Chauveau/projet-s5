/**
 * -------------------------------------------------------------
 * Auteur : Ethan Guillot
 * -------------------------------------------------------------
 */

using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Collections.Generic;


public class InitPlayer : MonoBehaviour
{
    void Awake()
    {
        Player player = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
        player.resetSave();
    }    

}