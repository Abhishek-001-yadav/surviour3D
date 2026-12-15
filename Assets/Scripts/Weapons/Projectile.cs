using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Projectile : MonoBehaviour, IPoolable
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private float lifetime = 5f;
    [SerializeField] private float damage = 25f;
    [SerializeField] private GameObject impactSfxPrefab;
    [SerializeField] private GameObject impactVfxPrefab;

    private Rigidbody rb;
    private bool hasHit;
    private float lifeTimer;
    private bool isActive;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void OnSpawnedFromPool()
    {
        hasHit = false;
        lifeTimer = lifetime;
        isActive = true;
    }

    public void OnReturnedToPool()
    {
        isActive = false;
        hasHit = false;

        if (rb != null && !rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }

    public void Initialize(Vector3 direction)
    {
        hasHit = false;
        lifeTimer = lifetime;
        isActive = true;

        Vector3 moveDirection = direction.sqrMagnitude > 0.0001f
            ? direction.normalized
            : Vector3.forward;

        rb.linearVelocity = moveDirection * speed;
    }

    private void Update()
    {
        if (!isActive || hasHit)
            return;

        lifeTimer -= Time.deltaTime;
        if (lifeTimer <= 0f)
        {
            isActive = false;
            PoolManager.Despawn(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasHit)
            return;

        if (!other.CompareTag("Enemy"))
            return;

        Health health = other.GetComponentInParent<Health>();

        if (health == null || health.IsDead)
            return;

        hasHit = true;
        isActive = false;

        health.TakeDamage(damage);

        Vector3 hitPosition = other.ClosestPoint(transform.position);

        if (impactVfxPrefab != null)
        {
            PoolManager.SpawnVfx(
                impactVfxPrefab,
                hitPosition,
                Quaternion.identity
            );
        }

        if (impactSfxPrefab != null)
        {
            PoolManager.Spawn(
                impactSfxPrefab,
                transform.position,
                Quaternion.identity
            );
        }

        Vector3 hitDirection = rb.linearVelocity.sqrMagnitude > 0.0001f
            ? rb.linearVelocity.normalized
            : transform.forward;

        EnemyHitFeedback hitFeedback =
            other.GetComponentInParent<EnemyHitFeedback>();

        if (hitFeedback != null)
        {
            hitFeedback.PlayHit(hitDirection);
        }

        PoolManager.Despawn(gameObject);
    }
}
