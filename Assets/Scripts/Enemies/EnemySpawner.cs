using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;

    [Header("Spawning")]
    [SerializeField] private float spawnDistance = 20f;
    [SerializeField] private ArenaBounds arenaBounds;
    [SerializeField] private int spawnPositionAttempts = 20;

    private float spawnInterval = 1f;
    private int maxEnemies = 50;

    private float healthMultiplier = 1f;
    private float moveSpeedMultiplier = 1f;
    private float damageMultiplier = 1f;

    private IReadOnlyList<EnemySpawnEntry> enemies;

    private float spawnTimer;
    private int aliveEnemies;

    private readonly HashSet<EnemyInitializer> trackedEnemies = new();

    private void Awake()
    {
        if (player == null)
        {
            player = PlayerRegistry.GetPlayerTransform();
        }
    }

    private void OnDestroy()
    {
        foreach (EnemyInitializer enemy in trackedEnemies)
        {
            if (enemy != null)
            {
                enemy.OnDied -= HandleEnemyDied;
            }
        }

        trackedEnemies.Clear();
        aliveEnemies = 0;
    }

    private void Update()
    {
        if (enemies == null || enemies.Count == 0 || player == null)
            return;

        spawnTimer -= Time.deltaTime;

        if (spawnTimer <= 0f)
        {
            SpawnEnemy();
            spawnTimer = spawnInterval;
        }
    }

    public void SetSpawnConfiguration(
        IReadOnlyList<EnemySpawnEntry> spawnEntries,
        float interval,
        int maximumEnemies)
    {
        enemies = spawnEntries;

        spawnInterval = Mathf.Max(
            0.05f,
            interval
        );

        maxEnemies = Mathf.Max(
            1,
            maximumEnemies
        );
    }

    public void SetDifficultyMultipliers(
        float health,
        float moveSpeed,
        float damage)
    {
        healthMultiplier = Mathf.Max(0.01f, health);
        moveSpeedMultiplier = Mathf.Max(0.01f, moveSpeed);
        damageMultiplier = Mathf.Max(0f, damage);
    }

    private bool TryGetSpawnPosition(out Vector3 spawnPosition)
    {
        if (player == null)
        {
            spawnPosition = default;
            return false;
        }

        for (int i = 0; i < spawnPositionAttempts; i++)
        {
            float angle = Random.Range(0f, Mathf.PI * 2f);
            Vector3 direction = new Vector3(
                Mathf.Cos(angle),
                0f,
                Mathf.Sin(angle)
            );

            Vector3 candidate =
                player.position + direction * spawnDistance;

            if (arenaBounds == null ||
                arenaBounds.Contains(candidate))
            {
                spawnPosition = candidate;
                return true;
            }
        }

        spawnPosition = default;
        return false;
    }

    private void SpawnEnemy()
    {
        if (aliveEnemies >= maxEnemies || player == null)
            return;

        GameObject enemyPrefab = GetRandomEnemyPrefab();
        if (enemyPrefab == null)
            return;

        if (!TryGetSpawnPosition(out Vector3 spawnPosition))
            return;

        GameObject enemy = PoolManager.Spawn(
            enemyPrefab,
            spawnPosition,
            Quaternion.identity
        );

        if (enemy == null)
            return;

        EnemyInitializer initializer =
            enemy.GetComponent<EnemyInitializer>();

        if (initializer != null)
        {
            initializer.Initialize(
                healthMultiplier,
                moveSpeedMultiplier,
                damageMultiplier
            );

            if (trackedEnemies.Add(initializer))
            {
                initializer.OnDied += HandleEnemyDied;
            }
        }

        aliveEnemies++;
    }

    private GameObject GetRandomEnemyPrefab()
    {
        if (enemies == null || enemies.Count == 0)
            return null;

        float totalWeight = 0f;

        for (int i = 0; i < enemies.Count; i++)
        {
            EnemySpawnEntry entry = enemies[i];
            if (entry != null && entry.Prefab != null && entry.Weight > 0f)
            {
                totalWeight += entry.Weight;
            }
        }

        if (totalWeight <= 0f)
            return null;

        float randomValue = Random.Range(0f, totalWeight);
        float currentWeight = 0f;

        for (int i = 0; i < enemies.Count; i++)
        {
            EnemySpawnEntry entry = enemies[i];
            if (entry == null || entry.Prefab == null || entry.Weight <= 0f)
                continue;

            currentWeight += entry.Weight;

            if (randomValue <= currentWeight)
            {
                return entry.Prefab;
            }
        }

        return null;
    }

    private void HandleEnemyDied(EnemyInitializer enemy)
    {
        if (enemy != null)
        {
            enemy.OnDied -= HandleEnemyDied;
            trackedEnemies.Remove(enemy);
        }

        aliveEnemies = Mathf.Max(0, aliveEnemies - 1);
    }
}
