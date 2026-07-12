using UnityEngine;

public class Enemy4 : Enemy
{
    [Header("Phase 1: Binary Rain")]
    public int p1Bullets = 14;
    public float p1FireRate = 0.5f;

    [Header("Phase 2: Binary Cross")]
    public int p2Bullets = 4;
    public float p2FireRate = 0.12f;
    public float p2RotateSpeed = 40f;

    [Header("Phase 3: Spiral Bloom")]
    public int p3Bullets = 18;
    public float p3FireRate = 0.08f;
    public float p3RotationSpeed = 500f;
    public float p3BulletSpeed = 7f;
    public float p3Acceleration = 2f;

    [Header("Phase 4: Wavy Fan Burst")]
    public int p4Bullets = 10;
    public float p4FireRate = 0.25f;
    public float p4Amplitude = 1.5f;
    public float p4Frequency = 2f;

    [Header("Phase 5: Spiral + Circle Combo")]
    public int p5Bullets = 12;
    public float p5FireRate = 0.15f;
    public float p5RotationSpeed = 120f;

    private int lastPhase = 0;
    private float phase4Time;

    protected override void Update()
    {
        // Handle phase flash/dance
        if (currentPhase != lastPhase)
        {
            // Cyan flash on sprite to indicate new phase
            GetComponent<SpriteRenderer>().color = Color.cyan;

            // Clear all bullets
            if (EnemyPooler.Instance != null) EnemyPooler.Instance.DeactivateAllBullets();

            lastPhase = currentPhase;
            phase4Time = 0f;
        }
        else
        {
            // Revert color gradually back to white
            GetComponent<SpriteRenderer>().color = Color.Lerp(GetComponent<SpriteRenderer>().color, Color.white, Time.deltaTime * 4f);
        }

        Vector3 targetPos = startPos;
        if (currentPhase == 1)
        {
            // Simple vertical drift
            float x = Mathf.Sin(Time.time * 2f) * 4.5f;
            float y = Mathf.PingPong(Time.time * 1.2f, 1.5f) + 1.5f;
            targetPos += new Vector3(x, y, 0);

            if (gun != null)
            {
                gun.patternMode = PatternEmitter.PatternType.Fan;
                gun.bulletsPerRing = p1Bullets;
                gun.fireRate = p1FireRate;
                gun.angleSpread = 180f;
                gun.rotationSpeed = 0f;
            }
        }
        else if (currentPhase == 2)
        {
            // Slow spiral movement
            float x = Mathf.Sin(Time.time * 1.5f) * 3.5f;
            float y = 3f;
            targetPos += new Vector3(x, y, 0);

            if (gun != null)
            {
                gun.patternMode = PatternEmitter.PatternType.Spiral;
                gun.bulletsPerRing = p2Bullets;
                gun.fireRate = p2FireRate;
                gun.rotationSpeed = p2RotateSpeed;
                gun.angleSpread = 360f;
            }
        }
        else if (currentPhase == 3)
        {
            // Oscillate slightly horizontally
            Vector3 pos = transform.position;
            pos.x = startPos.x + Mathf.Sin(Time.time * 1.5f) * 2f;
            transform.position = new Vector3(Mathf.Clamp(pos.x, minX, maxX), pos.y, 0);

            // Spiral bloom but slower and more fair
            gun.patternMode = PatternEmitter.PatternType.Spiral;
            gun.bulletsPerRing = 12;        // less bullets
            gun.fireRate = 0.12f;           // slightly slower
            gun.rotationSpeed = 200f;       // slower rotation
            gun.bulletSpeed = 4.5f;         // slower bullets
            gun.bulletAcceleration = 1f;    // gentle acceleration
            gun.angleSpread = 360f;
        }

        else if (currentPhase == 4)
        {
            // Wavy fan burst
            phase4Time += Time.deltaTime;
            float x = Mathf.Sin(phase4Time * p4Frequency) * p4Amplitude;
            float y = 2.5f;
            targetPos += new Vector3(x, y, 0);

            if (gun != null)
            {
                gun.patternMode = PatternEmitter.PatternType.Fan;
                gun.bulletsPerRing = p4Bullets;
                gun.angleSpread = 90f;
                gun.fireRate = p4FireRate;
                gun.rotationSpeed = 0f;
            }
        }
        else if (currentPhase == 5)
        {
            // Spiral + Circle combo
            targetPos += new Vector3(0, 3f, 0);

            if (gun != null)
            {
                gun.patternMode = PatternEmitter.PatternType.Spiral;
                gun.bulletsPerRing = p5Bullets;
                gun.fireRate = p5FireRate;
                gun.rotationSpeed = p5RotationSpeed;
                gun.angleSpread = 360f;
            }
        }

        // Smoothly move boss
        transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * 3f);
    }

    public override void TakeDamage(int damage)
    {
        currentHealth -= damage;
        float hpPercent = (float)currentHealth / maxHealth;

        int previousPhase = currentPhase;

        // Phase transitions based on HP
        if (hpPercent <= 0.8f && currentPhase < 2) currentPhase = 2;
        else if (hpPercent <= 0.6f && currentPhase < 3) currentPhase = 3;
        else if (hpPercent <= 0.45f && currentPhase < 4) currentPhase = 4;
        else if (hpPercent <= 0.25f && currentPhase < 5) currentPhase = 5;

        // Only clear bullets if phase actually changed
        if (currentPhase != previousPhase)
        {
            if (EnemyPooler.Instance != null) EnemyPooler.Instance.DeactivateAllBullets();
        }

        if (healthBar != null) healthBar.value = currentHealth;
        if (currentHealth <= 0) Die();
    }

}
