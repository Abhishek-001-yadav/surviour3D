using UnityEngine;

public class ArenaBounds : MonoBehaviour
{
    [SerializeField] private Vector2 size =
        new Vector2(80f, 80f);

    [SerializeField] private float cornerRadius = 8f;

    [SerializeField] private float spawnMargin = 1.5f;

    public bool Contains(Vector3 worldPosition)
    {
        Vector3 local =
            transform.InverseTransformPoint(worldPosition);

        float halfWidth =
            Mathf.Max(0f, size.x * 0.5f - spawnMargin);

        float halfDepth =
            Mathf.Max(0f, size.y * 0.5f - spawnMargin);

        float maxRadius = Mathf.Min(halfWidth, halfDepth);
        float radius = Mathf.Clamp(
            cornerRadius - spawnMargin,
            0f,
            maxRadius
        );

        float straightHalfWidth =
            Mathf.Max(0f, halfWidth - radius);

        float straightHalfDepth =
            Mathf.Max(0f, halfDepth - radius);

        float dx = Mathf.Max(
            Mathf.Abs(local.x) - straightHalfWidth,
            0f
        );

        float dz = Mathf.Max(
            Mathf.Abs(local.z) - straightHalfDepth,
            0f
        );

        return
            dx * dx + dz * dz <= radius * radius;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.matrix = transform.localToWorldMatrix;

        Vector3 center = Vector3.zero;
        Vector3 extents = new Vector3(
            Mathf.Max(0f, size.x - spawnMargin * 2f),
            0.2f,
            Mathf.Max(0f, size.y - spawnMargin * 2f)
        );

        Gizmos.DrawWireCube(center, extents);
    }
}
