using UnityEngine;

/// <summary>
/// プレイヤーが落下した際にダメージを与え、プレイヤーを設定した位置に戻す処理を行う
/// </summary>
public class PlayerFallPoint : MonoBehaviour
{
    /// <summary>
    /// プレイヤーの復活地点を設定させる
    /// </summary>
    [SerializeField, Header("プレイヤー落下時の復活ポイント")]
    private Transform spawnPosition = null;

    /// <summary>
    /// プレイヤーのRigidbodyをアタッチ、落下時の速度を初期化用
    /// RigidbodyがNullの場合でもスポーンは可能
    /// </summary>
    [SerializeField, Header("プレイヤーRigidbody")]
    private Rigidbody playerRigidbody = null;

    [SerializeField, Header("プレイヤーが最小であるときのint")]
    private int playerMinLevel = 0;

    private PlayerSize playerSize = null;

    /// <summary>
    /// 接触したオブジェクトがPlayerTagを所持している場合設定された場所に処理を行う
    /// </summary>

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            playerRigidbody = other.GetComponent<Rigidbody>();
            playerSize = other.GetComponent<PlayerSize>();

            if(playerSize == null)
            {
#if UNITY_EDITOR
                Debug.LogWarning("プレイヤーの状態を取得できませんでした");
#endif
                return;
            }

            if(playerSize.Level > playerMinLevel)
            {
                spawnPlayer(other.gameObject);
            }

            //ここにHPを管理している場所にダメージ判定を送る関数を差し込む
            
        }
    }

    /// <summary>
    /// プレイヤー速度を初期化し、設定された場所にプレイヤーをスポーンさせます
    /// </summary>
    /// <param name="player">プレイヤーオブジェクト</param>
    private void spawnPlayer(GameObject player)
    {
        if(playerRigidbody != null)
        {
            playerRigidbody.angularVelocity = Vector3.zero;
            playerRigidbody.linearVelocity = Vector3.zero;
        }
        player.transform.position = spawnPosition.position;
    }
}
