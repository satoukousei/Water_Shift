using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 【目的】
///  プレイヤーの行動をまとめています。
/// 【使い方】
///  プレイヤーの移動速度をmoveSpeedで変更することができます。
///  キーボード(A/D)、ゲームパッド(左スティック/十字キー)で左右移動できます。
///  状態変化をさせることができます(仮)。
///  水状態でSpaceを押すことでジャンプできるようにしています(仮)。
///  坂を下ることができます。
///  〇坂の説明
///  ・slideSpeedでプレイヤーが当たったときの坂を下る初速です。
///  ・slideAccelerationでプレイヤーが坂にいる間毎秒その値だけ加速します。
///  ・rotateSpeedで坂から地面に着地したときに毎秒ゆっくり角度を変えられます(数値が少ないほどゆっくり)。
///  ・afterSlideSpeedで地面に着地したときに慣性をつけられます。
///  ・stopSpeedでafterSlideSpeedから毎秒減速します。
/// </summary>

public class PlayerMove : MonoBehaviour
{
    [SerializeField] public Rigidbody rb;
    [SerializeField] private EnumList_Player enumList_Player;
    [SerializeField] private float moveSpeed;
    [SerializeField] private float inertiaMove;
    [SerializeField] private Transform playerRoot;
    [SerializeField] private Transform visualRoot;
    [Header("InputActionAssetControllerを指定")]
    [Header("SE")]
    [SerializeField] private SoundEffectManager soundEffectManager;
    private const float InputDeadzone = 0.2f;
    private Quaternion initialVisualRotation;

    public bool isSlide = false;
    public bool isIce => enumList_Player.CurrentPlayerState == EnumList_Player.PlayerState.Ice;

    // 氷状態に切り替える
    public void IceRbSwitch()
    {
        if (rb != null)
        {
            rb.useGravity = true;

        }
    }

    private void Awake()
    {
        if (playerRoot == null)
        {
            playerRoot = rb != null ? rb.transform : transform;
        }
        if (visualRoot == null)
        {
            visualRoot = transform.Find("model_ice");
        }
        if (visualRoot == null)
        {
            visualRoot = transform;
        }
        initialVisualRotation = visualRoot.rotation;
        Transform playerHierarchyRoot = rb != null ? rb.transform : transform.root;
    }

    private void Update()
    { 
        //キーボード、ゲームパッド入力
        float horizontal = GetHorizontalInput();
        if (Mathf.Abs(horizontal) > 0f)
        {
            Vector3 velocity = rb.linearVelocity;
            velocity.x += inertiaMove * horizontal;
            velocity.x = Mathf.Clamp(velocity.x, -moveSpeed, moveSpeed);
            rb.linearVelocity = velocity;
        }
    }

    //キー、ゲームパッド入力
    private float GetHorizontalInput()
    {
        float horizontal = 0f;

        // キーボード
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.dKey.isPressed)
            {
                horizontal += 1f;
            }
            if (keyboard.aKey.isPressed)
            {
                horizontal -= 1f;
            }
        }

        // ゲームパッド
        Gamepad gamepad = Gamepad.current;
        if (gamepad != null)
        {
            float stick = gamepad.leftStick.x.ReadValue();
            if (Mathf.Abs(stick) >= InputDeadzone)
            {
                horizontal += stick;
            }

            horizontal += gamepad.dpad.x.ReadValue();
        }

        return Mathf.Clamp(horizontal, -1f, 1f);
    }
}
