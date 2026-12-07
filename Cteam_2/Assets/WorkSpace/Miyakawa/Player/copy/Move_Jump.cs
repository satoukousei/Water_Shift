    using UnityEngine;
    using UnityEngine.InputSystem;

    public class Move_Jump : MonoBehaviour
    {
        private LayerMask groundLayer;
        private bool isGrounded;
        private bool isJumpHeld;
        private bool isJumpReleased;

        private float currentJumpPower;

    [SerializeField] private Rigidbody rb;

        [Tooltip("ジャンプ用のInputActionを割り当て")]
        [SerializeField] private InputActionReference playerActionRef;

        //[Tooltip("EnumListを割り当て")]
        //[SerializeField] private EnumList_Player playerState;

        [Tooltip("Playerを割り当て")]
        [SerializeField] private GameObject playerModel;

        [Header("ジャンプ設定")]
        [Tooltip("最小ジャンプ力")]
        [SerializeField] private float minJumpPower = 5.0f;

        [Tooltip("最大ジャンプ力")]
        [SerializeField] private float maxJumpPower = 12.0f;

        [Tooltip("ジャンプ力の蓄積速度")]
        [SerializeField] private float jumpChargeSpeed = 10.0f;

        [Tooltip("Rayの長さ")]
        [SerializeField] private float rayLength = 0.2f;

        private void Start()
        {
            groundLayer = LayerMask.GetMask("Ground");
            currentJumpPower = minJumpPower;

        }

        private void OnEnable()
        {
            if (!Application.isPlaying || playerActionRef == null)
            {
                return;
            }

            InputAction action = playerActionRef.action;
            action.started += OnMoveStarted;
            action.canceled += OnMoveCanceled;
            action.Enable();
        }

        private void OnDisable()
        {
            if (playerActionRef == null)
            {
                return;
            }

            InputAction action = playerActionRef.action;
            action.started -= OnMoveStarted;
            action.canceled -= OnMoveCanceled;
            action.Disable();

            isJumpHeld = false;
            isJumpReleased = false;
        }

        private void Update()
        {
            Vector3 rayOrigin = transform.position + new Vector3(0.0f, 0.1f, 0.0f);

            isGrounded = Physics.Raycast(
                rayOrigin,
                Vector3.down,
                rayLength,
                groundLayer);

            Debug.DrawRay(
                rayOrigin,
                Vector3.down * rayLength,
                isGrounded ? Color.green : Color.red);

            OnJump();
        }
        private void OnMoveStarted(InputAction.CallbackContext ctx)
        {
            isJumpHeld = true;
            isJumpReleased = false;
        }
        private void OnMoveCanceled(InputAction.CallbackContext ctx)
        {
            isJumpHeld = false;
            isJumpReleased = true;
        }
        private void OnJump()
        {
            if (rb == null)
            {
                return;
            }

            if (!isGrounded)
            {
                currentJumpPower = minJumpPower;
                isJumpReleased = false;
                return;
            }
            if (isJumpHeld)
            {
                currentJumpPower += jumpChargeSpeed * Time.deltaTime;
                currentJumpPower = Mathf.Clamp(
                    currentJumpPower,
                    minJumpPower,
                    maxJumpPower);
            }
            if (isJumpReleased)
            {
                Vector3 currentVelocity = rb.linearVelocity;
                currentVelocity.y = currentJumpPower;
                rb.linearVelocity = currentVelocity;

                currentJumpPower = minJumpPower;
                isJumpReleased = false;
            }
        }
    }
