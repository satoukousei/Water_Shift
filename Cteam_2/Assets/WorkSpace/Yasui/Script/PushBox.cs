using UnityEngine;

/// <summary>
///　プレイヤーが箱を壊すようにできるスクリプト
/// (押して動かす処理は ItemMove が担当)
/// </summary>
public class PushBox : MonoBehaviour
{
    [SerializeField] private SizeChanger sizeChanger;
    [SerializeField] private BoxAction boxAction;
    [SerializeField] private GameObject CrateBox;         //壊される対象の箱を設定
    [SerializeField] private Collider PlayerCollider;     //壊す(プレイヤーの当たり判定)を設定
    [SerializeField] private Collider CrateCollider;      //壊される(箱の当たり判定)を設定
    [SerializeField] private Rigidbody PlayerRigidbody;

    private bool isPush = false;
    private bool canBreak = false;

    private void Update()
    {

        // 箱の上面からプレイヤーの底面までの高さ
        float height =
            PlayerCollider.bounds.min.y - CrateCollider.bounds.max.y;

        //プレイヤーの下側に作る
        Vector3 rayOrigin = new Vector3(
            PlayerCollider.bounds.center.x,
            PlayerCollider.bounds.min.y + 0.05f,
            PlayerCollider.bounds.center.z
        );

        //プレイヤーの下側からRayをとばして初めに当たったオブジェクトの判定をする
        bool isFirstCrateBelow =
            Physics.Raycast(
                rayOrigin,
                Vector3.down,
                out RaycastHit hit,
                10f
            ) &&
            hit.collider.gameObject == CrateCollider.gameObject;

        //箱が押されていないかつ触れた最初の箱でかつ高さが3m以上かつ中、大のサイズのときに箱を壊せるようにする
        if (!isPush && isFirstCrateBelow && height >= 3.0f && sizeChanger.PlayerSize == 1 ||
            !isPush && isFirstCrateBelow && height >= 3.0f && sizeChanger.PlayerSize == 2)
        {
            canBreak = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        //壊せる状態の時にプレイヤーのコライダーが箱の上面に触れたら箱を壊す
        if (canBreak && other == PlayerCollider)
        {
            isPush = true;
            CrateBox.SetActive(false);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        //プレイヤー以外なら箱を壊せないようにする
        if (other != PlayerCollider)
        {
            canBreak = false;
        }
    }
}