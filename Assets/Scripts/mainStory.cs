using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class mainStory : MonoBehaviour
{
    public void OnEnable()
    {
        SceneManager.LoadScene("WeaponSelect", LoadSceneMode.Single);
    }
}
