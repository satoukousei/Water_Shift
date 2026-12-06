using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class Move_Jump : MonoBehaviour
{
    private LayerMask groundLayer;
    private CharacterController characterController;

    private bool isGrounded;
    private bool jumpRequested;
    private float verticalVelocity;

    //[Tooltip("EnumListを割り当て")]
    //[SerializeField] private EnumList_Player playerState;

    [Header("ジャンプ用InputActionを割り当て")]
    [SerializeField] private InputActionReference jumpActionReference;

    [Header("ジャンプ力")]
    [SerializeField] private float jumpPower = 5f;

    [Header("重力")]
    [SerializeField] private float gravity = -20f;

    [Header("接地判定用Rayの長さ")]
    [SerializeField] private float rayLength = 0.1f;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        groundLayer = LayerMask.GetMask("Ground");
    }

    private void OnEnable()
    {
        if (jumpActionReference == null)
        {
            return;
        }

        jumpActionReference.action.started += OnJumpStarted;
        jumpActionReference.action.Enable();
    }

    private void OnDisable()
    {
        if (jumpActionReference == null)
        {
            return;
        }

        jumpActionReference.action.started -= OnJumpStarted;
        jumpActionReference.action.Disable();
    }

    private void Update()
    {
        UpdateGrounded();

        if (isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        if (jumpRequested && isGrounded)
        {
            verticalVelocity = jumpPower;
        }

        jumpRequested = false;

        verticalVelocity += -gravity * Time.deltaTime;

        Vector3 movement = Vector3.up * verticalVelocity * Time.deltaTime;
        characterController.Move(movement);
    }

    private void UpdateGrounded()
    {
        Vector3 rayOrigin = transform.position
            + Vector3.down * (characterController.height * 0.5f - 0.01f);

        isGrounded = Physics.Raycast(
            rayOrigin,
            Vector3.down,
            rayLength,
            groundLayer,
            QueryTriggerInteraction.Ignore
        );

        Debug.DrawRay(
            rayOrigin,
            Vector3.down * rayLength,
            isGrounded ? Color.green : Color.red
        );
    }

    private void OnJumpStarted(InputAction.CallbackContext context)
    {
        jumpRequested = true;
    }
}
