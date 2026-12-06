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

    // Update is called once per frame
    void Update()
    {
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
