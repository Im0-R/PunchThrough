using TMPro;
using UnityEngine;

public class CanvasGame : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI comboText;
    public TextMeshProUGUI timerText;
    void Update()
    {
        HandleComboText();
        HandleScoreText();
        HandleTimerText(GameManager.Instance.gameTimer.IsRunning ? GameManager.Instance.gameTimer.levelDuration - Time.timeSinceLevelLoad : 0f);
    }
    public void HandleComboText()
    {
        comboText.text = "Combo: " + GameManager.Instance.GetCombo().ToString();
    }
    public void HandleScoreText()
    {
        scoreText.text = "Score: " + GameManager.Instance.GetScore().ToString();
    }
    public void HandleTimerText(float timeRemaining)
    {
        int minutes = Mathf.FloorToInt(timeRemaining / 60f);
        int seconds = Mathf.FloorToInt(timeRemaining % 60f);
        timerText.text = minutes + ":" + seconds;
        Debug.Log("Timer updated: " + timeRemaining);
    }
}
