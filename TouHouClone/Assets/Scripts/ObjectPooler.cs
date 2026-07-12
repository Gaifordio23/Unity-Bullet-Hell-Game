using System.Collections.Generic;
using UnityEngine;

public class ObjectPooler : MonoBehaviour
{
    public static ObjectPooler Instance; // Allows Player to access this easily

    [Header("Settings")]
    public GameObject bulletPrefab; // The yellow bullet
    public int poolSize = 20;       // 20 bullets is plenty for the player

    private List<GameObject> pooledBullets;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // create the list
        pooledBullets = new List<GameObject>();

        // fill the list with sleeping bullets
        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(bulletPrefab);
            obj.SetActive(false);
            pooledBullets.Add(obj);
        }
    }

    public GameObject GetBullet()
    {
        // find a sleeping bullet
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
}