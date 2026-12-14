using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class BoxAction : MonoBehaviour
{
    [SerializeField] private Rigidbody crateRigidbody;
    [SerializeField] private PlayerSize size;

    private void OnCollisionEnter(Collision other)
    {
        // PlayerSize = 0 では箱を押せないようにする
        crateRigidbody.isKinematic = size.Level == 0;
    }
}
