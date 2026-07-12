using UnityEngine;

public class PatternEmitter : MonoBehaviour
{
    public enum PatternType { Circle, Fan, Single, Spread, Wall, Spiral }

    [Header("Pattern Type")]
    public PatternType patternMode = PatternType.Circle;

    [Header("Firing Stats")]
    public float fireRate = 1f;
    [HideInInspector] public float nextFireTime;

    [Header("Pattern Settings")]
    public int bulletsPerRing = 12;      // for Circle, Fan, Spread
    public float bulletSpeed = 4f;
    public float rotationSpeed = 0f;     // degrees per second for Circle/Spiral
    public float angleSpread = 90f;      // total spread for Fan/Spread
    public float bulletAcceleration = 0f;
    public float fineTuneOffset = 0f;    // for rotating patterns

    private float accumulatedRotation = 0f;

    public void ResetRotation() { accumulatedRotation = 0f; }

    void Update()
    {
        // Only rotate if rotationSpeed > 0
        accumulatedRotation += rotationSpeed * Time.deltaTime;

        if (Time.time >= nextFireTime)
        {
            FirePattern();
            nextFireTime = Time.time + fireRate;
        }
    }

    public void ForceFire()
    {
        FirePattern();
        nextFireTime = Time.time + fireRate;
    }

    void FirePattern()
    {
        switch (patternMode)
        {
            case PatternType.Circle:
                FireCircle();
                break;

            case PatternType.Fan:
                FireFan();
                break;

            case PatternType.Single:
                FireSingle();
                break;

            case PatternType.Spread:
                FireSpread();
                break;

            case PatternType.Wall:
                FireWall();
                break;

            case PatternType.Spiral:
                FireSpiral();
                break;
        }
    }

    #region Pattern Methods

    void FireCircle()
    {
        float startAngle = accumulatedRotation + fineTuneOffset;
        float step = 360f / bulletsPerRing;

        for (int i = 0; i < bulletsPerRing; i++)
        {
            FireBulletAtAngle(startAngle + i * step);
        }
    }

    void FireFan()
    {
        float startAngle = -angleSpread / 2f;
        float step = bulletsPerRing > 1 ? angleSpread / (bulletsPerRing - 1) : 0f;

        for (int i = 0; i < bulletsPerRing; i++)
        {
            float angle = startAngle + i * step + fineTuneOffset;
            FireBulletAtAngle(angle);
        }
    }

    void FireSingle()
    {
        FireBulletAtAngle(0f); // straight down
    }

    void FireSpread()
    {
        float startAngle = -angleSpread / 2f;
        float step = bulletsPerRing > 1 ? angleSpread / (bulletsPerRing - 1) : 0f;

        for (int i = 0; i < bulletsPerRing; i++)
        {
            float angle = startAngle + i * step + fineTuneOffset;
            FireBulletAtAngle(angle);
        }
    }

    void FireWall()
    {
        float spacing = 1f; // units between bullets
        float offsetStart = -(bulletsPerRing - 1) * spacing / 2f;

        for (int i = 0; i < bulletsPerRing; i++)
        {
            GameObject bul = EnemyPooler.Instance.GetBullet();
            if (bul != null)
            {
                bul.transform.position = transform.position + new Vector3(offsetStart + i * spacing, 0, 0);
                Bullet bScript = bul.GetComponent<Bullet>();
                if (bScript != null)
                {
                    bScript.direction = Vector2.down;
                    bScript.speed = bulletSpeed;
                    bScript.isEnemyBullet = true;
                    bScript.acceleration = bulletAcceleration;
                }
                bul.SetActive(true);
            }
        }
    }

    void FireSpiral()
    {
        float step = 360f / bulletsPerRing;

        for (int i = 0; i < bulletsPerRing; i++)
        {
            float angle = accumulatedRotation + i * step + fineTuneOffset;
            FireBulletAtAngle(angle);
        }
    }

    #endregion

    void FireBulletAtAngle(float angle)
    {
        Vector2 dir = Quaternion.Euler(0, 0, angle) * Vector2.down; // bullets always move down relative to world

        GameObject bul = EnemyPooler.Instance.GetBullet();
        if (bul != null)
        {
            bul.transform.position = transform.position;
            Bullet bScript = bul.GetComponent<Bullet>();
            if (bScript != null)
            {
                bScript.direction = dir;
                bScript.speed = bulletSpeed;
                bScript.isEnemyBullet = true;
                bScript.acceleration = bulletAcceleration;
            }
            bul.SetActive(true);
        }
    }
}