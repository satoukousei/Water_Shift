using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 【使い方】
/// ・風エリア（Trigger Collider を設定したオブジェクト）にアタッチして使用します。
/// ・インスペクターから PlayerSize（および左右の風向き・強さ・スロー率）を設定してください。
/// 
/// 【目的】
/// ・WaterMove.cs を変更せずに、PlayerSize の Level（0:小, 1:中, 2:大）と左右の風向きに応じて
///   押し戻し・移動スロー制限・影響なしを制御するためにあります。
/// </summary>
public class WindArea : MonoBehaviour
{
    private const int SmallSizeLevel = 0;
    private const int MediumSizeLevel = 1;
    private const int LargeSizeLevel = 2;
    private const float InputDeadzone = 0.2f;

    public enum WindHorizontalDirection
    {
        Left = -1,
        Right = 1
    }

    [Header("プレイヤー参照")]
    [SerializeField] private PlayerSize playerSize = null;
    [SerializeField] private float playerMoveSpeed = 5.0f;

    [Header("風の設定")]
    [SerializeField] private WindHorizontalDirection windDirectionType = WindHorizontalDirection.Left;
    [SerializeField] private Vector3 windDirection = new Vector3(-1.0f, 0.0f, 0.0f);
    [Tooltip("小サイズ(0)が風に押し戻される速さ（移動速度より大きめにすると逆らえなくなります）")]
    [SerializeField] private float smallPushSpeed = 6.5f;
    [Tooltip("中サイズ(1)で移動入力中に減速させる割合（0.0〜1.0：0.6なら6割減速）")]
    [SerializeField][Range(0.0f, 1.0f)] private float mediumSlowAmount = 0.65f;
    [Tooltip("中サイズ(1)で入力していないときにも風方向へわずかに流す速さ（0なら入力時のみ減速）")]
    [SerializeField] private float mediumIdleDriftSpeed = 0.0f;

    private bool isInsideWindArea = false;

    
    private void Awake()
    {
        
    }

    /// <summary>
    /// インスペクター変更時に左右方向と windDirection を同期します
    /// </summary>
    private void OnValidate()
    {
        SyncWindDirectionFromEnum();
        mediumSlowAmount = Mathf.Clamp01(mediumSlowAmount);
    }

    /// <summary>
    /// 風エリア滞在中、サイズ段階に応じた風効果を適用します
    /// </summary>
    private void Update()
    {
        if (!isInsideWindArea || playerSize == null)
        {
            return;
        }

        int sizeLevel = playerSize.Level;

        if (sizeLevel <= SmallSizeLevel)
        {
            ApplySmallWindEffect();
        }
        else if (sizeLevel == MediumSizeLevel)
        {
            ApplyMediumWindEffect();
        }
        else if (sizeLevel >= LargeSizeLevel)
        {
            // 大サイズ(2)は風の影響を受けない
        }
    }

    /// <summary>
    /// 無効化時に内部状態をリセットします
    /// </summary>
    private void OnDisable()
    {
        isInsideWindArea = false;
    }

    /// <summary>
    /// プレイヤーが風エリアに入ったときの処理を行います
    /// </summary>
    /// <param name="other">侵入したコライダー</param>
    private void OnTriggerEnter(Collider other)
    {
        if (IsTargetPlayer(other))
        {
            isInsideWindArea = true;
        }
    }

    /// <summary>
    /// プレイヤーが風エリアに留まっている間の状態を維持します
    /// </summary>
    /// <param name="other">滞在中のコライダー</param>
    private void OnTriggerStay(Collider other)
    {
        if (IsTargetPlayer(other))
        {
            isInsideWindArea = true;
        }
    }

    /// <summary>
    /// プレイヤーが風エリアから出たときの処理を行います
    /// </summary>
    /// <param name="other">退出したコライダー</param>
    private void OnTriggerExit(Collider other)
    {
        if (IsTargetPlayer(other))
        {
            isInsideWindArea = false;
        }
    }

