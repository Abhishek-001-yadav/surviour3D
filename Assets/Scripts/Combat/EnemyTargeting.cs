using System.Collections.Generic;
using UnityEngine;

public class EnemyTargeting : MonoBehaviour
{
    public Transform GetNearestEnemy()
    {
        IReadOnlyList<Health> enemies = EnemyRegistry.ActiveEnemies;

        Transform nearestEnemy = null;
        float nearestDistanceSqr = Mathf.Infinity;
        Vector3 origin = transform.position;

        for (int i = 0; i < enemies.Count; i++)
        {
            Health enemy = enemies[i];
            if (enemy == null || enemy.IsDead || !enemy.gameObject.activeInHierarchy)
                continue;

            Vector3 direction = enemy.transform.position - origin;
            float distanceSqr = direction.sqrMagnitude;

            if (distanceSqr < nearestDistanceSqr)
            {
                nearestDistanceSqr = distanceSqr;
                nearestEnemy = enemy.transform;
            }
        }

        return nearestEnemy;
    }
}
