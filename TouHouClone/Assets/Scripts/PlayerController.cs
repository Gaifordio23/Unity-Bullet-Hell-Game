using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [Header("Player Stats")]
    public int maxLives = 5;
    protected int currentLives;
    protected bool isInvincible = false;
    protected bool isDead = false;
    public float invincibilityDuration = 2f;

    [Header("Movement")]
    public float speed = 10f;
    public float focusSpeed = 3f;

    [Header("Shooting Stats")]
    public float fireRate = 0.1f;
    protected float nextFireTime = 0f;
    public Vector2 shootDirection = new Vector2(0, 1);

    [Header("Audio")]
    public AudioClip laserSound;
    protected AudioSource audioSource;

    [Header("References")]
    public Rigidbody2D rb;
    public GameObject hitboxSprite;
    public Text livesText;
    public SpriteRenderer spriteRenderer;

    [Header("Boundaries")]
    public float minX = -10.25f;
    public float maxX = 1.35f;
    public float minY = -5.75f;
    public float maxY = 5.55f;

    void Start()
    {
        currentLives = maxLives;
        isDead = false;
        isInvincible = false;

        // Find UI text
        if (livesText == null)
        {
            GameObject liveTextObj = GameObject.Find("LiveText");
            if (liveTextObj != null)
            {
                livesText = liveTextObj.GetComponent<Text>();
            }
        }

        // AUDIO SETUP - FIXED
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.loop = false;
        }

        UpdateLivesUI();

        // Debug sound setup
        if (laserSound == null)
        {
            Debug.LogWarning("LaserSound not assigned to PlayerController!");
        }
        else
        {
            Debug.Log("PlayerController sound assigned: " + laserSound.name);
        }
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

    protected virtual void Shoot(bool isHomingMode)
    {
        GameObject bullet = ObjectPooler.Instance.GetBullet();
        if (bullet != null)
        {
            bullet.transform.position = transform.position;
            bullet.transform.rotation = Quaternion.identity;

            Bullet bScript = bullet.GetComponent<Bullet>();
            if (bScript != null)
            {
                bScript.isEnemyBullet = false;
                bScript.direction = shootDirection;
                bScript.speed = 20f;
                bScript.isHoming = isHomingMode;
                bScript.damage = 1; // Default damage
            }

            // PLAY SOUND - FIXED
            if (laserSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(laserSound, 0.5f);
                Debug.Log("Player 1 shooting sound played");
            }
            else
            {
                if (laserSound == null) Debug.LogError("LaserSound is null!");
                if (audioSource == null) Debug.LogError("AudioSource is null!");
            }
        }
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
            if (liveTextObj != null)
            {
                livesText = liveTextObj.GetComponent<Text>();
            }
        }

        if (livesText != null)
        {
            livesText.text = "Lives: " + currentLives;
        }
    }
}