using UnityEngine;

public class ExperienceGem : MonoBehaviour, IPoolable
{
    [SerializeField] private int experienceValue = 1;

    [Header("Attraction")]
    [SerializeField] private float attractionSpeed = 8f;
    [SerializeField] private float acceleration = 20f;

    private ExperienceCollector collector;
    private float currentSpeed;
    private bool isCollected;

    public int ExperienceValue => experienceValue;

    private void OnEnable()
    {
        isCollected = false;
        currentSpeed = 0f;
        collector = PlayerRegistry.GetExperienceCollector();
    }

    public void OnSpawnedFromPool()
    {
        isCollected = false;
        currentSpeed = 0f;
        collector = PlayerRegistry.GetExperienceCollector();
    }

    public void OnReturnedToPool()
    {
        isCollected = false;
        currentSpeed = 0f;
    }

    private void Update()
    {
        if (isCollected || collector == null)
            return;

        Vector3 toPlayer =
            collector.transform.position - transform.position;

        float distanceSqr = toPlayer.sqrMagnitude;
        float attractionRadius = collector.AttractionRadius;

        if (distanceSqr >
            attractionRadius * attractionRadius)
        {
            currentSpeed = 0f;
            return;
        }

        currentSpeed = Mathf.MoveTowards(
            currentSpeed,
            attractionSpeed,
            acceleration * Time.deltaTime
        );

        transform.position = Vector3.MoveTowards(
            transform.position,
            collector.transform.position,
            currentSpeed * Time.deltaTime
        );
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isCollected || !other.CompareTag("Player"))
            return;

        ExperienceCollector targetCollector =
            other.GetComponent<ExperienceCollector>();

        if (targetCollector == null)
            targetCollector =
                other.GetComponentInParent<ExperienceCollector>();

        if (targetCollector == null)
            return;

        isCollected = true;
        targetCollector.CollectExperience(experienceValue);

        PoolManager.Despawn(gameObject);
    }
}
