using UnityEngine;

/// <summary>
///　プレイヤーが箱を壊すようにできるスクリプト
/// (押して動かす処理は ItemMove が担当)
/// </summary>
public class PushBox : MonoBehaviour
{
    [SerializeField] private PlayerSize playerSize;
    [SerializeField] private BoxAction boxAction;
    [SerializeField] private GameObject CrateBox;         //壊される対象の箱を設定
    [SerializeField] private Collider PlayerCollider;     //壊す(プレイヤーの当たり判定)を設定
    [SerializeField] private Collider CrateCollider;      //壊される(箱の当たり判定)を設定
    [SerializeField] private Rigidbody PlayerRigidbody;

    ////Unity上では 2*radiusで計算される
    //float radius = 1.5f;

    //BoxCastは boxCastSize * 2で計算される
    Vector3 boxCastSize = new Vector3(1.5f, 0.1f, 0.5f);     //横3,縦0.2,奥行き1のサイズ

    private bool isPush = false;     //箱が押されているか
    private bool canBreak = false;     //中サイズで壊せる状態か
    private bool canWideBreak = false;     //大サイズで広範囲に壊せるか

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

        //プレイヤーの下側からRayをとばして初めに当たったオブジェクトの判定をする(中サイズのみ)
        bool isFirstCrate =
            Physics.Raycast(
                rayOrigin,
                Vector3.down,
                out RaycastHit hit,
                10f
            ) &&
            hit.collider.gameObject == CrateCollider.gameObject;

        //プレイヤーの下側からRayをとばして初めに当たったオブジェクトの判定をする(大サイズのみ)
        bool isFirstWideCrate =
            Physics.BoxCast(
                rayOrigin,
                boxCastSize,
                Vector3.down,
                out hit,
                Quaternion.identity,
                10f
            ) &&
            hit.collider.gameObject == CrateCollider.gameObject;

        //箱が押されていないかつ触れた最初の箱でかつ高さが3m以上かつ中のサイズのときに箱を壊せるようにする
        if (!isPush && isFirstCrate && height >= 3.0f && playerSize.Level == 1)
        {
            canBreak = true;
        }
        //箱が押されていないかつ触れた最初の箱でかつ高さが3m以上かつ大サイズのときに箱を広範囲に壊すことができる
        if (!isPush && isFirstWideCrate && height >= 3.0f && playerSize.Level == 2)
        {
            canWideBreak = true;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // プレイヤーが入ってきたときだけ処理する
        if (collision.gameObject != PlayerCollider)
            return;

        // 中サイズの時対象の箱(1個)だけ壊す
        if (canBreak)
        {
            isPush = true;
            CrateBox.SetActive(false);
            return;
        }

        // 大サイズの時対象の範囲内の箱(3mいない)をある箱も壊す
        if (canWideBreak)
        {
            Collider[] hits = Physics.OverlapBox(
                CrateCollider.bounds.center, // 壊そうとしている箱の中心
                boxCastSize,                  // 半サイズ
                Quaternion.identity
            );

            foreach (Collider hit in hits)
            {
                if (hit.CompareTag("Crate"))
                {
                    Destroy(hit.gameObject);
                }
            }

            isPush = true;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        //プレイヤー以外なら箱を壊せないようにする
        if (collision.gameObject != PlayerCollider)
        {
            canBreak = false;
        }

        //プレイヤー以外なら箱を壊せないようにする
        if (collision.gameObject != PlayerCollider)
        {
            canWideBreak = false;
        }
    }
}