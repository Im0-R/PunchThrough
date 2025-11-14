using UnityEngine;
using UnityEngine.Events;

public class GameTimer : MonoBehaviour
{
    public float levelDuration = 60f; // in seconds
    private float currentTime;

    public bool IsRunning { get; private set; }

    public UnityEvent OnTimerEnd;

    void Awake()
    {
        currentTime = levelDuration;
        IsRunning = false;
        Debug.Log("GameTimer initialized with duration: " + levelDuration + " seconds.");
    }

    void Update()
    {
        if (!IsRunning) return;

        currentTime -= Time.deltaTime;

        if (currentTime <= 0f)
        {
            //End the timer
            currentTime = 0f;
            IsRunning = false;
            OnTimerEnd?.Invoke();

        }
    }

    public void StartTimer()
    {
        currentTime = levelDuration;
        IsRunning = true;
    }
    public void StopTimer()
    {
        IsRunning = false;
    }
    public float GetTimer()
    {
        return currentTime;
    }
}
