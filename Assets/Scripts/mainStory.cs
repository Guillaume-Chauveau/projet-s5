using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class mainStory : MonoBehaviour
{
    void OnEnable()
    {
        SceneManager.LoadScene("testScene", LoadSceneMode.Single);
    }
}
