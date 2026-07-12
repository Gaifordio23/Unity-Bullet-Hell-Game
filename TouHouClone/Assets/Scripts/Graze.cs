using UnityEngine;

public class Graze : MonoBehaviour
{
    public int pointsPerGraze = 500;

    void OnTriggerEnter2D(Collider2D other)
    {
        Bullet b = other.GetComponent<Bullet>();

        if (b != null && b.isEnemyBullet && !b.hasGrazed)
        {
            b.hasGrazed = true;
            if (GameController.Instance != null)
            {
                GameController.Instance.AddGraze(pointsPerGraze);
            }
            // This will prove the large green circle is working
            //Debug.Log("OUTER RING: Graze successful at radius " + GetComponent<CircleCollider2D>().radius);
        }
    }
}