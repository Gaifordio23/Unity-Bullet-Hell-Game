using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 20f;
    public Vector2 direction = Vector2.down;
    public bool isEnemyBullet = false;
    public bool hasGrazed = false;
    public int damage = 1;  // Damage variable added

    public bool isHoming = false;
    public float homingTurnSpeed = 10f;
    private Transform targetTransform;
    [HideInInspector] public float acceleration = 0f;

    void OnEnable()
    {
        // ORIGINAL COLORS RESTORED
        if (isEnemyBullet)
            GetComponent<SpriteRenderer>().color = Color.red;
        else
            GetComponent<SpriteRenderer>().color = Color.yellow; // Player bullets stay YELLOW

        hasGrazed = false;
        acceleration = 0f;
        targetTransform = null;
        if (isHoming && !isEnemyBullet) FindNewTarget();
    }

    void FindNewTarget()
    {
        BasicEnemy minion = FindFirstObjectByType<BasicEnemy>();
        if (minion != null) { targetTransform = minion.transform; return; }

        Enemy boss = FindFirstObjectByType<Enemy>();
        if (boss != null) targetTransform = boss.transform;
    }

    void Update()
    {
        if (acceleration != 0) speed += acceleration * Time.deltaTime;

        if (isHoming && !isEnemyBullet)
        {
            if (targetTransform == null) FindNewTarget();
            if (targetTransform != null)
            {
                Vector2 dirToTarget = (targetTransform.position - transform.position).normalized;
                direction = Vector3.RotateTowards(direction, dirToTarget, homingTurnSpeed * Time.deltaTime, 0.0f);
                direction.Normalize();
            }
        }

        transform.Translate(direction * speed * Time.deltaTime, Space.World);
    }

    void OnTriggerEnter2D(Collider2D hitInfo)
    {
        if (!isEnemyBullet)
        {
            Enemy boss = hitInfo.GetComponent<Enemy>();
            if (boss != null)
            {
                boss.TakeDamage(damage); // Use damage variable
                gameObject.SetActive(false);
                return;
            }

            BasicEnemy minion = hitInfo.GetComponent<BasicEnemy>();
            if (minion != null)
            {
                minion.TakeDamage(damage); // Use damage variable
                gameObject.SetActive(false);
            }
        }
    }

    void OnBecameInvisible() { gameObject.SetActive(false); }
}