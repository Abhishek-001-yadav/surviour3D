using UnityEngine;

public class MagicMissileWeapon : TimedWeapon
{
    [SerializeField] private Projectile projectilePrefab;
    [SerializeField] private Transform projectileSpawnPoint;

    private EnemyTargeting targeting;

    private MagicMissileData magicMissileData;

    protected override void OnInitialized()
    {
        magicMissileData = Data as MagicMissileData;

        if (magicMissileData == null)
        {
            Debug.LogError(
                "MagicMissileWeapon requires MagicMissileData.",
                this
            );

            return;
        }

        targeting = GetComponentInParent<EnemyTargeting>();
    }

    protected override bool Attack()
    {
        if (targeting == null || projectilePrefab == null || magicMissileData == null)
            return false;

        Transform target = targeting.GetNearestEnemy();

        if (target == null)
            return false;

        Vector3 spawnPosition =
            projectileSpawnPoint != null
                ? projectileSpawnPoint.position
                : transform.position;

        Vector3 direction = target.position - spawnPosition;
        direction.y = 0f;

        if (direction.sqrMagnitude <= 0.0001f)
        {
            Vector3 fallback = transform.forward;
            fallback.y = 0f;

            direction = fallback.sqrMagnitude > 0.0001f
                ? fallback
                : Vector3.forward;
        }

        Projectile projectile = PoolManager.Spawn(
            projectilePrefab,
            spawnPosition,
            Quaternion.identity
        );

        if (projectile == null)
            return false;

        projectile.Initialize(direction);

        return true;
    }

    protected override float GetCooldown()
    {
        if (magicMissileData == null)
            return Mathf.Infinity;

        return magicMissileData.GetCooldown(CurrentLevel);
    }
}
