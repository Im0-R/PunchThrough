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
        if (comboText.transform.localScale.x > 1.0f)
        {
            comboText.transform.localScale -= Vector3.one * Time.deltaTime * 2.5f;
        }
    }
    public void HandleScoreText()
    {

        scoreText.text = GameManager.Instance.GetScore().ToString() + "x";
    }
    public void HandleTimerText(float timeRemaining)
    {
        int minutes = Mathf.FloorToInt(timeRemaining / 60f);
        int seconds = Mathf.FloorToInt(timeRemaining % 60f);
        timerText.text = minutes + ":" + seconds;
    }
    public void AnimComboText()
    {
        // Increase the scale of the combo text when called
        comboText.transform.localScale += Vector3.one * 0.3f;
        comboText.transform.localScale = Vector3.Min(comboText.transform.localScale, Vector3.one * 2.0f);

    }
}
