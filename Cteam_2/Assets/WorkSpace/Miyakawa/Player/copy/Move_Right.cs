using UnityEngine;
using UnityEngine.InputSystem;

public class Move_Right : MonoBehaviour
{
    [Header("InputActionを割り当て")]
    public InputActionReference playerActionRef;

    [Header("最大移動速度")]
    [SerializeField] private float maxMovePower = 1f;

    [Header("最大速度に到達するまでの時間")]
    [SerializeField] private float accelerationTime = 10.0f;

    [Header("Playerを割り当て")]
    [SerializeField] private GameObject playerModel;

    [SerializeField] private SoundEffectManager soundEffectManager;

    private bool isMoving;
    private float currentMovePower;
    private float minMovePower = 0f;

    private SoundEffectManager.SoundEffectName Move = SoundEffectManager.SoundEffectName.Move;

    private void OnEnable()
    {
        if (!Application.isPlaying) return;

        if (playerActionRef == null) return;

        var action = playerActionRef.action;
        action.started += OnMoveStarted;
        action.canceled += OnMoveCanceled;
        soundEffectManager.OnPlayOneShot(Move);
        action.Enable();
    }

    private void OnDisable()
    {
        isMoving = false;
        if (soundEffectManager != null)
        {
            soundEffectManager.StopMoveSound(this);
        }
        if (playerActionRef == null)
        {
            return;
        }
        var action = playerActionRef.action;
        action.started -= OnMoveStarted;
        action.canceled -= OnMoveCanceled;
        action.Disable();
    }

    private void Update()
    {
        if (!isMoving)
        {
            currentMovePower = 0f;
            minMovePower = 0f;
            return;
        }
        if (playerModel == null)
        {
            return;
        }

        if (accelerationTime <= 0.0f)
        {
            currentMovePower = maxMovePower;
        }
        else
        {
            // 指定した時間で最大速度まで加速します。
            float acceleration = maxMovePower / accelerationTime;

            currentMovePower += acceleration * Time.deltaTime;
            currentMovePower = Mathf.Clamp(
                currentMovePower,
                minMovePower,
                maxMovePower);
        }

        playerModel.transform.position += new Vector3(
            currentMovePower * Time.deltaTime,
            0.0f,
            0.0f);
    }

    private void OnMoveStarted(InputAction.CallbackContext ctx)
    {
        isMoving = true;
        soundEffectManager.StartMoveSound(this);
    }

    private void OnMoveCanceled(InputAction.CallbackContext ctx)
    {
        isMoving = false;
        soundEffectManager.StopMoveSound(this);
    }
}

// 状態変化を条件付けするためのコード
//
//[Tooltip("EnumListを割り当て")]
//[SerializeField] private EnumList_Player playerState;
//
//var state = playerState.CurrentPlayerState;
//if (state == EnumList_Player.PlayerState.Water || state == EnumList_Player.PlayerState.Ice)
//{
// }
