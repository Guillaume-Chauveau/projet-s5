using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class PlayerExperience : MonoBehaviour
{
    public int level = 1;
    public Slider ExpSlider;
    public int currentExp;
    public int expToLevel = 20;
    public float expGrowthMultiplier = 1.5f;
    public TMP_Text currentLevelTxt;


    private void Start()
    {
        UpdateUI();
    }
    private void Update()
    {
        UpdateUI();
        /*
        if (Input.GetKeyDown(KeyCode.F1))
        {
            GainExperience(5);
        }
        */
    }

    public void SetExp(int amount)
    {
        currentExp = amount;
    }
    public void SetExpToLevel(int amount)
    {
        expToLevel = amount;
    }
    /*
    public void GainExperience(int amount)
    {
        currentExp += amount;
        if(currentExp >= expToLevel)
        {
            levelUp();
        }
    }
    */
    public void SetLevel(int amount)
    {
        level = amount;
    }
    /*
    private void levelUp()
    {
        level++;
        currentExp -= expToLevel;
        expToLevel = Mathf.RoundToInt(expToLevel*expGrowthMultiplier);
    }
    */
    public void UpdateUI()
    {
        if (ExpSlider != null)
        {
            ExpSlider.maxValue = expToLevel;
            ExpSlider.value = currentExp;
        }

        if (currentLevelTxt != null)
        {
            currentLevelTxt.text = "Level: " + level;
        }
    }
}
