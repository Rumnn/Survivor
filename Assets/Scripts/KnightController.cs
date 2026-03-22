using UnityEngine;

/// <summary>
/// KnightController: Điều khiển Kị sĩ, di chuyển, tấn công tự động, và hệ thống máu
/// </summary>
public class KnightController : MonoBehaviour
{
    [Header("Movement")]
    public float baseSpeed = 5f;
    private Vector2 moveInput = Vector2.zero;
    private Rigidbody2D rb;

    [Header("Combat")]
    public GameObject projectilePrefab;
    public Transform shootPoint; // Vị trí bắn (ví dụ: ở trước Kị sĩ)
    public float baseFireRate = 1.5f; // Bắn mỗi 1.5 giây
    private float fireRateTimer = 0f;

    [Header("Health")]
    public int maxHealth = 100;
    public int currentHealth;
    private bool isDead = false;

    [Header("Enemy Detection")]
    public float detectionRange = 15f;
    private EnemyController nearestEnemy = null;

    [Header("References")]
    private GameManager gameManager;
    private SpriteRenderer spriteRenderer;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        gameManager = GameManager.Instance;
        
        if (shootPoint == null)
        {
            // Nếu không có shootPoint, tạo một position ở phía trước Kị sĩ
            shootPoint = transform;
        }

        currentHealth = maxHealth;
    }

    private void Update()
    {
        if (GameManager.Instance.isGameOver || GameManager.Instance.isUpgrading)
            return;

        HandleInput();
        HandleAttack();
    }

    private void FixedUpdate()
    {
        if (GameManager.Instance.isGameOver || GameManager.Instance.isUpgrading)
            return;

        MoveKnight();
    }

    private void HandleInput()
    {
        // WASD hoặc Arrow Keys
        moveInput.x = Input.GetAxis("Horizontal");
        moveInput.y = Input.GetAxis("Vertical");

        // Normalize để khi di chuyển chéo, tốc độ không tăng
        if (moveInput.magnitude > 1f)
            moveInput = moveInput.normalized;

        // Xoay sprite nếu di chuyển sang bên trái
        if (moveInput.x < 0 && spriteRenderer != null)
            spriteRenderer.flipX = true;
        else if (moveInput.x > 0 && spriteRenderer != null)
            spriteRenderer.flipX = false;
    }

    private void MoveKnight()
    {
        float currentSpeed = baseSpeed * gameManager.playerSpeedBoost;
        rb.linearVelocity = moveInput * currentSpeed;
    }

    private void HandleAttack()
    {
        fireRateTimer -= Time.deltaTime;

        if (fireRateTimer <= 0f)
        {
            // Tìm kẻ địch gần nhất
            nearestEnemy = FindNearestEnemy();

            if (nearestEnemy != null && !nearestEnemy.isDead)
            {
                Shoot(nearestEnemy.transform);
                fireRateTimer = baseFireRate / gameManager.fireRateBoost;
            }
        }
    }

    private EnemyController FindNearestEnemy()
    {
        EnemyController[] allEnemies = FindObjectsOfType<EnemyController>();
        EnemyController nearest = null;
        float shortestDistance = Mathf.Infinity;

        foreach (EnemyController enemy in allEnemies)
        {
            if (enemy.isDead)
                continue;

            float distance = Vector2.Distance(transform.position, enemy.transform.position);
            if (distance < detectionRange && distance < shortestDistance)
            {
                shortestDistance = distance;
                nearest = enemy;
            }
        }

        return nearest;
    }

    private void Shoot(Transform target)
    {
        if (projectilePrefab == null)
        {
            Debug.LogWarning("Projectile prefab not assigned!");
            return;
        }

        Vector2 direction = (target.position - shootPoint.position).normalized;
        GameObject projectileObj = Instantiate(projectilePrefab, shootPoint.position, Quaternion.identity);
        Projectile projectile = projectileObj.GetComponent<Projectile>();

        if (projectile != null)
        {
            projectile.Initialize(direction, gameManager.projectileDamageBoost);
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        currentHealth -= damage;
        Debug.Log($"Knight took {damage} damage. Health: {currentHealth}/{maxHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        isDead = true;
        gameManager.GameOver();
        gameObject.SetActive(false);
    }

    public float GetHealthPercentage()
    {
        return (float)currentHealth / maxHealth;
    }

    public int GetCurrentHealth()
    {
        return currentHealth;
    }

    public int GetMaxHealth()
    {
        return maxHealth;
    }
}
