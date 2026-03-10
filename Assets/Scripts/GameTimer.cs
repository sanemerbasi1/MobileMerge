using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameTimer : MonoBehaviour
{
    [Header("Settings")]
    public float timeRemaining = 90f;
    private bool isGameOver = false;

    [Header("UI")]
    public TextMeshProUGUI timerText;
    public GameObject gameOverPanel;

    void Start()
    {
        Time.timeScale = 1; 
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }

    void Update()
    {
        if (isGameOver) return;

        if (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;
            UpdateDisplay();
        }
        else
        {
            timeRemaining = 0;
            TriggerGameOver();
        }
    }

    void UpdateDisplay()
    {
        int minutes = Mathf.FloorToInt(timeRemaining / 60);
        int seconds = Mathf.FloorToInt(timeRemaining % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    void TriggerGameOver()
    {
        isGameOver = true;
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        Time.timeScale = 0; 
    }
    public void ResetTimer()
{
    timeRemaining = 90f; 
    isGameOver = false;
    timerText.color = Color.white;
    if (gameOverPanel != null) gameOverPanel.SetActive(false);
    Time.timeScale = 1;
}

}