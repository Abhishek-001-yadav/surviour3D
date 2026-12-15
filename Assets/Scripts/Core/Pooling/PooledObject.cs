using UnityEngine;

public class PooledObject : MonoBehaviour
{
    private IPoolable[] poolables;

    public GameObject OriginPrefab { get; private set; }
    public bool IsInPool { get; internal set; }

    public void Initialize(GameObject originPrefab)
    {
        OriginPrefab = originPrefab;
        RefreshPoolables();
    }

    public void RefreshPoolables()
    {
        poolables = GetComponentsInChildren<IPoolable>(true);
    }

    public void NotifySpawned()
    {
        if (poolables == null)
            RefreshPoolables();

        for (int i = 0; i < poolables.Length; i++)
        {
            poolables[i].OnSpawnedFromPool();
        }
    }

    public void NotifyReturned()
    {
        if (poolables == null)
            return;

        for (int i = 0; i < poolables.Length; i++)
        {
            poolables[i].OnReturnedToPool();
        }
    }
}
