using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// EnemySpawner: Quản lý việc spawn kẻ địch quanh Kị sĩ, tăng dần theo thời gian
/// </summary>
public class EnemySpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject enemyPrefab;
    public int baseSpawnCount = 1;
    public float baseSpawnInterval = 2f; // Spawn mỗi 2 giây
    private float spawnTimer = 0f;

    [Header("Spawn Position")]
    public float spawnDistance = 15f; // Khoảng cách từ Kị sĩ để spawn kẻ địch
    public float spawnRadiusVariation = 3f;

    [Header("References")]
    private KnightController knight;
    private GameManager gameManager;
    private List<EnemyController> activeEnemies = new List<EnemyController>();

    [Header("Max Enemies")]
    public int maxEnemiesOnScreen = 100;

    private void Start()
    {
        knight = FindObjectOfType<KnightController>();
        gameManager = GameManager.Instance;
        spawnTimer = baseSpawnInterval;
    }

    private void Update()
    {
        if (gameManager.isGameOver || gameManager.isUpgrading || knight == null || !knight.gameObject.activeSelf)
            return;

        spawnTimer -= Time.deltaTime;

        if (spawnTimer <= 0f)
        {
            SpawnEnemies();
            spawnTimer = baseSpawnInterval;
        }

        // Dọn sạch các kẻ địch đã chết khỏi list
        activeEnemies.RemoveAll(e => e == null || e.isDead);
    }

    private void SpawnEnemies()
    {
        if (enemyPrefab == null)
        {
            Debug.LogWarning("Enemy prefab not assigned to EnemySpawner!");
            return;
        }

        // Tính số lượng kẻ địch cần spawn dựa trên multiplier
        int spawnCount = (int)(baseSpawnCount * gameManager.enemySpawnMultiplier);

        // Giới hạn số lượng kẻ địch trên màn hình
        int enemiesToSpawn = Mathf.Min(spawnCount, maxEnemiesOnScreen - activeEnemies.Count);

        for (int i = 0; i < enemiesToSpawn; i++)
        {
            SpawnSingleEnemy();
        }
    }

    private void SpawnSingleEnemy()
    {
        if (knight == null || !knight.gameObject.activeSelf)
            return;

        // Chọn một góc ngẫu nhiên quanh Kị sĩ
        float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        float distance = spawnDistance + Random.Range(-spawnRadiusVariation, spawnRadiusVariation);

        Vector3 spawnPos = knight.transform.position + new Vector3(
            Mathf.Cos(angle) * distance,
            Mathf.Sin(angle) * distance,
            0f
        );

        // Instantiate kẻ địch
        GameObject enemyObj = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
        EnemyController enemy = enemyObj.GetComponent<EnemyController>();

        if (enemy != null)
        {
            activeEnemies.Add(enemy);
        }
    }

    public int GetActiveEnemyCount()
    {
        return activeEnemies.Count;
    }
}
