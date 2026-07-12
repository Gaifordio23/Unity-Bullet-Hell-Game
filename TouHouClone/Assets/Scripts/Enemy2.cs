using UnityEngine;

public class Enemy2 : Enemy
{
    [Header("Phase 1: Orbiting Orbs")]
    public float orbitRadius = 4f;
    public float orbitSpeed = 1.5f;
    public float p1FireRate = 0.8f;
    public int p1Bullets = 8;

    [Header("Phase 2: Double Wave")]
    public float waveMoveSpeed = 1.5f;
    public float p2FireRate = 0.4f;
    public int p2Bullets = 6;
    public float p2Spread = 120f;

    [Header("Phase 3: Spiral Barrage")]
    public float spiralSpeed = 100f;
    public float p3FireRate = 0.15f;
    public int p3Bullets = 16;

    [Header("Phase 4: Cross Pattern")]
    public float crossMoveSpeed = 1.2f;
    public float p4FireRate = 0.25f;
    public int p4Bullets = 4;

    [Header("Phase 5: Full Screen Cascade")]
    public float cascadeSpeed = 80f;
    public float p5FireRate = 0.12f;
    public int p5Bullets = 24;
    public float p5Spread = 360f; // Full circle!

    private float phaseTimer;
    private bool danceActive = false;
    private float danceTimer;
    private Vector3 danceStartPos;
    private int lastPhase = 0;

    protected override void Start()
    {
        base.Start();

        // Increase max health so phases are visible
        maxHealth = 500;
        currentHealth = maxHealth;
        if (healthBar != null) healthBar.maxValue = maxHealth;
        if (healthBar != null) healthBar.value = currentHealth;

        // Ensure gun is rotated correctly
        if (gun != null)
        {
            gun.transform.rotation = Quaternion.Euler(0, 0, 180f);
        }
    }

