using UnityEngine;

public class DestroyAfterTime : MonoBehaviour, IPoolable
{
    [SerializeField] private float lifetime = 2f;

    private AudioSource cachedAudioSource;
    private float remainingTime;
    private bool activeTimer;

    private void Awake()
    {
        cachedAudioSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        remainingTime = lifetime;
        activeTimer = true;
    }

    public void OnSpawnedFromPool()
    {
        remainingTime = lifetime;
        activeTimer = true;

        if (cachedAudioSource != null &&
            cachedAudioSource.playOnAwake &&
            !cachedAudioSource.isPlaying)
        {
            cachedAudioSource.Play();
        }
    }

    public void OnReturnedToPool()
    {
        activeTimer = false;

        if (cachedAudioSource != null && cachedAudioSource.isPlaying)
        {
            cachedAudioSource.Stop();
        }
    }

    private void Update()
    {
        if (!activeTimer)
            return;

        remainingTime -= Time.deltaTime;
        if (remainingTime <= 0f)
        {
            activeTimer = false;
            PoolManager.Despawn(gameObject);
        }
    }
}
