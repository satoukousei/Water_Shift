using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class BoxAction : MonoBehaviour
{
    [SerializeField] private Rigidbody crateRigidbody;
    [SerializeField] private SizeChanger sizeChanger;

    private void OnCollisionEnter(Collision other)
    {
        // PlayerSize = 0 では箱を押せないようにする
        crateRigidbody.isKinematic = sizeChanger.PlayerSize == 0;
    }
}
