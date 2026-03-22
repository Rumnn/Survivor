using UnityEngine;

/// <summary>
/// XPOrb: Viên XP rơi từ kẻ địch, tự động hút về phía Kị sĩ khi gần
/// </summary>
public class XPOrb : MonoBehaviour
{
    [Header("XP")]
    public int xpValue = 10;

    [Header("Attraction")]
    public float attractionRange = 3f;
    public float attractionSpeed = 8f;
    private bool isAttracted = false;

    [Header("Physics")]
    private Rigidbody2D rb;

    private KnightController knight;
    private GameManager gameManager;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        knight = FindObjectOfType<KnightController>();
        gameManager = GameManager.Instance;

        // Cho viên XP một vận tốc ngẫu nhiên khi rơi xuống
        Vector2 randomVelocity = Random.insideUnitCircle * 2f;
        rb.linearVelocity = randomVelocity;
    }

    private void Update()
    {
        if (knight == null || !knight.gameObject.activeSelf)
            return;

        float distanceToKnight = Vector2.Distance(transform.position, knight.transform.position);

        // Nếu trong phạm vi hút, đổi trạng thái và hút về phía Kị sĩ
        if (distanceToKnight < attractionRange)
        {
            isAttracted = true;
        }

        if (isAttracted)
        {
            AttractionUpdate();
        }
    }

    private void AttractionUpdate()
    {
        Vector2 directionToKnight = (knight.transform.position - transform.position).normalized;
        rb.linearVelocity = directionToKnight * attractionSpeed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Thu thập XP
            gameManager.AddXP(xpValue);
            Destroy(gameObject);
        }
    }
}
