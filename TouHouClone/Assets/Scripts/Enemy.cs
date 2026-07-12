using UnityEngine;
using UnityEngine.UI;

public class Enemy : MonoBehaviour
{
    [Header("Stats")]
    public int maxHealth = 50;
    protected int currentHealth;
    protected int currentPhase = 1;

    public PatternEmitter gun;
    public Slider healthBar;

    [Header("Movement")]
    public float baseMoveSpeed = 1.8f; // horizontal sin speed
    public float phase3MoveSpeed = 7f; // diagonal

    [Header("Boundaries")]
    public float minX = -10.25f;
    public float maxX = 1.35f;
    public float minY = -5.75f;
    public float maxY = 5.55f;

    protected Vector3 startPos;
    private Vector2 diagonalDir = new Vector2(1, -1);
    private float teleportTimer = 0f;
    private int teleportIndex = 0;
    private Vector3[] teleportPoints = new Vector3[]
    {
        new Vector3(-10.25f, 5.55f, 0),
        new Vector3(1.35f, 5.55f, 0),
        new Vector3(-4.325f, 3f, 0)
    };

    protected virtual void Start()
    {
        currentHealth = maxHealth;
        startPos = transform.position;

        if (healthBar != null)
        {
            healthBar.maxValue = maxHealth;
            healthBar.value = currentHealth;
        }

        if (gun != null)
        {
            // Ensure gun faces downward
            gun.transform.rotation = Quaternion.Euler(0, 0, 180f);

            gun.patternMode = PatternEmitter.PatternType.Circle;
            gun.bulletsPerRing = 6;
            gun.bulletSpeed = 4f;
            gun.fireRate = 1.5f;
            gun.angleSpread = 360f;
        }
    }

    protected virtual void Update()
    {
        if (currentPhase == 1)
        {
            float newX = startPos.x + Mathf.Sin(Time.time * baseMoveSpeed) * 3f;
            transform.position = new Vector3(newX, startPos.y, 0);
        }
        else if (currentPhase == 2)
        {
            teleportTimer -= Time.deltaTime;
            if (teleportTimer <= 0)
            {
                transform.position = teleportPoints[teleportIndex];
                if (gun != null) gun.ForceFire();
                teleportIndex++;
                if (teleportIndex >= teleportPoints.Length) teleportIndex = 0;
                teleportTimer = 0.8f;
            }
        }
        else if (currentPhase == 3)
        {
            transform.Translate(diagonalDir * phase3MoveSpeed * Time.deltaTime);
            if (transform.position.x >= maxX || transform.position.x <= minX) diagonalDir.x *= -1;
            if (transform.position.y >= maxY || transform.position.y <= 0) diagonalDir.y *= -1;
            transform.position = new Vector3(
                Mathf.Clamp(transform.position.x, minX, maxX),
                Mathf.Clamp(transform.position.y, 0, maxY),
                0
            );
        }
    }

    public virtual void TakeDamage(int damage)
    {
        currentHealth -= damage;
        float hp = (float)currentHealth / maxHealth;

        if (hp <= 0.3f && currentPhase < 3) currentPhase = 3;
        else if (hp <= 0.6f && currentPhase < 2) currentPhase = 2;

        if (healthBar != null) healthBar.value = currentHealth;
        if (currentHealth <= 0) Die();
    }

    protected virtual void Die()
    {
        if (GameController.Instance != null)
        {
            GameController.Instance.AddScore(10000);

            // Only trigger victory in normal mode, not in boss rush
            if (GameModeManager.Instance == null || !GameModeManager.Instance.IsBossRush())
            {
                GameController.Instance.Victory();
            }
        }
        Destroy(gameObject);
    }
}