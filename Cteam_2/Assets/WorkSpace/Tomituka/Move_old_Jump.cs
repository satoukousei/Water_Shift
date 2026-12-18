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
    [SerializeField] private Rigidbody rb;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float rayLength = 0.2f;

    [Header("InputActionを割り当て")]
    [SerializeField] private InputActionReference playerActionRef;

    private bool isGrounded;
    private bool isJumping;
    private bool hasJumped;
    private bool jumpPressed;

    private float holdTimer;

    private void OnEnable()
    {
        if (!Application.isPlaying) return;
        if (playerActionRef == null) return;

        var action = playerActionRef.action;

        action.started += OnJumpStarted;
        action.canceled += OnJumpCanceled;
        action.Enable();
    }

    private void OnDisable()
    {
        if (playerActionRef == null) return;

        var action = playerActionRef.action;

        action.started -= OnJumpStarted;
        action.canceled -= OnJumpCanceled;
        action.Disable();
    }

    private void Update()
    {
        Vector3 rayOrigin = transform.position + Vector3.up * 0.1f;

        isGrounded = Physics.Raycast(
            rayOrigin,
            Vector3.down,
            rayLength,
            groundLayer);

        if (isGrounded)
        {
            hasJumped = false;
        }
    }

    private void FixedUpdate()
    {
        // ジャンプ開始
        if (jumpPressed && isGrounded && !hasJumped)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

            hasJumped = true;
            jumpPressed = false;

            holdTimer = 0f;
        }

        // 可変ジャンプ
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

    private void OnJumpStarted(InputAction.CallbackContext ctx)
    {
        isJumping = true;
        jumpPressed = true;
    }

    private void OnJumpCanceled(InputAction.CallbackContext ctx)
    {
        isJumping = false;
    }
}


