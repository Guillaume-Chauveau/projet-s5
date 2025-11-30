using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class PlayerExperience : MonoBehaviour
{
    public int level;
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
        if (Input.GetKeyDown(KeyCode.F1))
        {
            GainExperience(5);
        }
        UpdateUI();
    }

    
    public void GainExperience(int amount)
    {
        Debug.Log("J'ai reçu " + amount + " points d'expérience !");
        currentExp += amount;
        if(currentExp >= expToLevel)
        {
            levelUp();
        }
    }
    private void levelUp()
    {
        level++;
        currentExp -= expToLevel;
        expToLevel = Mathf.RoundToInt(expToLevel*expGrowthMultiplier);
    }
    public void UpdateUI()
    {
        ExpSlider.maxValue = expToLevel;
        ExpSlider.value = currentExp;
        currentLevelTxt.text = "Level: " + level;
    }
}
