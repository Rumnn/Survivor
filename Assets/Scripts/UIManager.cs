using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// UIManager: Quản lý toàn bộ UI game (HP bar, XP bar, Level, Score, Upgrade Menu, Game Over Screen)
/// </summary>
public class UIManager : MonoBehaviour
{
    [Header("HP & XP Bars")]
    public Image healthBar;
    public Image xpBar;
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI xpText;

    [Header("Level & Score")]
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI enemyCountText;

    [Header("Upgrade Menu")]
    public GameObject upgradeMenuPanel;
    public Button[] upgradeButtons = new Button[3];
    public TextMeshProUGUI[] upgradeDescriptions = new TextMeshProUGUI[3];

    [Header("Game Over Screen")]
    public GameObject gameOverPanel;
    public TextMeshProUGUI gameOverTimeText;
    public TextMeshProUGUI gameOverLevelText;
    public Button restartButton;

    private GameManager gameManager;
    private KnightController knight;
    private EnemySpawner enemySpawner;

    private void Start()
    {
        gameManager = GameManager.Instance;
        knight = FindObjectOfType<KnightController>();
        enemySpawner = FindObjectOfType<EnemySpawner>();

        // Setup upgrade buttons
        for (int i = 0; i < upgradeButtons.Length; i++)
        {
            int index = i; // Local copy để tránh closure issue
            upgradeButtons[i].onClick.AddListener(() => OnUpgradeButtonClicked(index));
        }

        // Setup restart button
        restartButton.onClick.AddListener(() => gameManager.RestartGame());

        // Hide menus
        if (upgradeMenuPanel != null)
            upgradeMenuPanel.SetActive(false);
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    public void UpdateUI()
    {
        if (gameManager == null || knight == null)
            return;

        // Update HP Bar
        if (healthBar != null)
        {
            healthBar.fillAmount = knight.GetHealthPercentage();
        }
        if (healthText != null)
        {
            healthText.text = $"HP: {knight.GetCurrentHealth()}/{knight.GetMaxHealth()}";
        }

        // Update XP Bar
        if (xpBar != null)
        {
            float xpPercentage = (float)gameManager.totalXP / gameManager.maxXP;
            xpBar.fillAmount = xpPercentage;
        }
        if (xpText != null)
        {
            xpText.text = $"XP: {gameManager.totalXP}/{gameManager.maxXP}";
        }

        // Update Level
        if (levelText != null)
        {
            levelText.text = $"Level: {gameManager.currentLevel}";
        }

        // Update Score (Survival Time)
        if (scoreText != null)
        {
            scoreText.text = $"Time: {gameManager.GetFormattedTime()}";
        }

        // Update Enemy Count
        if (enemyCountText != null && enemySpawner != null)
        {
            enemyCountText.text = $"Enemies: {enemySpawner.GetActiveEnemyCount()}";
        }
    }

    public void ShowUpgradeMenu()
    {
        if (upgradeMenuPanel == null)
            return;

        upgradeMenuPanel.SetActive(true);
        UpdateUpgradeDescriptions();
    }

    public void HideUpgradeMenu()
    {
        if (upgradeMenuPanel == null)
            return;

        upgradeMenuPanel.SetActive(false);
    }

    private void UpdateUpgradeDescriptions()
    {
        if (upgradeDescriptions == null || upgradeDescriptions.Length < 3)
            return;

        upgradeDescriptions[0].text = $"<b>Movement Speed</b>\nCurrent: {gameManager.playerSpeedBoost:F2}x\n→ Next: {gameManager.playerSpeedBoost * 1.2f:F2}x";
        upgradeDescriptions[1].text = $"<b>Projectile Damage</b>\nCurrent: {gameManager.projectileDamageBoost:F2}x\n→ Next: {gameManager.projectileDamageBoost * 1.3f:F2}x";
        upgradeDescriptions[2].text = $"<b>Fire Rate</b>\nCurrent: {gameManager.fireRateBoost:F2}x\n→ Next: {gameManager.fireRateBoost * 1.15f:F2}x";
    }

    private void OnUpgradeButtonClicked(int upgradeIndex)
    {
        gameManager.ApplyUpgrade(upgradeIndex);
    }

    public void ShowGameOverMenu()
    {
        if (gameOverPanel == null)
            return;

        gameOverPanel.SetActive(true);

        if (gameOverTimeText != null)
        {
            gameOverTimeText.text = $"Survival Time: {gameManager.GetFormattedTime()}";
        }
        if (gameOverLevelText != null)
        {
            gameOverLevelText.text = $"Level Reached: {gameManager.currentLevel}";
        }
    }

    public void HideGameOverMenu()
    {
        if (gameOverPanel == null)
            return;

        gameOverPanel.SetActive(false);
    }
}
