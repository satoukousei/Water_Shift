using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class Move_Jump : MonoBehaviour
{
    [Header("ジャンプ力")]
    [SerializeField] private float jumpForce = 5f;

    [Header("ジャンプカット")]
    [SerializeField] private float jumpCutMultiplier = 0.5f;

    [Header("接地判定")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundCheckDistance = 0.1f;
    [SerializeField] private float rayStartOffset = 0.05f;

    [Header("入力")]
    [SerializeField] private InputActionReference jumpActionReference;

    [SerializeField] private SoundEffectManager soundEffectManager;

    private Rigidbody rb;
    private Collider[] playerColliders;

    private bool isGrounded;
    private bool jumpRequested;
    private bool jumpReleased;

    private Vector3 groundCheckPosition;

    private SoundEffectManager.SoundEffectName Jump = SoundEffectManager.SoundEffectName.Jump;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        playerColliders = GetComponentsInChildren<Collider>(true);
    }

    private void OnEnable()
    {
        if (jumpActionReference == null)
        {
            return;
        }

        InputAction jumpAction = jumpActionReference.action;

        jumpAction.started += OnJumpStarted;
        jumpAction.canceled += OnJumpCanceled;
        jumpAction.Enable();

    }

    private void OnDisable()
    {
        if (jumpActionReference == null)
        {
            return;
        }

        InputAction jumpAction = jumpActionReference.action;

        jumpAction.started -= OnJumpStarted;
        jumpAction.canceled -= OnJumpCanceled;
        jumpAction.Disable();
    }

    private void Update()
    {
        UpdateGroundCheck();
    }

    private void FixedUpdate()
    {
        if (jumpRequested)
        {
            jumpRequested = false;

            if (isGrounded)
            {
                Vector3 velocity = rb.linearVelocity;
                velocity.y = 0f;
                rb.linearVelocity = velocity;

                rb.AddForce(
                    Vector3.up * jumpForce,
                    ForceMode.Impulse);
                soundEffectManager.OnPlayOneShot(Jump);
            }
        }

        if (jumpReleased)
        {
            jumpReleased = false;

            if (rb.linearVelocity.y > 0f)
            {
                Vector3 velocity = rb.linearVelocity;
                velocity.y *= jumpCutMultiplier;
                rb.linearVelocity = velocity;
            }
        }
    }

    private void UpdateGroundCheck()
    {
        if (!TryGetPlayerBounds(out Bounds bounds))
        {
            isGrounded = false;
            return;
        }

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
        jumpRequested = true;
        jumpReleased = false;
    }

    private void OnJumpCanceled(InputAction.CallbackContext context)
    {
        jumpReleased = true;
    }
}