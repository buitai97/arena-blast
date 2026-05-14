using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    [SerializeField] float startTime = 120f;          // seconds, change in Inspector
    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] GameObject gameOverScreen;

    float timeRemaining;
    bool timerRunning = true;

    void Start()
    {
        timeRemaining = startTime;
        Debug.Log("[GameTimer] Started. Duration: " + startTime + "s");
    }

    void Update()
    {
        if (!timerRunning) return;

        timeRemaining -= Time.deltaTime;

        // log every 30 seconds so you can see it ticking
        if (Mathf.FloorToInt(timeRemaining) % 30 == 0 && Mathf.FloorToInt(timeRemaining) != Mathf.FloorToInt(timeRemaining + Time.deltaTime))
            Debug.Log("[GameTimer] Time remaining: " + Mathf.CeilToInt(timeRemaining) + "s");

        UpdateTimerUI();

        if (timeRemaining <= 0)
        {
            timeRemaining = 0;
            timerRunning = false;
            Debug.Log("[GameTimer] Time's up! Triggering game over.");
            TriggerGameOver();
        }
    }

    void UpdateTimerUI()
    {
        if (timerText == null) return;

        int minutes = Mathf.FloorToInt(timeRemaining / 60);
        int seconds = Mathf.FloorToInt(timeRemaining % 60);
        timerText.text = string.Format("Time Remaining {0:0}:{1:00}", minutes, seconds);
    }

    void TriggerGameOver()
    {
        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (gameOverScreen != null)
            gameOverScreen.SetActive(true);
        else
            Debug.LogWarning("[GameTimer] No game over screen assigned!");
    }
}