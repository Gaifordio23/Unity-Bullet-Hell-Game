using UnityEngine;
using UnityEngine.UI; // If using UI Text
using TMPro; // If using TextMeshPro

public class Timer : MonoBehaviour
{
    public TextMeshProUGUI timerText; // Assign in Inspector
    private float currentTime = 0f;
    private bool isRunning = true;

    void Update()
    {
        if (isRunning)
        {
            currentTime += Time.deltaTime;
            UpdateTimerDisplay();
        }
    }

    void UpdateTimerDisplay()
    {
        // Format: 00:00.00
        int minutes = (int)(currentTime / 60);
        int seconds = (int)(currentTime % 60);
        int milliseconds = (int)((currentTime * 100) % 100);

        timerText.text = $"{minutes:00}:{seconds:00}.{milliseconds:00}";
    }

    public void StopTimer()
    {
        isRunning = false;
    }

    public void ResumeTimer()
    {
        isRunning = true;
    }

    // Call this when you win or die
    public void GameEnd()
    {
        StopTimer();
        Debug.Log($"Final Time: {timerText.text}");
    }

    public float GetCurrentTime()
    {
        return currentTime;
    }
}