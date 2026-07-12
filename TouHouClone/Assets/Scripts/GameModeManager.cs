using UnityEngine;

public class GameModeManager : MonoBehaviour
{
    public static GameModeManager Instance;

    public enum GameMode { Normal, BossRush }
    public GameMode currentMode = GameMode.Normal;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetBossRushMode() => currentMode = GameMode.BossRush;
    public void SetNormalMode() => currentMode = GameMode.Normal;
    public bool IsBossRush() => currentMode == GameMode.BossRush;
}