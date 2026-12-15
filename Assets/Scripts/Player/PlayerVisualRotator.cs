using UnityEngine;

public class PlayerVisualRotator : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 720f;
    [SerializeField] private float movementThreshold = 0.1f;

    [Tooltip("Set e.g. 180 if the character model faces backwards by default.")]
    [SerializeField] private float rotationOffsetY = 0f;

    private Rigidbody playerRigidbody;

    private void Awake()
    {
        playerRigidbody = GetComponentInParent<Rigidbody>();

        if (playerRigidbody == null)
        {
            Debug.LogError(
                $"{nameof(PlayerVisualRotator)} could not find Player Rigidbody.",
                this
            );
        }
    }

    private void Update()
    {
        if (playerRigidbody == null)
            return;

        Vector3 velocity = playerRigidbody.linearVelocity;
        velocity.y = 0f;

        if (velocity.sqrMagnitude <
            movementThreshold * movementThreshold)
        {
            return;
        }

        Vector3 direction = velocity.normalized;

        Quaternion targetRotation =
            Quaternion.LookRotation(direction, Vector3.up) *
            Quaternion.Euler(0f, rotationOffsetY, 0f);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }
}