/**
 * -------------------------------------------------------------
 * Auteur : Naomie Fazer
 * -------------------------------------------------------------
 */
using UnityEngine;

[System.Serializable]
public class Dialogue
{
    //initalise les lignes de dialogues des PNGs
    public string name;

    [TextArea(3, 10)]
    public string[] sentences;
}
