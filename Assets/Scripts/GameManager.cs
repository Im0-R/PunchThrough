using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] public GameTimer gameTimer;
    private CanvasGame canvasGame;
    [Header("Player Stats")]
    public int score = 0;
    public int combo = 0;
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    void Start()
    {
        canvasGame = FindAnyObjectByType<CanvasGame>();
        if (canvasGame == null)
        {
            Debug.LogError("CanvasGame not found in the scene.");
        }
    }

    public void AddScore(int amount)
    {

        int scaledAmount = amount * (1 + combo / 5);
        score += amount * scaledAmount;

        if (canvasGame != null)
        {
            canvasGame.AnimComboText();
        }
    }

    public void ResetScore()
    {
        score = 0;
    }

    public int GetScore()
    {
        return score;
    }
    public void AddCombo(int amount)
    {
        combo += amount;
    }
    public void ResetCombo()
    {
        combo = 0;
    }
    public int GetCombo()
    {
        return combo;
    }
    public PlayerController GetPlayer()
    {
        PlayerController pc = FindAnyObjectByType<PlayerController>();
        if (pc == null)
        {
            Debug.LogError("PlayerController not found in the scene.");
            return null;
        }
        return pc;
    }
    public void PauseGame()
    {
        Time.timeScale = 0f;
        gameTimer.StopTimer();
    }

}
