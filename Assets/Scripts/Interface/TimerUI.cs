/**
 * -------------------------------------------------------------
 * Auteur : Antoine Benjamin Pierrot
 * -------------------------------------------------------------
 */

using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class TimerUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private float levelTimeInMinutes = 15f;

    private float timeRemaining;
    private bool isTimerRunning;

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        ResetTimer();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ResetTimer();
    }

    public void ResetTimer()
    {
        timeRemaining = levelTimeInMinutes * 60f;
        isTimerRunning = true;
        UpdateTimerText();
    }

    private void Update()
    {
        if (!isTimerRunning) return;

        if (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;
            UpdateTimerText();
        }
        else
        {
            timeRemaining = 0;
            isTimerRunning = false;
            UpdateTimerText();
            //GameOver();
        }
    }

    private void UpdateTimerText()
    {
        if (timerText != null)
        {
            float minutes = Mathf.FloorToInt(timeRemaining / 60);
            float seconds = Mathf.FloorToInt(timeRemaining % 60);
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }

    /*
    private void GameOver()
    {
        Debug.Log("Game Over! Time's up.");
        if (GameOverManager.instance != null)
        {
            GameOverManager.instance.OnPlayerDeath();
        }
        else
        {
            Debug.LogError("GameOverManager instance not found!");
            // Fallback in case the manager is missing
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    */
}
