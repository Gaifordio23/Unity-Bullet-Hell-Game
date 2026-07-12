using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHeavyController : MonoBehaviour
{
    [Header("Player Stats")] public int maxLives = 5;
    private int currentLives;
    private bool isInvincible = false, isDead = false;
    public float invincibilityDuration = 2f;

    [Header("Movement")] public float speed = 12f, focusSpeed = 5f;

    [Header("Shooting Stats")] public float fireRate = 0.25f;
    private float nextFireTime = 0f;
    public int bulletDamage = 5, baseBulletCount = 5, focusBulletCount = 8;
    public float bulletSpread = 30f;

    [Header("Audio")] public AudioClip laserSound;
    private AudioSource audioSource;

    [Header("References")]
    public Rigidbody2D rb;
    public GameObject hitboxSprite;
    public Text livesText;
    public SpriteRenderer spriteRenderer;

    [Header("Boundaries")]
    public float minX = -10.25f, maxX = 1.35f, minY = -5.75f, maxY = 5.55f;

    void Start()
    {
        Time.timeScale = 1f; // UNPAUSE

        currentLives = maxLives;
        isDead = false;
        isInvincible = false;

        if (livesText == null)
        {
            GameObject liveTextObj = GameObject.Find("LiveText");
            if (liveTextObj != null) livesText = liveTextObj.GetComponent<Text>();
        }

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.volume = 0.7f;

        UpdateLivesUI();
    }

    void Update()
    {
        if (isDead) return;

        bool isFocusing = Input.GetKey(KeyCode.LeftShift);
        if (hitboxSprite != null) hitboxSprite.SetActive(isFocusing);

        if (Input.GetKey(KeyCode.Space) && Time.time >= nextFireTime)
        {
            Shoot(isFocusing);
            nextFireTime = Time.time + fireRate;
        }
    }

    void FixedUpdate()
    {
        if (isDead || rb == null) return;

        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");
        bool isFocusing = Input.GetKey(KeyCode.LeftShift);
        float currentSpeed = isFocusing ? focusSpeed : speed;

        Vector2 movement = new Vector2(moveX, moveY).normalized * currentSpeed;
        rb.linearVelocity = movement;

        Vector2 pos = rb.position;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.y = Mathf.Clamp(pos.y, minY, maxY);
        rb.position = pos;
    }

    void Shoot(bool isFocusing)
    {
        int bulletCount = isFocusing ? focusBulletCount : baseBulletCount;
        float angleStep = bulletSpread / (bulletCount - 1);
        float startAngle = -bulletSpread / 2f;

        for (int i = 0; i < bulletCount; i++)
        {
            GameObject bullet = ObjectPooler.Instance.GetBullet();
            if (bullet != null)
            {
                bullet.transform.position = transform.position;
                bullet.transform.rotation = Quaternion.identity;

                float angle = startAngle + (i * angleStep);
                Vector2 shootDir = Quaternion.Euler(0, 0, angle) * Vector2.up;

                Bullet bScript = bullet.GetComponent<Bullet>();
                if (bScript != null)
                {
                    bScript.isEnemyBullet = false;
                    bScript.direction = shootDir;
                    bScript.speed = 20f;
                    bScript.isHoming = false;
                    bScript.damage = bulletDamage;
                }
            }
        }

        if (laserSound != null && audioSource != null)
            audioSource.PlayOneShot(laserSound, 0.7f);
    }

    public void GetHit(GameObject bullet)
    {
        if (isInvincible || isDead) return;
        bullet.SetActive(false);
        LoseLife();
    }

    void LoseLife()
    {
        currentLives--;
        if (currentLives < 0) currentLives = 0;
        UpdateLivesUI();

        if (currentLives <= 0)
        {
            isDead = true;
            if (rb != null) rb.linearVelocity = Vector2.zero;
            if (GameController.Instance != null) GameController.Instance.GameOver();
            gameObject.SetActive(false);
        }
        else
        {
            StartCoroutine(InvincibilityRoutine());
        }
    }

    IEnumerator InvincibilityRoutine()
    {
        isInvincible = true;
        if (spriteRenderer != null) spriteRenderer.color = new Color(1f, 1f, 1f, 0.5f);
        yield return new WaitForSeconds(invincibilityDuration);
        if (spriteRenderer != null) spriteRenderer.color = Color.white;
        isInvincible = false;
    }

    public void UpdateLivesUI()
    {
        if (livesText == null)
        {
            GameObject liveTextObj = GameObject.Find("LiveText");
            if (liveTextObj != null) livesText = liveTextObj.GetComponent<Text>();
        }
        if (livesText != null) livesText.text = "Lives: " + currentLives;
    }
}