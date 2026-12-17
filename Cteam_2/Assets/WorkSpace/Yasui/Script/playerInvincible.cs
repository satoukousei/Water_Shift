using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class playerInvincible : MonoBehaviour
{
    [Header("無敵用設定")]
    [SerializeField] private float playerHP;
    [SerializeField] private bool isInvincible;
    [SerializeField] private float curentTime;
    [SerializeField] public float invincibleTime;

    void Update()
    {
        Invincible();
    }

    public void Invincible()
    {
        //無敵時間の処理
        if (isInvincible)
        {
            curentTime += Time.deltaTime;

            if (curentTime >= invincibleTime)
            {
                isInvincible = false;
                curentTime = 0;
            }
        }
    }
}
