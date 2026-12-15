using System;
using UnityEngine;

[RequireComponent(typeof(Health))]
[RequireComponent(typeof(EnemyMovement))]
[RequireComponent(typeof(EnemyContactDamage))]
public class EnemyInitializer : MonoBehaviour, IPoolable
{
    [SerializeField] private EnemyData enemyData;

    private Health health;
    private EnemyMovement movement;
    private EnemyContactDamage contactDamage;

    private float healthMultiplier = 1f;
    private float moveSpeedMultiplier = 1f;
    private float damageMultiplier = 1f;
    private bool initializedForSpawn;

    public event Action<EnemyInitializer> OnDied;

    private void Awake()
    {
        health = GetComponent<Health>();
        movement = GetComponent<EnemyMovement>();
        contactDamage = GetComponent<EnemyContactDamage>();
    }

    private void OnEnable()
    {
        if (health != null)
        {
            health.OnDied += HandleHealthDied;
            EnemyRegistry.Register(health);
        }
    }

    private void Start()
    {
        if (!initializedForSpawn)
        {
            ApplyStats();
        }
    }

    private void OnDisable()
    {
        if (health != null)
        {
            health.OnDied -= HandleHealthDied;
            EnemyRegistry.Unregister(health);
        }
    }

    public void OnSpawnedFromPool()
    {
        initializedForSpawn = false;
    }

    public void OnReturnedToPool()
    {
        initializedForSpawn = false;
    }

    public void Initialize(
        float healthMult,
        float moveSpeedMult,
        float damageMult)
    {
        SetDifficultyMultipliers(healthMult, moveSpeedMult, damageMult);
        ApplyStats();
        initializedForSpawn = true;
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

    private void ApplyStats()
    {
        if (enemyData == null)
        {
            Debug.LogError(
                $"{name} has no EnemyData assigned.",
                this
            );

            health?.ResetHealth();
            return;
        }

        health.SetBaseMaxHealth(
            enemyData.MaxHealth * healthMultiplier,
            healToFull: true
        );

        movement.SetMoveSpeed(
            enemyData.MoveSpeed * moveSpeedMultiplier
        );

        contactDamage.SetDamage(
            enemyData.ContactDamage * damageMultiplier
        );
    }

    private void HandleHealthDied()
    {
        EnemyRegistry.Unregister(health);
        OnDied?.Invoke(this);
    }
}
