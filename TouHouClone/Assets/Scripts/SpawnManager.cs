using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SpawnManager : MonoBehaviour
{
    public static SpawnManager Instance;

    [Header("Wave Configuration")]
    public GameObject minionPrefab;
    public int enemiesRequired = 10;
    private int killedCount = 0;
    private bool allEnemiesSpawned = false;
    private bool bossSpawned = false;

    [Header("Boss Configuration")]
    public GameObject bossPrefab; // Just one boss for normal mode
    public float spawnDelay = 3f;
    public Slider globalHealthBar;

    [Header("Boss Rush Settings")]
    public GameObject[] bossRushPrefabs;
    private int currentBossIndex = 0;
    private Enemy currentBossScript;
    private bool isSpawningNextBoss = false;

    void Awake() { Instance = this; }

    void Start()
    {
        if (GameModeManager.Instance != null && GameModeManager.Instance.IsBossRush())
        {
            // BOSS RUSH: Use the array
            StartBossRush();
        }
        else
        {
            // NORMAL: Use single boss prefab
            StartCoroutine(SpawnAllMinions());
        }
    }

    void ResetCounters()
    {
        killedCount = 0;
        allEnemiesSpawned = false;
        bossSpawned = false;
        currentBossIndex = 0;
        isSpawningNextBoss = false;
        BasicEnemy.enemiesOnScreen = 0; // Reset static counter
    }

    IEnumerator SpawnAllMinions()
    {
        Debug.Log($"Spawning {enemiesRequired} enemies...");

        for (int i = 0; i < enemiesRequired; i++)
        {
            // Wait if screen is full
            while (BasicEnemy.enemiesOnScreen >= BasicEnemy.maxEnemiesOnScreen)
            {
                yield return new WaitForSeconds(0.5f);
            }

            float spawnX = Random.Range(-9.75f, 0.85f);
            Vector3 spawnPos = new Vector3(spawnX, 6.5f, 0);

            Instantiate(minionPrefab, spawnPos, minionPrefab.transform.rotation);

            // Small delay between spawns
            yield return new WaitForSeconds(0.8f);
        }

        allEnemiesSpawned = true;
        Debug.Log("All enemies spawned. Waiting for kills...");
    }

    public void EnemyKilled()
    {
        // Ignore in boss rush
        if (GameModeManager.Instance != null && GameModeManager.Instance.IsBossRush())
            return;

        killedCount++;
        Debug.Log($"Enemy killed: {killedCount}/{enemiesRequired}");

        if (killedCount >= enemiesRequired && allEnemiesSpawned && !bossSpawned)
        {
            bossSpawned = true;
            StartCoroutine(SpawnBoss());
        }
    }

    IEnumerator SpawnBoss()
    {
        Debug.Log("All enemies killed! Preparing boss...");
        yield return new WaitForSeconds(spawnDelay);

        if (bossPrefab != null)
        {
            Vector3 spawnPos = new Vector3(-4.325f, 3f, 0);
            GameObject boss = Instantiate(bossPrefab, spawnPos, bossPrefab.transform.rotation);

            Enemy bossScript = boss.GetComponent<Enemy>();
            if (bossScript != null && globalHealthBar != null)
            {
                bossScript.healthBar = globalHealthBar;
                globalHealthBar.gameObject.SetActive(true);
                globalHealthBar.maxValue = bossScript.maxHealth;
                globalHealthBar.value = bossScript.maxHealth;
            }

            Debug.Log("BOSS SPAWNED!");
        }
        else
        {
            Debug.LogError("No boss prefab assigned!");
        }
    }

    // --- BOSS RUSH CODE (unchanged) ---
    void StartBossRush()
    {
        Debug.Log("Starting Boss Rush Mode!");
        StartCoroutine(SpawnNextBossWithDelay(1f));
    }

    IEnumerator SpawnNextBossWithDelay(float delay)
    {
        if (isSpawningNextBoss) yield break;
        isSpawningNextBoss = true;
        yield return new WaitForSeconds(delay);
        SpawnNextBoss();
        isSpawningNextBoss = false;
    }

    void SpawnNextBoss()
    {
        if (currentBossIndex >= bossRushPrefabs.Length || bossRushPrefabs[currentBossIndex] == null)
        {
            Debug.Log("BOSS RUSH COMPLETE!");
            if (GameController.Instance != null)
            {
                GameController.Instance.AddScore(50000);
                StartCoroutine(CompleteBossRush());
            }
            return;
        }

        Debug.Log($"Spawning Boss {currentBossIndex + 1}/{bossRushPrefabs.Length}");
        GameObject bossPrefab = bossRushPrefabs[currentBossIndex];
        Vector3 spawnPos = new Vector3(-4.325f, 3f, 0);
        GameObject boss = Instantiate(bossPrefab, spawnPos, bossPrefab.transform.rotation);

        currentBossScript = boss.GetComponent<Enemy>();
        if (currentBossScript != null && globalHealthBar != null)
        {
            currentBossScript.healthBar = globalHealthBar;
            globalHealthBar.gameObject.SetActive(true);
            globalHealthBar.maxValue = currentBossScript.maxHealth;
            globalHealthBar.value = currentBossScript.maxHealth;
        }
    }

    IEnumerator CompleteBossRush()
    {
        yield return new WaitForSeconds(3f);
        if (GameController.Instance != null) GameController.Instance.Victory();
    }

    void Update()
    {
        // Boss Rush logic
        if (GameModeManager.Instance != null && GameModeManager.Instance.IsBossRush())
        {
            if (currentBossScript == null && currentBossIndex < bossRushPrefabs.Length && !isSpawningNextBoss)
            {
                currentBossIndex++;
                CleanupBullets();
                StartCoroutine(SpawnNextBossWithDelay(2f));
            }
        }
    }

    void CleanupBullets()
    {
        Bullet[] allBullets = FindObjectsByType<Bullet>(FindObjectsSortMode.None);
        foreach (Bullet bullet in allBullets)
        {
            if (bullet.isEnemyBullet && bullet.gameObject.activeSelf)
                bullet.gameObject.SetActive(false);
        }
    }
}