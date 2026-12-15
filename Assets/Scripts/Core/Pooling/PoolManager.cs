using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Scene-scoped prefab object pool manager.
/// Automatically creates a lazy instance in the active scene and cleans up on scene unload.
/// </summary>
public class PoolManager : MonoBehaviour
{
    private static PoolManager instance;
    private static bool isQuitting;

    private readonly Dictionary<int, Stack<GameObject>> pools = new();
    private Transform inactiveTemplateRoot;

    private static PoolManager Instance
    {
        get
        {
            if (isQuitting)
                return null;

            if (instance == null)
            {
                instance = FindFirstObjectByType<PoolManager>();

                if (instance == null)
                {
                    GameObject host = new GameObject(nameof(PoolManager));
                    instance = host.AddComponent<PoolManager>();
                }
            }

            return instance;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        instance = null;
        isQuitting = false;
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        EnsureInactiveTemplateRoot();
    }

    private void OnApplicationQuit()
    {
        isQuitting = true;
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }

        pools.Clear();
    }

    public static GameObject Spawn(
        GameObject prefab,
        Vector3 position,
        Quaternion rotation,
        Transform parent = null)
    {
        if (prefab == null)
            return null;

        PoolManager manager = Instance;
        if (manager == null)
        {
            return Instantiate(prefab, position, rotation, parent);
        }

        return manager.SpawnInternal(prefab, position, rotation, parent, false);
    }

    public static T Spawn<T>(
        T prefabComponent,
        Vector3 position,
        Quaternion rotation,
        Transform parent = null) where T : Component
    {
        if (prefabComponent == null)
            return null;

        GameObject spawned = Spawn(
            prefabComponent.gameObject,
            position,
            rotation,
            parent
        );

        return spawned != null ? spawned.GetComponent<T>() : null;
    }

    /// <summary>
    /// Spawns a particle VFX prefab from the pool and ensures a PooledParticleEffect
    /// component manages its lifecycle back into the pool.
    /// </summary>
    public static GameObject SpawnVfx(
        GameObject prefab,
        Vector3 position,
        Quaternion rotation)
    {
        if (prefab == null)
            return null;

        PoolManager manager = Instance;
        if (manager == null)
        {
            return Instantiate(prefab, position, rotation);
        }

        return manager.SpawnInternal(prefab, position, rotation, null, true);
    }

    public static void Despawn(GameObject instanceToDespawn)
    {
        if (instanceToDespawn == null)
            return;

        if (isQuitting || instance == null)
        {
            Destroy(instanceToDespawn);
            return;
        }

        if (!instanceToDespawn.TryGetComponent(out PooledObject pooled) ||
            pooled.OriginPrefab == null)
        {
            Destroy(instanceToDespawn);
            return;
        }

        if (pooled.IsInPool)
            return;

        instance.ReturnInternal(instanceToDespawn, pooled);
    }

    private GameObject SpawnInternal(
        GameObject prefab,
        Vector3 position,
        Quaternion rotation,
        Transform parent,
        bool ensureParticlePooler)
    {
        int key = prefab.GetInstanceID();

        if (!pools.TryGetValue(key, out Stack<GameObject> stack))
        {
            stack = new Stack<GameObject>();
            pools.Add(key, stack);
        }

        GameObject obj = null;
        while (stack.Count > 0 && obj == null)
        {
            obj = stack.Pop();
        }

        PooledObject pooled;

        if (obj == null)
        {
            EnsureInactiveTemplateRoot();

            // Instantiate under an inactive root so components can be attached
            // before Awake/OnEnable execute for the first time.
            obj = Instantiate(prefab, inactiveTemplateRoot);
            obj.transform.localScale = prefab.transform.localScale;

            pooled = obj.GetComponent<PooledObject>();
            if (pooled == null)
            {
                pooled = obj.AddComponent<PooledObject>();
            }

            if (ensureParticlePooler &&
                obj.GetComponent<PooledParticleEffect>() == null &&
                obj.GetComponent<DestroyAfterTime>() == null)
            {
                obj.AddComponent<PooledParticleEffect>();
            }

            pooled.Initialize(prefab);
        }
        else
        {
            pooled = obj.GetComponent<PooledObject>();
        }

        pooled.IsInPool = false;

        Transform objTransform = obj.transform;
        objTransform.SetParent(parent, false);
        objTransform.SetPositionAndRotation(position, rotation);
        objTransform.localScale = prefab.transform.localScale;

        obj.SetActive(true);
        pooled.NotifySpawned();

        return obj;
    }

    private void ReturnInternal(GameObject obj, PooledObject pooled)
    {
        int key = pooled.OriginPrefab.GetInstanceID();

        if (!pools.TryGetValue(key, out Stack<GameObject> stack))
        {
            stack = new Stack<GameObject>();
            pools.Add(key, stack);
        }

        pooled.IsInPool = true;
        pooled.NotifyReturned();

        obj.SetActive(false);
        obj.transform.SetParent(transform, false);

        stack.Push(obj);
    }

    private void EnsureInactiveTemplateRoot()
    {
        if (inactiveTemplateRoot != null)
            return;

        GameObject root = new GameObject("InactiveSpawnContainer");
        root.SetActive(false);
        root.transform.SetParent(transform, false);
        inactiveTemplateRoot = root.transform;
    }
}
