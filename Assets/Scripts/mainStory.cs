/**
 * -------------------------------------------------------------
 * Auteur : Naomie Fazer
 * -------------------------------------------------------------
 */

using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class mainStory : MonoBehaviour
{
    //charge la scene de début de jeu une fois la cinématique fini ou si le joueur appuie sur le bouton skip
    public void OnEnable()
    {
        SceneManager.LoadScene("WeaponSelect", LoadSceneMode.Single);
    }
}
