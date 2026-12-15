using UnityEngine;

/// <summary>
/// Keeps pooled particle effects alive until all child ParticleSystems finish,
/// then returns the GameObject to PoolManager instead of destroying it.
/// </summary>
public class PooledParticleEffect : MonoBehaviour, IPoolable
{
    private ParticleSystem[] particleSystems;
    private bool hasPlayed;

    private void Awake()
    {
        CacheParticleSystems();
    }

    private void CacheParticleSystems()
    {
        particleSystems = GetComponentsInChildren<ParticleSystem>(true);

        for (int i = 0; i < particleSystems.Length; i++)
        {
            ParticleSystem.MainModule main = particleSystems[i].main;
            // Prevent Unity's StopAction.Destroy from destroying pooled instances.
            if (main.stopAction == ParticleSystemStopAction.Destroy)
            {
                main.stopAction = ParticleSystemStopAction.None;
            }
        }
    }

    public void OnSpawnedFromPool()
    {
        if (particleSystems == null)
            CacheParticleSystems();

        for (int i = 0; i < particleSystems.Length; i++)
        {
            particleSystems[i].Clear(true);
            particleSystems[i].Play(true);
        }

        hasPlayed = true;
    }

    public void OnReturnedToPool()
    {
        hasPlayed = false;

        if (particleSystems == null)
            return;

        for (int i = 0; i < particleSystems.Length; i++)
        {
            particleSystems[i].Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }

    private void Update()
    {
        if (!hasPlayed || particleSystems == null)
            return;

        for (int i = 0; i < particleSystems.Length; i++)
        {
            if (particleSystems[i] != null && particleSystems[i].IsAlive(true))
                return;
        }

        hasPlayed = false;
        PoolManager.Despawn(gameObject);
    }
}
