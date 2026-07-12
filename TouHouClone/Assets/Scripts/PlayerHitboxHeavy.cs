using UnityEngine;

public class PlayerHitboxHeavy : MonoBehaviour
{
    private PlayerHeavyController controller;

    void Start() => controller = GetComponentInParent<PlayerHeavyController>();

    void OnTriggerEnter2D(Collider2D other)
    {
        if (controller == null) return;
        Bullet bullet = other.GetComponent<Bullet>();
        if (bullet != null && bullet.isEnemyBullet)
            controller.GetHit(bullet.gameObject);
    }
}