    protected override void Update()
    {
        // Dance logic: move to center at start of phase
        if (danceActive)
        {
            danceTimer += Time.deltaTime;
            float danceDuration = 0.5f;
            float t = danceTimer / danceDuration;

            Vector3 targetCenter = new Vector3(-4.5f, 3f, 0);
            float wobble = Mathf.Sin(danceTimer * 10f) * 0.5f;
            transform.position = Vector3.Lerp(danceStartPos, targetCenter, t) + new Vector3(wobble, 0, 0);

            if (danceTimer >= danceDuration)
            {
                danceActive = false;
                danceTimer = 0f;
                GetComponent<SpriteRenderer>().color = Color.white;
            }
            return;
        }

        // Reset phase timer on phase change
        if (currentPhase != lastPhase)
        {
            phaseTimer = 0f;
            lastPhase = currentPhase;
        }
        phaseTimer += Time.deltaTime;

        switch (currentPhase)
        {
            case 1: // Orbiting Orbs
                {
                    // Circular orbit that stays within screen bounds
                    float x = Mathf.Clamp(
                        startPos.x + Mathf.Cos(phaseTimer * orbitSpeed) * orbitRadius,
                        minX + 1f, maxX - 1f
                    );
                    float y = Mathf.Clamp(
                        startPos.y + Mathf.Sin(phaseTimer * orbitSpeed) * (orbitRadius * 0.6f),
                        1f, maxY - 1f
                    );
                    transform.position = new Vector3(x, y, 0);

                    if (gun != null)
                    {
                        gun.patternMode = PatternEmitter.PatternType.Circle;
                        gun.bulletsPerRing = p1Bullets;
                        gun.fireRate = p1FireRate;
                        gun.rotationSpeed = 20f;
                        gun.bulletSpeed = 4f;
                    }
                }
                break;

            case 2: // Double Wave (NO TRACKING!)
                {
                    // Simple horizontal movement
                    float x = startPos.x + Mathf.Sin(phaseTimer * waveMoveSpeed) * 3f;
                    float y = Mathf.Clamp(startPos.y + Mathf.Cos(phaseTimer * 0.8f) * 1f, 1.5f, maxY - 1f);

                    transform.position = new Vector3(
                        Mathf.Clamp(x, minX + 1f, maxX - 1f),
                        y,
                        0
                    );

                    if (gun != null)
                    {
                        gun.patternMode = PatternEmitter.PatternType.Fan;
                        gun.bulletsPerRing = p2Bullets;
                        gun.fireRate = p2FireRate;
                        gun.angleSpread = p2Spread;
                        gun.rotationSpeed = 0f;
                        gun.bulletSpeed = 5f;
                        gun.fineTuneOffset = Mathf.Sin(phaseTimer * 2f) * 15f; // Gentle sway
                    }
                }
                break;

            case 3: // Spiral Barrage
                {
                    // Stay near center
                    Vector3 targetPos = new Vector3(-4.5f, 3f, 0);
                    transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * 2f);

                    if (gun != null)
                    {
                        gun.patternMode = PatternEmitter.PatternType.Spiral;
                        gun.bulletsPerRing = p3Bullets;
                        gun.fireRate = p3FireRate;
                        gun.rotationSpeed = spiralSpeed;
                        gun.bulletSpeed = 5f;
                        gun.angleSpread = 360f;
                    }
                }
                break;

            case 4: // Cross Pattern
                {
                    // Move in an X pattern across screen
                    float time = phaseTimer * crossMoveSpeed;
                    float x = Mathf.PingPong(time, 5f) - 2.5f + startPos.x;
                    float y = Mathf.PingPong(time + 1.5f, 3f) + 1.5f;

                    transform.position = new Vector3(
                        Mathf.Clamp(x, minX + 1f, maxX - 1f),
                        Mathf.Clamp(y, 1.5f, maxY - 1f),
                        0
                    );

                    if (gun != null)
                    {
                        gun.patternMode = PatternEmitter.PatternType.Spread;
                        gun.bulletsPerRing = p4Bullets;
                        gun.fireRate = p4FireRate;
                        gun.angleSpread = 360f;
                        gun.rotationSpeed = 45f;
                        gun.bulletSpeed = 4.5f;

                        // Fire in cross pattern (0°, 90°, 180°, 270°)
                        gun.fineTuneOffset = (Mathf.Floor(phaseTimer * 2f) % 4) * 90f;
                    }
                }
                break;

            case 5: // Full Screen Cascade (FAIR PATTERN!)
                {
                    // Stay at center for final phase
                    Vector3 centerPos = new Vector3(-4.5f, 3f, 0);
                    transform.position = Vector3.Lerp(transform.position, centerPos, Time.deltaTime * 3f);

                    if (gun != null)
                    {
                        // ALTERNATE between two patterns for full coverage:

                        // Pattern A: Full circle (covers all directions)
                        if (Mathf.Floor(phaseTimer * 1.5f) % 2 == 0)
                        {
                            gun.patternMode = PatternEmitter.PatternType.Circle;
                            gun.bulletsPerRing = p5Bullets;
                            gun.fireRate = p5FireRate * 1.5f; // Slower for circles
                            gun.rotationSpeed = cascadeSpeed;
                            gun.bulletSpeed = 4f;
                            gun.angleSpread = 360f;
                        }
                        // Pattern B: Wide fan (covers front arc)
                        else
                        {
                            gun.patternMode = PatternEmitter.PatternType.Fan;
                            gun.bulletsPerRing = p5Bullets / 2;
                            gun.fireRate = p5FireRate;
                            gun.angleSpread = 180f; // Front half only
                            gun.rotationSpeed = -cascadeSpeed * 0.7f;
                            gun.bulletSpeed = 5f;
                            gun.fineTuneOffset = Mathf.Sin(phaseTimer * 3f) * 30f; // Sway left/right
                        }

                        // Flash effect for intensity
                        if (Mathf.Floor(phaseTimer * 4f) % 2 == 0)
                        {
                            GetComponent<SpriteRenderer>().color = Color.Lerp(Color.white, Color.yellow, 0.4f);
                        }
                        else
                        {
                            GetComponent<SpriteRenderer>().color = Color.white;
                        }
                    }
                }
                break;
        }
    }

    public override void TakeDamage(int damage)
    {
        currentHealth -= damage;
        float hpPercent = (float)currentHealth / maxHealth;

        // Phase transitions with dance
        if (hpPercent <= 0.8f && currentPhase < 2)
        {
            TransitionToPhase(2);
        }
        else if (hpPercent <= 0.6f && currentPhase < 3)
        {
            TransitionToPhase(3);
        }
        else if (hpPercent <= 0.4f && currentPhase < 4)
        {
            TransitionToPhase(4);
        }
        else if (hpPercent <= 0.2f && currentPhase < 5)
        {
            TransitionToPhase(5);
        }

        if (healthBar != null) healthBar.value = currentHealth;
        if (currentHealth <= 0) Die();
    }

    private void TransitionToPhase(int newPhase)
    {
        if (EnemyPooler.Instance != null)
            EnemyPooler.Instance.DeactivateAllBullets();

        currentPhase = newPhase;
        StartDance();
    }

    private void StartDance()
    {
        danceActive = true;
        danceTimer = 0f;
        danceStartPos = transform.position;
        GetComponent<SpriteRenderer>().color = Color.cyan;
    }
}