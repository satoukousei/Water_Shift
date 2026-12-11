using UnityEngine;
using UnityEngine.InputSystem;

public class SizeChanger : MonoBehaviour
{
    [SerializeField] public int PlayerSize = 0;
    [SerializeField] private Rigidbody crateRigidbody;

    //PlayerSize = 0 のときはtrue、それ以外はfalseにする
    public bool canPush = false;

    void Update()
    {
        //プレイヤーのサイズ変更(仮)
        if (PlayerSize == 0)
        {
            transform.localScale = Vector3.one * 0.7f;
            canPush = true;
        }
        else if (PlayerSize == 1)
        {
            transform.localScale = Vector3.one;
            canPush = false;
        }
        else if (PlayerSize == 2)
        {
            transform.localScale = Vector3.one * 1.3f;
            canPush = false;
        }

        //PlayerSizeの変更(仮)
        if (Keyboard.current.digit0Key.wasPressedThisFrame)
        {
            PlayerSize = 0;
        }
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            PlayerSize = 1;
        }
        if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            PlayerSize = 2;
        }
    }
}
