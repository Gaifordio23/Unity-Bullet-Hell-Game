using UnityEngine;
using UnityEngine.UI;

public class Enemy5 : Enemy
{
    [Header("Phase 2 & 3 Calibrated Values")]
    public float p2FireRate = 0.15f;
    public int p2Bullets = 8;
    public float p2FocusSpread = 180f;

    public float p3FireRate = 0.25f;
    public int p3BurstSize = 25;
    public float p3InitialSpeed = 0.2f;
    public float p3SnapAcceleration = 3f;

    [Header("Phase 4: Void Cracks")]
    public float p4FireRate = 0.1f;
    public int p4Bullets = 6;

    [Header("Phase 5: Custom Singularity")]
    public float p5HeartbeatRate = 0.6f;
    public int p5RingBullets = 18;
    public float p5RingSpeed = 3.5f;
    public float p5RingSpread = 360f;
    public int p5NeedleCount = 5;
    public float p5NeedleSpeed = 0.5f;
    public float p5NeedleSnap = 18f;
    public float p5NeedleAccuracy = 0.15f;

    private float p5Timer;
    private int lastPhase = 0;

    public override void TakeDamage(int damage)
    {
        currentHealth -= damage;
        float healthPercent = (float)currentHealth / maxHealth;

        // DYNAMIC PHASE TRIGGERS
        if (healthPercent <= 0.20f && currentPhase < 5) currentPhase = 5;
        else if (healthPercent <= 0.40f && currentPhase < 4) currentPhase = 4;
        else if (healthPercent <= 0.60f && currentPhase < 3) currentPhase = 3;
        else if (healthPercent <= 0.80f && currentPhase < 2) currentPhase = 2;

        if (healthBar != null) healthBar.value = currentHealth;
        if (currentHealth <= 0) Die();
    }

    protected override void Update()
    {
        // Smooth figure-8 movement restricted above y=2
        float xPos = Mathf.Sin(Time.time * 1.5f) * 4f;
        float yPos = Mathf.PingPong(Time.time * 0.6f, 1.2f) + 3.0f;
        transform.position = Vector3.Lerp(transform.position, startPos + new Vector3(xPos, yPos - startPos.y, 0), Time.deltaTime * 3f);

        if (gun == null) return;

        // Reset on phase change
        if (currentPhase != lastPhase)
        {
            if (EnemyPooler.Instance != null) EnemyPooler.Instance.DeactivateAllBullets();
            gun.ResetRotation();
            gun.bulletAcceleration = 0f;
            lastPhase = currentPhase;
        }

        // --- PHASE LOGIC ---
        switch (currentPhase)
        {
            case 1: // PHASE 1: THE SERPENT
                GetComponent<SpriteRenderer>().color = Color.cyan;
                gun.fireRate = 0.12f;
                gun.bulletsPerRing = 4;
                gun.bulletSpeed = 8.5f;
                gun.angleSpread = 30f;
                gun.fineTuneOffset = Mathf.Sin(Time.time * 6f) * 95f;
                gun.rotationSpeed = 0f;
                break;

            case 2: // PHASE 2: CALIBRATED
                GetComponent<SpriteRenderer>().color = Color.magenta;
                gun.fireRate = p2FireRate;
                gun.bulletsPerRing = p2Bullets;
                gun.bulletSpeed = 6f; // slightly slower than original
                gun.rotationSpeed = 0f;
                gun.angleSpread = p2FocusSpread;
                gun.fineTuneOffset = Mathf.PingPong(Time.time * 25f, 40f) - 20f;
                break;

            case 3: // PHASE 3: SNAP SPIRAL
                GetComponent<SpriteRenderer>().color = (Time.frameCount % 4 == 0) ? Color.red : Color.white;
                gun.fireRate = p3FireRate;
                gun.bulletsPerRing = p3BurstSize;
                gun.bulletSpeed = 0.15f; // slower bullets for dodging
                gun.bulletAcceleration = p3SnapAcceleration;
                gun.rotationSpeed = 1500f;
                gun.angleSpread = 360f;
                gun.fineTuneOffset = 0f;
                break;

            case 4: // PHASE 4: VOID CRACKS
                GetComponent<SpriteRenderer>().color = Color.yellow;
                gun.fireRate = p4FireRate;
                gun.bulletsPerRing = p4Bullets;
                gun.bulletSpeed = 8f; // slightly reduced for fairness
                gun.rotationSpeed = 0f;
                gun.angleSpread = 200f + (Mathf.Sin(Time.time * 4f) * 120f);
                break;

            case 5: // PHASE 5: CUSTOM SINGULARITY
                float pulse = Mathf.PingPong(Time.time * 3f, 1f);
                GetComponent<SpriteRenderer>().color = Color.Lerp(Color.black, Color.red, pulse);

                p5Timer += Time.deltaTime;
                if (p5Timer >= p5HeartbeatRate)
                {
                    // THE RING
                    gun.bulletsPerRing = p5RingBullets;
                    gun.bulletSpeed = p5RingSpeed;
                    gun.bulletAcceleration = 0f;
                    gun.angleSpread = p5RingSpread;
                    gun.rotationSpeed = 25f;
                    gun.ForceFire();

                    // THE NEEDLES
                    for (int i = 0; i < p5NeedleCount; i++)
                    {
                        GameObject bul = EnemyPooler.Instance.GetBullet();
                        if (bul != null)
                        {
                            bul.transform.position = transform.position;
                            Bullet b = bul.GetComponent<Bullet>();
                            bul.GetComponent<SpriteRenderer>().color = Color.cyan;

                            float offsetX = Random.Range(-p5NeedleAccuracy, p5NeedleAccuracy);
                            b.direction = (Vector2.down + new Vector2(offsetX, 0)).normalized;

                            b.speed = p5NeedleSpeed;
                            b.acceleration = p5NeedleSnap;
                            b.isEnemyBullet = true;
                        }
                    }

                    p5Timer = 0f;
                }

                gun.fireRate = 999f; // prevent auto-firing outside heartbeat
                break;
        }
    }
}
