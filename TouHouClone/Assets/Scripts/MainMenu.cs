using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // Add this variable for character selection
    private static int selectedCharacter = 0; // 0 = Char1, 1 = Char2

    // Add this method for character buttons
    public void SelectCharacter(int charIndex)
    {
        selectedCharacter = charIndex;
        PlayerPrefs.SetInt("SelectedCharacter", charIndex);
        Debug.Log("Selected character: " + charIndex);
    }

    public void PlayGame()
    {
        // Save selected character BEFORE loading scene
        PlayerPrefs.SetInt("SelectedCharacter", selectedCharacter);
        PlayerPrefs.Save();

        // Reset Graze
        if (GameDataManager.Instance != null)
        {
            GameDataManager.Instance.totalGraze = 0;
        }

        // Ensure normal mode
        GameModeManager manager = FindFirstObjectByType<GameModeManager>();
        if (manager != null)
        {
            manager.SetNormalMode();
        }

        SceneManager.LoadScene(1);
    }

    public void PlayBossRush()
    {
        // Save selected character BEFORE loading scene
        PlayerPrefs.SetInt("SelectedCharacter", selectedCharacter);
        PlayerPrefs.Save();

        // Reset Graze for new run
        if (GameDataManager.Instance != null)
        {
            GameDataManager.Instance.totalGraze = 0;
        }

        // Create or find GameModeManager
        GameModeManager manager = FindFirstObjectByType<GameModeManager>();
        if (manager == null)
        {
            GameObject gm = new GameObject("GameModeManager");
            manager = gm.AddComponent<GameModeManager>();
        }

        // Set to boss rush mode
        manager.SetBossRushMode();

        // Load game scene
        SceneManager.LoadScene(1);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}