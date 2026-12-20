using UnityEngine;

/// <summary>
/// 【使い方】
/// ・敵の子オブジェクト（例: DamageHitBox）にアタッチし、Collider（Is Trigger は自動で ON）を付与します。
/// ・HitCooldown で連続ヒット防止時間を設定します。
/// ・一定サイズ以上で無害化したい場合のみ DisableAtOrAboveLevel を ON にし、HarmlessLevel と PlayerSize を設定します。
///
/// 【目的】
/// ・既存の PlayerDamage.cs（"Damage" タグの Trigger を検知）を変更せず、敵側の Tag 切り替えとクールダウンだけを管理するためにあります。
/// </summary>

[RequireComponent(typeof(Collider))]
public class EnemyDamageHit : MonoBehaviour
{
    private const string DamageTag = "Damage";
    private const string InactiveTag = "Untagged";

    [Header("連携設定")]
    [SerializeField] private PlayerSize playerSize = null;
    [SerializeField] private float hitCooldown = 1.0f;

    [Header("任意：一定サイズ以上で無害化")]
    [SerializeField] private bool disableAtOrAboveLevel = false;
    [SerializeField] private int harmlessLevel = 2;

    private Collider hitCollider = null;
    private float cooldownEndTime = 0.0f;

    private void Awake()
    {
        hitCollider = GetComponent<Collider>();
        hitCollider.isTrigger = true;

        if (playerSize == null)
        {
            playerSize = FindFirstObjectByType<PlayerSize>();
        }

        gameObject.tag = DamageTag;
    }

    private void Update()
    {
        bool inCooldown = Time.time < cooldownEndTime;
        bool harmlessBySize = disableAtOrAboveLevel
            && playerSize != null
            && playerSize.Level >= harmlessLevel;

        string targetTag = (inCooldown || harmlessBySize) ? InactiveTag : DamageTag;
        if (gameObject.tag != targetTag)
        {
            gameObject.tag = targetTag;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (Time.time < cooldownEndTime)
        {
            return;
        }

        if (IsPlayer(other))
        {
            cooldownEndTime = Time.time + hitCooldown;
            gameObject.tag = InactiveTag;
        }
    }

    private bool IsPlayer(Collider other)
    {
        if (other == null)
        {
            return false;
        }

        if (other.GetComponentInParent<PlayerDamage>() != null
            || other.GetComponentInChildren<PlayerDamage>() != null)
        {
            return true;
        }

        if (playerSize != null)
        {
            return other.transform == playerSize.transform
                || other.transform.IsChildOf(playerSize.transform)
                || playerSize.transform.IsChildOf(other.transform);
        }

        return false;
    }
}