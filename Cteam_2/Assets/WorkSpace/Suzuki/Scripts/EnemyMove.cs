using UnityEngine;
using UnityEngine.Splines;

/// <summary>
/// 【使い方】
/// ・敵本体（Rigidbody と物理衝突用 Collider [Is Trigger OFF] を持つオブジェクト）にアタッチします。
/// ・Inspector で MoveEnum（Horizontal / Vertical / WaveSpline / Idle）、Speed、MoveTiles、TileSize を設定します。
/// ・Horizontal / Vertical を使う場合は WallLayer と WallCheckDist を設定し、必要に応じて RayOriginOffset で Ray の高さを調整します。
/// ・WaveSpline を使う場合は SplineContainer を割り当て、LoopSpline を設定します（Rigidbody は自動で Kinematic / 重力OFF に切り替わります）。
///
/// 【目的】
/// ・敵の移動制御を独立させ、当たり判定やダメージ処理との競合（すり抜け・停止・Spline座標ズレ）を防ぐためにあります。
/// </summary>

public enum MoveEnum
{
    Horizontal,
    Vertical,
    WaveSpline,
    Idle
}

[RequireComponent(typeof(Rigidbody))]
public class EnemyMove : MonoBehaviour
{
    private const float MinSplineLength = 0.0001f;
    private const float RightYawAngle = 90.0f;
    private const float LeftYawAngle = -90.0f;

    [Header("移動パターン")]
    [SerializeField] private MoveEnum moveEnum = MoveEnum.Horizontal;
    [SerializeField] private float speed = 2.0f;
    [SerializeField] private float moveTiles = 5.0f;
    [SerializeField] private float tileSize = 1.0f;

    [Header("壁判定（左右・上下）")]
    [SerializeField] private LayerMask wallLayer = 0;
    [SerializeField] private float wallCheckDist = 0.6f;
    [SerializeField] private Vector3 rayOriginOffset = Vector3.zero;

    [Header("Spline移動")]
    [SerializeField] private SplineContainer splineContainer = null;
    [SerializeField] private bool loopSpline = true;

    private Rigidbody rb = null;
    private Vector3 segmentStartPos = Vector3.zero;
    private int direction = 1;
    private float splineProgress = 0.0f;
    private float cachedSplineLength = 0.0f;
    private bool defaultUseGravity = true;
    private bool defaultIsKinematic = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        segmentStartPos = transform.position;

        defaultUseGravity = rb.useGravity;
        defaultIsKinematic = rb.isKinematic;
        rb.constraints = RigidbodyConstraints.FreezeRotation;

        RecalculateSplineLength();
    }

    private void Start()
    {
        ApplyPhysicsMode();
        segmentStartPos = transform.position;
    }

    private void OnValidate()
    {
        speed = Mathf.Max(0.0f, speed);
        moveTiles = Mathf.Max(0.0f, moveTiles);
        tileSize = Mathf.Max(0.01f, tileSize);
        wallCheckDist = Mathf.Max(0.0f, wallCheckDist);
        RecalculateSplineLength();
    }

    private void FixedUpdate()
    {
        switch (moveEnum)
        {
            case MoveEnum.Horizontal:
                MoveHorizontal();
                break;
            case MoveEnum.Vertical:
                MoveVertical();
                break;
            case MoveEnum.WaveSpline:
                MoveWaveSpline();
                break;
            case MoveEnum.Idle:
                rb.linearVelocity = new Vector3(0.0f, rb.linearVelocity.y, 0.0f);
                break;
        }
    }

    private void ApplyPhysicsMode()
    {
        if (moveEnum == MoveEnum.WaveSpline)
        {
            rb.useGravity = false;
            rb.isKinematic = true;
            rb.constraints = RigidbodyConstraints.FreezeRotation;
        }
        else if (moveEnum == MoveEnum.Vertical)
        {
            rb.useGravity = false;
            rb.isKinematic = defaultIsKinematic;
            rb.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotation;
        }
        else
        {
            rb.useGravity = defaultUseGravity;
            rb.isKinematic = defaultIsKinematic;
            rb.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotation;
        }
    }

    private void MoveHorizontal()
    {
        float maxDistance = moveTiles * tileSize;
        Vector3 origin = transform.position + rayOriginOffset;
        Vector3 dir = Vector3.right * direction;

        bool hitWall = wallCheckDist > 0.0f && Physics.Raycast(origin, dir, wallCheckDist, wallLayer);
        float traveled = (transform.position.x - segmentStartPos.x) * direction;
        bool reached = maxDistance > 0.0f && traveled >= maxDistance;

        if (hitWall || reached)
        {
            direction *= -1;
            segmentStartPos = transform.position;
            float yaw = direction > 0 ? RightYawAngle : LeftYawAngle;
            transform.rotation = Quaternion.Euler(0.0f, yaw, 0.0f);
        }

        rb.linearVelocity = new Vector3(direction * speed, rb.linearVelocity.y, 0.0f);
    }

    private void MoveVertical()
    {
        float maxDistance = moveTiles * tileSize;
        Vector3 origin = transform.position + rayOriginOffset;
        Vector3 dir = Vector3.up * direction;

        bool hitWall = wallCheckDist > 0.0f && Physics.Raycast(origin, dir, wallCheckDist, wallLayer);
        float traveled = (transform.position.y - segmentStartPos.y) * direction;
        bool reached = maxDistance > 0.0f && traveled >= maxDistance;

        if (hitWall || reached)
        {
            direction *= -1;
            segmentStartPos = transform.position;
        }

        rb.linearVelocity = new Vector3(0.0f, direction * speed, 0.0f);
    }

    private void MoveWaveSpline()
    {
        if (splineContainer == null)
        {
            return;
        }

        if (cachedSplineLength <= MinSplineLength)
        {
            RecalculateSplineLength();
            if (cachedSplineLength <= MinSplineLength)
            {
                return;
            }
        }

        splineProgress += (speed * direction / cachedSplineLength) * Time.fixedDeltaTime;

        if (loopSpline)
        {
            if (splineProgress >= 1.0f)
            {
                splineProgress = 1.0f;
                direction = -1;
            }
            else if (splineProgress <= 0.0f)
            {
                splineProgress = 0.0f;
                direction = 1;
            }
        }
        else
        {
            splineProgress = Mathf.Clamp01(splineProgress);
        }

        Vector3 localPos = splineContainer.EvaluatePosition(splineProgress);
        Vector3 worldPos = splineContainer.transform.TransformPoint(localPos);
        Vector3 targetPos = worldPos;

        if (rb.isKinematic)
        {
            rb.MovePosition(targetPos);
        }
        else
        {
            transform.position = targetPos;
        }
    }

    private void RecalculateSplineLength()
    {
        cachedSplineLength = splineContainer != null ? splineContainer.CalculateLength() : 0.0f;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Vector3 origin = transform.position + rayOriginOffset;
        Vector3 dir = (moveEnum == MoveEnum.Vertical) ? Vector3.up * direction : Vector3.right * direction;
        Gizmos.DrawLine(origin, origin + dir * wallCheckDist);
    }
}
