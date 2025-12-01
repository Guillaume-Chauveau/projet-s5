using UnityEngine;

[CreateAssetMenu(fileName = "levelNumber", menuName = "Scriptable Objects/levelNumber")]
public class levelNumber : ScriptableObject
{
    public int levelCount = 0;

    public void increaseLevelNumber(){
        levelCount++;
    }
}
