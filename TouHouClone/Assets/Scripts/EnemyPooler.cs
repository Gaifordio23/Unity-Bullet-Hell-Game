using System.Collections.Generic;
using UnityEngine;

public class EnemyPooler : MonoBehaviour
{
    public static EnemyPooler Instance;
    public GameObject bulletPrefab;
    public int poolSize = 1000; // Increased for Boss 5 intensity

    private List<GameObject> pooledBullets;

    void Awake() => Instance = this;

    void Start()
    {
        pooledBullets = new List<GameObject>();
        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(bulletPrefab);
            obj.SetActive(false);
            pooledBullets.Add(obj);
        }
    }

    public GameObject GetBullet()
    {
        for (int i = 0; i < pooledBullets.Count; i++)
        {
            if (!pooledBullets[i].activeInHierarchy)
            {
                pooledBullets[i].SetActive(true);
                return pooledBullets[i];
            }
        }
        return null;
    }

    // NEW: Call this to clear the screen instantly
    public void DeactivateAllBullets()
    {
        foreach (GameObject bullet in pooledBullets)
        {
            if (bullet.activeInHierarchy) bullet.SetActive(false);
        }
    }
}