    /// <summary>
    /// Wind Direction Type から左右のベクトルを反映します
    /// </summary>
    private void SyncWindDirectionFromEnum()
    {
        float xSign = (float)windDirectionType;
        windDirection = new Vector3(xSign, windDirection.y, windDirection.z);
    }

    /// <summary>
    /// 対象のプレイヤーオブジェクトかを判定します
    /// </summary>
    /// <param name="other">判定対象のコライダー</param>
    /// <returns>対象プレイヤーならtrue</returns>
    private bool IsTargetPlayer(Collider other)
    {
        if (other == null || playerSize == null)
        {
            return false;
        }

        return other.gameObject == playerSize.gameObject
            || other.transform.IsChildOf(playerSize.transform)
            || playerSize.transform.IsChildOf(other.transform);
    }

    /// <summary>
    /// 移動対象の Transform を取得します
    /// </summary>
    /// <returns>移動対象 Transform</returns>
    private Transform GetMoveTargetTransform()
    {
        if (playerSize == null)
        {
            return null;
        }

        return playerSize.transform.parent != null ? playerSize.transform.parent : playerSize.transform;
    }

    /// <summary>
    /// 小サイズ(0)時に風方向へ押し戻します
    /// </summary>
    private void ApplySmallWindEffect()
    {
        Transform moveTarget = GetMoveTargetTransform();
        if (moveTarget == null)
        {
            return;
        }

        Vector3 pushDir = GetEffectiveWindDirection();
        moveTarget.position += pushDir * (smallPushSpeed * Time.deltaTime);
    }

    /// <summary>
    /// 中サイズ(1)時に移動スロー制限（および任意の微弱な風圧）を適用します
    /// </summary>
    private void ApplyMediumWindEffect()
    {
        Transform moveTarget = GetMoveTargetTransform();
        if (moveTarget == null)
        {
            return;
        }

        float horizontalInput = GetHorizontalInput();
        if (Mathf.Abs(horizontalInput) > InputDeadzone)
        {
            float slowDeltaX = -horizontalInput * playerMoveSpeed * mediumSlowAmount * Time.deltaTime;
            moveTarget.position += new Vector3(slowDeltaX, 0.0f, 0.0f);
        }

        if (mediumIdleDriftSpeed > 0.0f)
        {
            Vector3 pushDir = GetEffectiveWindDirection();
            moveTarget.position += pushDir * (mediumIdleDriftSpeed * Time.deltaTime);
        }
    }

    /// <summary>
    /// コントローラーおよびキーボードから左右入力値を取得します
    /// </summary>
    /// <returns>-1.0f〜1.0fの左右入力値</returns>
    private float GetHorizontalInput()
    {
        float horizontalInput = 0.0f;

        if (Gamepad.current != null)
        {
            float stickX = Gamepad.current.leftStick.x.ReadValue();
            float dpadX = Gamepad.current.dpad.x.ReadValue();
            horizontalInput = Mathf.Abs(stickX) > Mathf.Abs(dpadX) ? stickX : dpadX;
        }

        if (Mathf.Abs(horizontalInput) <= InputDeadzone && Keyboard.current != null)
        {
            if (Keyboard.current.dKey.isPressed)
            {
                horizontalInput = 1.0f;
            }
            else if (Keyboard.current.aKey.isPressed)
            {
                horizontalInput = -1.0f;
            }
        }

        return Mathf.Clamp(horizontalInput, -1.0f, 1.0f);
    }

    /// <summary>
    /// 現在の左右設定・ベクトルから正規化された押し戻し方向を取得します
    /// </summary>
    /// <returns>正規化された進行方向ベクトル</returns>
    private Vector3 GetEffectiveWindDirection()
    {
        if (windDirection.sqrMagnitude > 0.0001f)
        {
            return windDirection.normalized;
        }

        return new Vector3((float)windDirectionType, 0.0f, 0.0f);
    }
}