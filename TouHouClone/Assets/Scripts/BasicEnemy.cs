using UnityEngine;

public class BasicEnemy : MonoBehaviour
{
    [Header("Stats")]
    public int health = 10;
    public float moveSpeed = 2f;
    public float hoverSpeed = 1f;
    public float hoverAmplitude = 0.5f;

    [Header("Horizontal Movement")]
    public float horizontalSpeed = 1f;
    public float horizontalRange = 3f;
    private float horizontalDirection = 1f;

    [Header("Shooting")]
    public float fireRate = 1f;
    public int bulletsPerShot = 3;
    public float bulletSpread = 30f;
    private float fireTimer;

    [Header("Spawning")]
    public static int enemiesOnScreen = 0;
    public static int maxEnemiesOnScreen = 3;

    private bool hasEnteredScreen = false;
    private Vector3 hoverStartPos;
    private float hoverTimer = 0f;
    private bool isHovering = false;
    private float horizontalTimer = 0f;

    void Start()
    {
        fireTimer = Random.Range(0f, fireRate);
        transform.rotation = Quaternion.Euler(0, 0, 180f);

        

        enemiesOnScreen++;
        hoverStartPos = transform.position;

        // Randomize starting direction
        horizontalDirection = Random.Range(0, 2) == 0 ? 1f : -1f;
    }

    void Update()
    {


        // Move down until reaching hover position
        if (!isHovering)
        {
            transform.Translate(Vector3.down * moveSpeed * Time.deltaTime, Space.World);

            // Start hovering when reaching target Y position
            if (transform.position.y <= 4f)
            {
                isHovering = true;
                hoverStartPos = transform.position;
            }
        }
        else
        {
            // Hovering vertical motion
            hoverTimer += Time.deltaTime;
            float verticalOffset = Mathf.Sin(hoverTimer * hoverSpeed) * hoverAmplitude;

            // Horizontal motion - move back and forth
            horizontalTimer += Time.deltaTime;
            float horizontalMovement = Mathf.Sin(horizontalTimer * horizontalSpeed) * horizontalRange;

            // Combine both movements
            Vector3 newPos = new Vector3(
                hoverStartPos.x + horizontalMovement,
                hoverStartPos.y + verticalOffset,
                0
            );

            // Keep within screen bounds
            newPos.x = Mathf.Clamp(newPos.x, -9.75f, 0.85f);
            newPos.y = Mathf.Clamp(newPos.y, 1f, 4.5f);

            transform.position = newPos;

            // Change direction if hitting bounds
            if (newPos.x <= -9.75f || newPos.x >= 0.85f)
            {
                horizontalSpeed *= -1; // Reverse direction
            }
        }

        // "Early Spawn" Fix: Only count as active once inside camera bounds
        if (!hasEnteredScreen && transform.position.y < 5.55f)
        {
            hasEnteredScreen = true;
        }

        fireTimer += Time.deltaTime;
        if (fireTimer >= fireRate)
        {
            ShootTriple();
            fireTimer = 0;
        }
    }

    void ShootTriple()
    {
        if (EnemyPooler.Instance != null)
        {
            // Calculate spread angles
            float angleStep = bulletSpread / (bulletsPerShot - 1);
            float startAngle = -bulletSpread / 2f;

            for (int i = 0; i < bulletsPerShot; i++)
            {
                GameObject bulletGO = EnemyPooler.Instance.GetBullet();
                if (bulletGO != null)
                {
                    bulletGO.transform.position = transform.position;
                    bulletGO.transform.rotation = Quaternion.Euler(0, 0, 180f);
                    bulletGO.SetActive(true);

                    Bullet bulletScript = bulletGO.GetComponent<Bullet>();
                    if (bulletScript != null)
                    {
                        bulletScript.isEnemyBullet = true;
                        bulletScript.speed = 5f;

                        // Calculate spread direction
                        float angle = startAngle + (i * angleStep);
                        Vector2 spreadDir = Quaternion.Euler(0, 0, angle) * Vector2.down;
                        bulletScript.direction = spreadDir.normalized;
                    }
                }
            }
        }
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0) Die();
    }

    void Die()
    {
        if (GameController.Instance != null)
            GameController.Instance.AddScore(100);

        // Decrease enemy count
        enemiesOnScreen = Mathf.Max(0, enemiesOnScreen - 1);

        ReportToManager();
        Destroy(gameObject);
    }

    void OnBecameInvisible()
    {
        // Only count leaked enemies if they were actually on screen first
        if (hasEnteredScreen)
        {
            // Decrease enemy count
            enemiesOnScreen = Mathf.Max(0, enemiesOnScreen - 1);
            ReportToManager();
        }
        Destroy(gameObject);
    }

    void ReportToManager()
    {
        if (SpawnManager.Instance != null)
            SpawnManager.Instance.EnemyKilled();
    }

    void OnDestroy()
    {
        // Safety cleanup - ensure count doesn't go negative
        if (enemiesOnScreen > 0)
            enemiesOnScreen--;
    }
}