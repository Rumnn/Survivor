using UnityEngine;

/// <summary>
/// Projectile: Đạn của Kị sĩ, di chuyển và xử lý va chạm với kẻ địch
/// </summary>
public class Projectile : MonoBehaviour
{
    [Header("Movement")]
    public float baseSpeed = 15f;
    private Vector2 direction = Vector2.right;
    private Rigidbody2D rb;

    [Header("Combat")]
    public int baseDamage = 15;
    private float damageMultiplier = 1f;

    [Header("Lifetime")]
    public float maxLifetime = 5f;
    private float lifetime = 0f;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        lifetime = 0f;

        // Xoay sprite hướng theo phương bắn
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }

    private void Update()
    {
        lifetime += Time.deltaTime;
        if (lifetime > maxLifetime)
        {
            Destroy(gameObject);
        }
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = direction * baseSpeed;
    }

    public void Initialize(Vector2 shootDirection, float dmgMultiplier = 1f)
    {
        direction = shootDirection.normalized;
        damageMultiplier = dmgMultiplier;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        EnemyController enemy = collision.GetComponent<EnemyController>();
        
        if (enemy != null && !enemy.isDead)
        {
            int finalDamage = (int)(baseDamage * damageMultiplier);
            enemy.TakeDamage(finalDamage);
            
            // Đạn biến mất sau khi trúng kẻ địch
            Destroy(gameObject);
        }
    }
}
