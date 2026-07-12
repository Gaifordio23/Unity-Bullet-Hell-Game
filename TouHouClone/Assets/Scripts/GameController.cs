using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    public static GameController Instance;

    [Header("UI Panels")]
    public GameObject gameOverPanel;
    public GameObject victoryPanel;
    public GameObject bossHealthBar;

    [Header("Score & Graze UI")]
    public Text scoreText;
    public Text grazeText;

    [Header("Timer")]
    public Text timerText; // ADD: Drag a UI Text element here

    [Header("Gameplay Stats")]
    public int score = 0;
    private int grazeCount = 0;
    private bool gameEnded = false;

    // ADD: Timer variables
    private float gameTime = 0f;
    private bool timerRunning = true;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // 1. Give the manager a tiny moment to exist, then pull data
        if (GameDataManager.Instance != null)
        {
            // 2. Overwrite the default '0' with the saved total
            this.grazeCount = GameDataManager.Instance.totalGraze;

            // 3. IMMEDIATELY update the UI so the player doesn't see a '0'
            UpdateGrazeUI();
            UpdateScoreUI();

            Debug.Log("Graze Loaded: " + grazeCount);
        }
        else
        {
            Debug.LogWarning("GameDataManager not found in this scene!");
        }
    }

    void Update()
    {
        // ADD: Timer update
        if (timerRunning)
        {
            gameTime += Time.deltaTime;
            UpdateTimerUI();
        }
    }

    // ADD: Timer UI update method
    void UpdateTimerUI()
    {
        if (timerText != null)
        {
            // Format as MM:SS.ms
            int minutes = (int)(gameTime / 60);
            int seconds = (int)(gameTime % 60);
            int milliseconds = (int)((gameTime * 100) % 100);

            timerText.text = string.Format("{0:00}:{1:00}.{2:00}", minutes, seconds, milliseconds);
        }
    }

    // ADD: Get formatted time string
    string GetFormattedTime()
    {
        int minutes = (int)(gameTime / 60);
        int seconds = (int)(gameTime % 60);
        int milliseconds = (int)((gameTime * 100) % 100);

        return string.Format("{0:00}:{1:00}.{2:00}", minutes, seconds, milliseconds);
    }

    // ADD: Stop timer
    void StopTimer()
    {
        timerRunning = false;
    }

    public void AddScore(int amount)
    {
        if (gameEnded) return;
        score += amount;
        UpdateScoreUI();
    }

    public void AddGraze(int amount)
    {
        if (gameEnded) return;

        grazeCount++;
        score += amount;

        UpdateScoreUI();
        UpdateGrazeUI();
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score.ToString("000000");
        }
    }

    void UpdateGrazeUI()
    {
        if (grazeText != null)
        {
            grazeText.text = "Graze: " + grazeCount.ToString();
        }
    }

    public void GameOver()
    {
        if (gameEnded) return;
        gameEnded = true;

        StopTimer(); // ADD: Stop timer

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);

            // ADD: Show time on game over
            Text[] texts = gameOverPanel.GetComponentsInChildren<Text>();
            foreach (Text text in texts)
            {
                if (text.name.Contains("Time") || text.text.Contains("Time"))
                {
                    text.text = "Time: " + GetFormattedTime();
                    break;
                }
            }
        }
    }

    public void Victory()
    {
        if (gameEnded) return;
        gameEnded = true;

        StopTimer(); // ADD: Stop timer

        // --- BOSS RUSH DATA SAVING ---
        if (GameDataManager.Instance != null)
        {
            GameDataManager.Instance.totalGraze = grazeCount;
        }

        // Clean up bullets
        Bullet[] allBullets = FindObjectsByType<Bullet>(FindObjectsSortMode.None);
        foreach (Bullet b in allBullets)
        {
            b.gameObject.SetActive(false);
        }

        // --- AUTOMATIC LEVEL TRANSITION ---
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;

        // Check if there is actually a next scene
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            victoryPanel.SetActive(true);

            // ADD: Show time on victory
            Text[] texts = victoryPanel.GetComponentsInChildren<Text>();
            foreach (Text text in texts)
            {
                if (text.name.Contains("Time") || text.text.Contains("Time"))
                {
                    text.text = "Time: " + GetFormattedTime();
                    break;
                }
            }
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // ADD: Method to return to main menu
    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene(0); // Assuming scene 0 is MainMenu
    }
}