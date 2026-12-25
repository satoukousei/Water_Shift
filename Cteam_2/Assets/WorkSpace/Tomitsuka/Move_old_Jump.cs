using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class Move_old_Jump : MonoBehaviour
{
    [Header("ジャンプ力")]
    [SerializeField] private float jumpForce = 5f;

    [Header("可変ジャンプ力")]
    [SerializeField] private float holdJumpForce = 15f;

    [Header("可変ジャンプ時間")]
    [SerializeField] private float maxHoldTime = 0.2f;

    [Header("接地判定")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundCheckDistance = 0.1f;
    [SerializeField] private float rayStartOffset = 0.05f;

    [Header("InputActionを割り当て")]
    [SerializeField] private InputActionReference playerActionRef;

    [Header("プレイヤー情報を割り当て")]
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Collider[] playerColliders;

    public bool isGrounded { get; private set; }
    private bool isJumping;
    private bool hasJumped;
    private bool jumpPressed;

    private float holdTimer;

    private Vector3 groundCheckPosition;

    private void OnEnable()
    {
        if (playerActionRef == null)
        {
            return;
        }

        InputAction action = playerActionRef.action;

        action.started += OnJumpStarted;
        action.canceled += OnJumpCanceled;
        action.Enable();
    }

    private void OnDisable()
    {
        if (playerActionRef == null)
        {
            return;
        }

        InputAction action = playerActionRef.action;

        action.started -= OnJumpStarted;
        action.canceled -= OnJumpCanceled;
        action.Disable();
    }

    private void Update()
    {
        UpdateGroundCheck();

        if (isGrounded)
        {
            hasJumped = false;
        }
    }

    private void FixedUpdate()
    {
        if (jumpPressed &&
            isGrounded &&
            !hasJumped)
        {
            jumpPressed = false;
            hasJumped = true;
            holdTimer = 0f;

            Vector3 velocity = rb.linearVelocity;
            velocity.y = 0f;
            rb.linearVelocity = velocity;

            rb.AddForce(
                Vector3.up * jumpForce,
                ForceMode.Impulse);
        }

        if (hasJumped &&
            isJumping &&
            holdTimer < maxHoldTime)
        {
            rb.AddForce(
                Vector3.up * holdJumpForce,
                ForceMode.Force);

            holdTimer += Time.fixedDeltaTime;
        }
    }

    private void UpdateGroundCheck()
    {
        if (!TryGetPlayerBounds(out Bounds bounds))
        {
            isGrounded = false;
            return;
        }

        // Colliderの最下端から少し上をレイの開始位置にする
        groundCheckPosition = new Vector3(
            bounds.center.x,
            bounds.min.y + rayStartOffset,
            bounds.center.z);

        float rayDistance = rayStartOffset + groundCheckDistance;

        isGrounded = Physics.Raycast(
            groundCheckPosition,
            Vector3.down,
            rayDistance,
            groundLayer,
            QueryTriggerInteraction.Ignore);
    }

    private bool TryGetPlayerBounds(out Bounds combinedBounds)
    {
        combinedBounds = default;

        if (playerColliders == null ||
            playerColliders.Length == 0)
        {
            return false;
        }

        bool hasBounds = false;

        foreach (Collider playerCollider in playerColliders)
        {
            if (playerCollider == null ||
                !playerCollider.enabled)
            {
                continue;
            }

            if (!hasBounds)
            {
                combinedBounds = playerCollider.bounds;
                hasBounds = true;
            }
            else
            {
                combinedBounds.Encapsulate(playerCollider.bounds);
            }
        }

        return hasBounds;
    }

    private void OnJumpStarted(InputAction.CallbackContext context)
    {
        isJumping = true;
        jumpPressed = true;
    }

    private void OnJumpCanceled(InputAction.CallbackContext context)
    {
        isJumping = false;
    }
}


