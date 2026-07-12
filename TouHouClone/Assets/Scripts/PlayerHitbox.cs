using UnityEngine;

public class PlayerHitbox : MonoBehaviour
{
    public PlayerController mainController;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Bullet b = other.GetComponent<Bullet>();

        // IMPORTANT: Only trigger if the bullet is actually an ENEMY bullet
        if (b != null && b.isEnemyBullet)
        {
            if (mainController != null)
            {
                mainController.GetHit(other.gameObject);
            }
        }
        // If it's your own bullet (isEnemyBullet == false), this code does nothing!
    }
}