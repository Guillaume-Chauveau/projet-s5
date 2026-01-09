using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using System.Collections;


public class LevelGeneration : MonoBehaviour
{
    public GameObject[] objects;

    void Start()
    {
        int rand = Random.Range(0, objects.Length);
        Instantiate(objects[rand], transform.position, Quaternion.identity);
    }
}
