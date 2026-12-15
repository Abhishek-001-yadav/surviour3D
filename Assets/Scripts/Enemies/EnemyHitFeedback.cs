using System.Collections;
using UnityEngine;

public class EnemyHitFeedback : MonoBehaviour
{
    [SerializeField] private Transform visualRoot;

    [Header("Recoil")]
    [SerializeField] private float recoilDistance = 0.12f;
    [SerializeField] private float recoilDuration = 0.05f;
    [SerializeField] private float returnDuration = 0.08f;

    private Vector3 originalLocalPosition;
    private Coroutine recoilCoroutine;

    private void Awake()
    {
        if (visualRoot != null)
            originalLocalPosition = visualRoot.localPosition;
    }

    public void PlayHit(Vector3 hitDirection)
    {
        if (visualRoot == null || !gameObject.activeInHierarchy)
            return;

        if (recoilCoroutine != null)
        {
            StopCoroutine(recoilCoroutine);
            recoilCoroutine = null;
        }

        recoilCoroutine = StartCoroutine(
            RecoilRoutine(hitDirection)
        );
    }

    private IEnumerator RecoilRoutine(Vector3 hitDirection)
    {
        Vector3 worldDirection = hitDirection;
        worldDirection.y = 0f;

        if (worldDirection.sqrMagnitude < 0.001f)
        {
            recoilCoroutine = null;
            yield break;
        }

        worldDirection.Normalize();

        Vector3 localDirection = visualRoot.parent != null
            ? visualRoot.parent.InverseTransformDirection(worldDirection)
            : worldDirection;
        localDirection.y = 0f;

        if (localDirection.sqrMagnitude < 0.001f)
        {
            recoilCoroutine = null;
            yield break;
        }

        localDirection.Normalize();

        Vector3 startLocalPosition = visualRoot.localPosition;
        Vector3 targetLocalPosition =
            originalLocalPosition + localDirection * recoilDistance;

        if (recoilDuration > 0f)
        {
            float elapsed = 0f;

            while (elapsed < recoilDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / recoilDuration);

                visualRoot.localPosition = Vector3.Lerp(
                    startLocalPosition,
                    targetLocalPosition,
                    t
                );

                yield return null;
            }
        }

        visualRoot.localPosition = targetLocalPosition;

        if (returnDuration > 0f)
        {
            float elapsed = 0f;

            while (elapsed < returnDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / returnDuration);

                visualRoot.localPosition = Vector3.Lerp(
                    targetLocalPosition,
                    originalLocalPosition,
                    t
                );

                yield return null;
            }
        }

        visualRoot.localPosition = originalLocalPosition;
        recoilCoroutine = null;
    }

    private void OnDisable()
    {
        if (recoilCoroutine != null)
        {
            StopCoroutine(recoilCoroutine);
            recoilCoroutine = null;
        }

        if (visualRoot != null)
            visualRoot.localPosition = originalLocalPosition;
    }
}
