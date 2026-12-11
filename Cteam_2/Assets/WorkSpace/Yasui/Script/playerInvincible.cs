using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class playerInvincible : MonoBehaviour
{
    [SerializeField] private float playerHP;
    [SerializeField] private bool isInvincible;
    [SerializeField] private float curentTime;
    [SerializeField] private float invincibleTime;
    void Start()
    {
        
    }

    void Update()
    {
        //仮にダメージ判定を作る(Enterキー)
        if (Keyboard.current.enterKey.wasPressedThisFrame)
        {
            float currentHP = playerHP;
            if (isInvincible)
            {
                playerHP = currentHP;
            }
            else playerHP--;

            isInvincible = true;
        }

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
