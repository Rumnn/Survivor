using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// GameManager: Quản lý trạng thái game, thời gian sống, độ khó, nâng cấp, và Game Over
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game State")]
    public float survivalTime = 0f;
    public int currentLevel = 1;
    public int totalXP = 0;
    public int maxXP = 100;
    public bool isGameOver = false;
    public bool isUpgrading = false;

    [Header("Difficulty Settings")]
    public float difficultyScaleTime = 60f; // Mỗi 60 giây tăng độ khó
    public float enemySpeedMultiplier = 1f; // Bắt đầu là 1.0
    public float enemySpawnMultiplier = 1f;
    private float difficultyTimer = 0f;
    private float difficultyIncreasePercentage = 0.2f; // Tăng 20%

    [Header("Upgrades")]
    public float playerSpeedBoost = 1f; // 1.0 = 100% tốc độ gốc
    public float projectileDamageBoost = 1f; // 1.0 = 100% sát thương gốc
    public float fireRateBoost = 1f; // 1.0 = 100% tốc độ bắn gốc

    [Header("References")]
    public UIManager uiManager;
    public EnemySpawner enemySpawner;
    public KnightController knight;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        survivalTime = 0f;
        currentLevel = 1;
        totalXP = 0;
        isGameOver = false;
        isUpgrading = false;
        difficultyTimer = 0f;
        enemySpeedMultiplier = 1f;
        enemySpawnMultiplier = 1f;

        if (uiManager == null)
            uiManager = FindObjectOfType<UIManager>();
        if (enemySpawner == null)
            enemySpawner = FindObjectOfType<EnemySpawner>();
        if (knight == null)
            knight = FindObjectOfType<KnightController>();

        uiManager?.UpdateUI();
    }

    private void Update()
    {
        if (isGameOver || isUpgrading)
            return;

        // Tăng thời gian sống
        survivalTime += Time.deltaTime;

        // Cập nhật độ khó
        UpdateDifficulty();

        // Cập nhật UI
        uiManager?.UpdateUI();
    }

    private void UpdateDifficulty()
    {
        difficultyTimer += Time.deltaTime;

        if (difficultyTimer >= difficultyScaleTime)
        {
            difficultyTimer = 0f;

            // Tăng tốc độ kẻ địch thêm 20%
            enemySpeedMultiplier *= (1f + difficultyIncreasePercentage);

            // Tăng số lượng spawn thêm 20%
            enemySpawnMultiplier *= (1f + difficultyIncreasePercentage);

            Debug.Log($"Difficulty Increased! Speed: {enemySpeedMultiplier:F2}x, Spawn: {enemySpawnMultiplier:F2}x");
        }
    }

    public void AddXP(int amount)
    {
        if (isGameOver || isUpgrading)
            return;

        totalXP += amount;

        if (totalXP >= maxXP)
        {
            LevelUp();
        }
    }

    private void LevelUp()
    {
        currentLevel++;
        totalXP = 0; // Reset XP bar
        isUpgrading = true;

        // Tạo dừng thời gian (không spawn kẻ địch mới)
        Time.timeScale = 0f;

        // Hiển thị menu nâng cấp
        uiManager?.ShowUpgradeMenu();
    }

    public void ApplyUpgrade(int upgradeIndex)
    {
        switch(upgradeIndex)
        {
            case 0: // Tăng tốc độ di chuyển
                playerSpeedBoost *= 1.2f;
                Debug.Log($"Movement Speed boosted to: {playerSpeedBoost:F2}x");
                break;
            case 1: // Tăng sát thương
                projectileDamageBoost *= 1.3f;
                Debug.Log($"Projectile Damage boosted to: {projectileDamageBoost:F2}x");
                break;
            case 2: // Tăng tốc độ bắn
                fireRateBoost *= 1.15f;
                Debug.Log($"Fire Rate boosted to: {fireRateBoost:F2}x");
                break;
        }

        // Tiếp tục game
        isUpgrading = false;
        Time.timeScale = 1f;
        uiManager?.HideUpgradeMenu();
        uiManager?.UpdateUI();
    }

    public void GameOver()
    {
        isGameOver = true;
        Time.timeScale = 0f;
        uiManager?.ShowGameOverMenu();
        Debug.Log($"Game Over! Survival Time: {survivalTime:F2}s, Level: {currentLevel}");
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }

    public string GetFormattedTime()
    {
        int minutes = (int)(survivalTime / 60f);
        int seconds = (int)(survivalTime % 60f);
        return $"{minutes:00}:{seconds:00}";
    }
}
