using UnityEngine;

public class BoxNoInertiaMove : MonoBehaviour
{
    [SerializeField] private Rigidbody CrateRb;
    
    //固定位置
    private Vector3 FixedPosition;
    //固定フラグ
    bool isFixed = false;

    void Update()
    {
        //固定フラグが立つと位置を固定させる
        if (isFixed)
        {
            Vector3 CurrentPosition = CrateRb.position;

            CurrentPosition.x = FixedPosition.x;
            CurrentPosition.z = FixedPosition.z;

            CrateRb.position = CurrentPosition;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        //Groundタグについていたら
        if (collision.gameObject.CompareTag("Ground"))
        {
            isFixed = false;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        //Groundタグから離れたら
        if (collision.gameObject.CompareTag("Ground"))
        {
            //位置保存
            FixedPosition = transform.position;
            isFixed = true;
        }
    }
}
