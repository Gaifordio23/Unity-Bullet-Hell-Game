using UnityEngine;
using UnityEngine.UI;

public class PlayerSpawner : MonoBehaviour
{
    public GameObject char1Prefab;
    public GameObject char2Prefab;

    void Start()
    {
        SpawnPlayer();
    }

    void SpawnPlayer()
    {
        int selected = PlayerPrefs.GetInt("SelectedCharacter", 0);
        GameObject prefabToSpawn = selected == 0 ? char1Prefab : char2Prefab;

        if (prefabToSpawn != null)
        {
            GameObject player = Instantiate(prefabToSpawn, Vector3.zero, Quaternion.identity);
            Debug.Log("Spawned player: " + player.name);

            // Try multiple ways to find the UI
            Text liveTextComponent = null;

            // Method 1: Find by exact name
            GameObject liveTextObj = GameObject.Find("LiveText");
            if (liveTextObj != null)
            {
                liveTextComponent = liveTextObj.GetComponent<Text>();
                Debug.Log("Found LiveText by name: " + liveTextObj.name);
            }

            // Method 2: Search in Canvas if first method fails
            if (liveTextComponent == null)
            {
                Canvas canvas = FindFirstObjectByType<Canvas>();
                if (canvas != null)
                {
                    Text[] allTexts = canvas.GetComponentsInChildren<Text>(true);
                    foreach (Text text in allTexts)
                    {
                        if (text.gameObject.name.Contains("Live") || text.text.Contains("Lives"))
                        {
                            liveTextComponent = text;
                            Debug.Log("Found LiveText in Canvas: " + text.gameObject.name);
                            break;
                        }
                    }
                }
            }

            // Method 3: Find any text that might be lives
            if (liveTextComponent == null)
            {
                Text[] allTextsInScene = FindObjectsByType<Text>(FindObjectsSortMode.None);
                foreach (Text text in allTextsInScene)
                {
                    if (text.text.StartsWith("Lives:"))
                    {
                        liveTextComponent = text;
                        Debug.Log("Found LiveText by text content: " + text.text);
                        break;
                    }
                }
            }

            // Assign to player - FIXED FOR BOTH CHARACTER TYPES
            if (liveTextComponent != null)
            {
                // Try PlayerController first (Character 1)
                PlayerController playerController = player.GetComponent<PlayerController>();
                if (playerController != null)
                {
                    playerController.livesText = liveTextComponent;
                    playerController.UpdateLivesUI();
                    Debug.Log("Successfully assigned LiveText to PlayerController (Character 1)");
                }
                else
                {
                    // Try PlayerHeavyController second (Character 2)
                    PlayerHeavyController heavyController = player.GetComponent<PlayerHeavyController>();
                    if (heavyController != null)
                    {
                        heavyController.livesText = liveTextComponent;
                        heavyController.UpdateLivesUI();
                        Debug.Log("Successfully assigned LiveText to PlayerHeavyController (Character 2)");
                    }
                    else
                    {
                        Debug.LogError("No player controller component found on spawned player!");
                    }
                }
            }
            else
            {
                Debug.LogError("Could not find LiveText UI element in the scene!");
                Debug.Log("Please make sure you have a UI Text object named 'LiveText' in your Canvas");
            }
        }
        else
        {
            Debug.LogError("Missing player prefab! Selected character index: " + selected);
        }

        Destroy(gameObject, 0.1f);
    }
}