using UnityEngine;
using System.Collections;

public class Enemy3 : Enemy
{
    [Header("Phase 1: Windmill")]
    public float p1RotationSpeed = 60f;
    public int p1Bullets = 8;
    public float p1FireRate = 0.6f;

    [Header("Phase 2: Pulse Spiral")]
    public float p2SpiralSpeed = 350f;
    public int p2Bullets = 24;
    public float p2FireRate = 0.07f;

    [Header("Phase 3: Oscillating Barrier")]
    public float p3FireRate = 0.2f;
    public int p3Bullets = 10;
    public float p3HorizontalSpeed = 1.5f;
    private float barrierDirection = 1f;

    [Header("Phase 4: Spiral + Fan Combo")]
    public int p4FanBullets = 8;
    public float p4FanFireRate = 0.25f;
    public float p4SpiralRotation = 180f;
    public float p4SpiralFireRate = 0.2f;

    [Header("Phase 5: Focused Fan Ramp")]
    public int p5Bullets = 12;
    public float p5FireRate = 0.15f;
    public float p5AngleSpread = 60f;

    private int lastPhase = 0;
    private SpriteRenderer sr;

    protected override void Start()
    {
        base.Start();
        sr = GetComponent<SpriteRenderer>();

        // Optional: increase health so all 5 phases are visible
        maxHealth = 500;
        currentHealth = maxHealth;
        if (healthBar != null) healthBar.maxValue = maxHealth;
        if (healthBar != null) healthBar.value = currentHealth;
    }

    protected override void Update()
    {
        // Small default movement: gentle floating
        float x = Mathf.Sin(Time.time * 1.5f) * 4f;
        float y = Mathf.Cos(Time.time * 0.75f) * 1.5f;
        transform.position = Vector3.Lerp(transform.position, startPos + new Vector3(x, y, 0), Time.deltaTime * 2f);

        if (gun == null) return;

        if (currentPhase != lastPhase)
        {
            gun.ResetRotation();
            lastPhase = currentPhase;
        }

        gun.bulletSpeed = 5f;

        switch (currentPhase)
        {
            case 1: // Windmill
                gun.patternMode = PatternEmitter.PatternType.Spiral;
                gun.bulletsPerRing = p1Bullets;
                gun.fireRate = p1FireRate;
                gun.rotationSpeed = p1RotationSpeed;
                gun.angleSpread = 360f;
                break;

            case 2: // Pulse Spiral
                gun.patternMode = PatternEmitter.PatternType.Spiral;
                gun.bulletsPerRing = p2Bullets;
                gun.fireRate = p2FireRate;
                gun.rotationSpeed = p2SpiralSpeed;
                gun.angleSpread = 360f;
                break;

            case 3: // Spinning Waves
                    // Horizontal float movement
                float floatX = Mathf.Sin(Time.time * 1.5f) * 3f;
                transform.position = startPos + new Vector3(floatX, 3f, 0); // stay near top-middle

                if (gun != null)
                {
                    // Fire expanding circular waves
                    gun.patternMode = PatternEmitter.PatternType.Circle;
                    gun.bulletsPerRing = 12;
                    gun.fireRate = 0.15f; // time between waves
                    gun.rotationSpeed = 90f; // rotating while shooting
                    gun.angleSpread = 360f;
                }
                break;

            case 4: // Oscillating Barrier
                gun.patternMode = PatternEmitter.PatternType.Fan;
                gun.bulletsPerRing = p3Bullets;
                gun.fireRate = p3FireRate;
                gun.angleSpread = 120f;

                // horizontal oscillation
                Vector3 pos = transform.position;
                pos.x += p3HorizontalSpeed * barrierDirection * Time.deltaTime;
                if (pos.x > maxX || pos.x < minX) barrierDirection *= -1;
                transform.position = new Vector3(Mathf.Clamp(pos.x, minX, maxX), pos.y, 0);
                break;


            case 5: // Focused Fan Ramp
                gun.patternMode = PatternEmitter.PatternType.Fan;
                gun.bulletsPerRing = p5Bullets;
                gun.angleSpread = p5AngleSpread;
                gun.fireRate = p5FireRate;
                gun.rotationSpeed = 0f;
                break;
        }
    }

    public override void TakeDamage(int damage)
    {
        currentHealth -= damage;
        float hpPercent = (float)currentHealth / maxHealth;

        // Phase transitions: clear bullets + cyan flash
        if (hpPercent <= 0.8f && currentPhase < 2)
        {
            if (EnemyPooler.Instance != null) EnemyPooler.Instance.DeactivateAllBullets();
            currentPhase = 2;
            StartFlash();
        }
        else if (hpPercent <= 0.6f && currentPhase < 3)
        {
            if (EnemyPooler.Instance != null) EnemyPooler.Instance.DeactivateAllBullets();
            currentPhase = 3;
            StartFlash();
        }
        else if (hpPercent <= 0.4f && currentPhase < 4)
        {
            if (EnemyPooler.Instance != null) EnemyPooler.Instance.DeactivateAllBullets();
            currentPhase = 4;
            StartFlash();
        }
        else if (hpPercent <= 0.2f && currentPhase < 5)
        {
            if (EnemyPooler.Instance != null) EnemyPooler.Instance.DeactivateAllBullets();
            currentPhase = 5;
            StartFlash();
        }

        if (healthBar != null) healthBar.value = currentHealth;
        if (currentHealth <= 0) Die();
    }

    private void StartFlash()
    {
        if (sr != null) StartCoroutine(FlashCoroutine());
    }

    private IEnumerator FlashCoroutine()
    {
        sr.color = Color.cyan;
        yield return new WaitForSeconds(0.3f);
        sr.color = Color.white;
    }
}
