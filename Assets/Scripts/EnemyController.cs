using UnityEngine;

/// <summary>
/// EnemyController: Quản lý kẻ địch, di chuyển về phía Kị sĩ, nhận sát thương, rơi XP
/// </summary>
public class EnemyController : MonoBehaviour
{
    [Header("Movement")]
    public float baseSpeed = 2f;
    private Rigidbody2D rb;

    [Header("Health")]
    public int maxHealth = 1;
    public int currentHealth;
    public bool isDead = false;

    [Header("Combat")]
    public int damageToPlayer = 10;
    public float attackCooldown = 1f;
    private float attackTimer = 0f;

    [Header("Drop")]
    public GameObject xpOrbPrefab;
    public int xpReward = 10;

    [Header("References")]
    private KnightController knight;
    private GameManager gameManager;
    private SpriteRenderer spriteRenderer;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        knight = FindObjectOfType<KnightController>();
        gameManager = GameManager.Instance;

        currentHealth = maxHealth;
        isDead = false;
        attackTimer = attackCooldown;
    }

    private void Update()
    {
        if (isDead || gameManager.isGameOver)
            return;

        attackTimer -= Time.deltaTime;
    }

    private void FixedUpdate()
    {
        if (isDead || gameManager.isGameOver)
            return;

        MoveTowardKnight();
    }

    private void MoveTowardKnight()
    {
        if (knight == null || knight.gameObject.activeSelf == false)
            return;

        Vector2 direction = (knight.transform.position - transform.position).normalized;
        float currentSpeed = baseSpeed * gameManager.enemySpeedMultiplier;
        rb.linearVelocity = direction * currentSpeed;

        // Xoay sprite nếu di chuyển sang bên trái
        if (direction.x < 0 && spriteRenderer != null)
            spriteRenderer.flipX = true;
        else if (direction.x > 0 && spriteRenderer != null)
            spriteRenderer.flipX = false;
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (isDead)
            return;

        if (collision.CompareTag("Player"))
        {
            if (attackTimer <= 0f)
            {
                KnightController playerController = collision.GetComponent<KnightController>();
                if (playerController != null)
                {
                    playerController.TakeDamage(damageToPlayer);
                    attackTimer = attackCooldown;
                }
            }
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        isDead = true;
        
        // Rơi XP Orb
        DropXPOrb();

        // Thêm XP vào GameManager
        if (gameManager != null)
        {
            gameManager.AddXP(xpReward);
        }

        // Xóa kẻ địch khỏi scene
        Destroy(gameObject);
    }

    private void DropXPOrb()
    {
        if (xpOrbPrefab == null)
            return;

        // Rơi tại vị trí hiện tại
        GameObject orbObj = Instantiate(xpOrbPrefab, transform.position, Quaternion.identity);
        XPOrb orb = orbObj.GetComponent<XPOrb>();
        
        if (orb != null)
        {
            orb.xpValue = xpReward;
        }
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
