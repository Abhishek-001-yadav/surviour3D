using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Lightweight static registry of active, alive enemy Health components.
/// Eliminates per-attack GameObject.FindGameObjectsWithTag allocations.
/// </summary>
public static class EnemyRegistry
{
    private static readonly List<Health> activeEnemies = new();
    private static readonly Dictionary<Health, int> indexByEnemy = new();

    public static IReadOnlyList<Health> ActiveEnemies => activeEnemies;
    public static int Count => activeEnemies.Count;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        activeEnemies.Clear();
        indexByEnemy.Clear();
    }

    public static void Register(Health enemyHealth)
    {
        if (enemyHealth == null || indexByEnemy.ContainsKey(enemyHealth))
            return;

        indexByEnemy.Add(enemyHealth, activeEnemies.Count);
        activeEnemies.Add(enemyHealth);
    }

    public static void Unregister(Health enemyHealth)
    {
        if (enemyHealth == null)
            return;

        if (!indexByEnemy.TryGetValue(enemyHealth, out int index))
            return;

        int lastIndex = activeEnemies.Count - 1;
        Health lastEnemy = activeEnemies[lastIndex];

        activeEnemies[index] = lastEnemy;
        indexByEnemy[lastEnemy] = index;

        activeEnemies.RemoveAt(lastIndex);
        indexByEnemy.Remove(enemyHealth);
    }
}
