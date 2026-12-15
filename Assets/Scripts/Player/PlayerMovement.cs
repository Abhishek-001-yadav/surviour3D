using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(PlayerStats))]
public class PlayerMovement : MonoBehaviour
{
    private const string MoveActionPath = "Player/Move";

    [SerializeField] private float baseMoveSpeed = 5f;
    [SerializeField] private InputActionAsset inputActions;

    private Rigidbody rb;
    private PlayerStats playerStats;
    private InputAction moveAction;
    private bool enabledMoveAction;
    private Vector2 moveInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        playerStats = GetComponent<PlayerStats>();
        ResolveMoveAction();
    }

    private void OnEnable()
    {
        ResolveMoveAction();

        if (moveAction != null && !moveAction.enabled)
        {
            moveAction.Enable();
            enabledMoveAction = true;
        }
    }

    private void OnDisable()
    {
        if (moveAction != null && enabledMoveAction)
        {
            moveAction.Disable();
            enabledMoveAction = false;
        }

        moveInput = Vector2.zero;
    }

    private void Update()
    {
        Vector2 rawInput;

        if (moveAction != null)
        {
            rawInput = moveAction.ReadValue<Vector2>();
        }
        else if (Keyboard.current != null)
        {
            float horizontal =
                (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed ? 1f : 0f) -
                (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed ? 1f : 0f);

            float vertical =
                (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed ? 1f : 0f) -
                (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed ? 1f : 0f);

            rawInput = new Vector2(horizontal, vertical);
        }
        else
        {
            rawInput = Vector2.zero;
        }

        moveInput = rawInput.sqrMagnitude > 1f
            ? rawInput.normalized
            : rawInput;
    }

    private void FixedUpdate()
    {
        Vector3 movement =
            new Vector3(moveInput.x, 0f, moveInput.y);

        float currentMoveSpeed =
            baseMoveSpeed *
            playerStats.MoveSpeedMultiplier;

        rb.linearVelocity = new Vector3(
            movement.x * currentMoveSpeed,
            rb.linearVelocity.y,
            movement.z * currentMoveSpeed
        );
    }

    private void ResolveMoveAction()
    {
        if (moveAction != null)
            return;

        InputActionAsset asset = inputActions != null
            ? inputActions
            : InputSystem.actions;

        if (asset != null)
        {
            moveAction = asset.FindAction(MoveActionPath, throwIfNotFound: false);
        }
    }
}
