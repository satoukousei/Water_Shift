using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerDamage : MonoBehaviour
{
    [SerializeField] private PlayerSize size;   
    [SerializeField] private float invincibleTime = 1.0f;
    [SerializeField] private PlayerFallPoint playerFallPoint;

    //追加
   // [SerializeField] PlayerDamageEffects playerDamageEffects;
    [SerializeField] private float invinciDamageDuration = 2f;
    //ここまで

    [Header("ノックバック")]
    [SerializeField] private Rigidbody rb;                   
    [SerializeField] private float knockbackPower = 6f;     
    [SerializeField] private float knockbackUpPower = 3f;     
    [SerializeField] private float knockbackDuration = 0.3f;

    [SerializeField] private SoundEffectManager soundEffectManager;


    public bool IsKnockback => knockbackTimer > 0f;

    [Header("左右の入力(Moveスクリプトと同じものを設定)")]
    [SerializeField] private InputActionReference moveLeftAction;
    [SerializeField] private InputActionReference moveRightAction;

    private float lastInputX = 1f;  
    private float invincibleTimer = 0f;
    private float knockbackTimer = 0f;

    private SoundEffectManager.SoundEffectName Damage = SoundEffectManager.SoundEffectName.Damaged;

    private void OnEnable()
    {
        if (moveLeftAction != null) moveLeftAction.action.started += OnLeftInput;
        if (moveRightAction != null) moveRightAction.action.started += OnRightInput;
    }

    private void OnDisable()
    {
        if (moveLeftAction != null) moveLeftAction.action.started -= OnLeftInput;
        if (moveRightAction != null) moveRightAction.action.started -= OnRightInput;
    }

    private void OnLeftInput(InputAction.CallbackContext ctx)
    {
        lastInputX = -1f;
    }

    private void OnRightInput(InputAction.CallbackContext ctx)
    {
        lastInputX = 1f;
    }

    private void Update()
    {
        if (invincibleTimer > 0f)
        {
            invincibleTimer -= Time.deltaTime;
        }

        if (knockbackTimer > 0f)
        {
            knockbackTimer -= Time.deltaTime;
        }
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Damage"))
        {
            //追加
         //  playerDamageEffects.StartDamageEffect(invincibleTime);
            //ここまで
            TakeDamage();
        }
    }

    private void TakeDamage()
    {
        if (invincibleTimer > 0f)
        {
            return;
        }

        if (size.IsMin)
        {
            Die();
            return;
        }

        size.Shrink();
        invincibleTimer = invincibleTime;
        soundEffectManager.OnPlayOneShot(Damage);
        Knockback();
    }

    private void Knockback()
    {
        // 最後に入力した向きの反対へ飛ばす
        Vector3 direction = lastInputX > 0f ? Vector3.left : Vector3.right;

        Vector3 force = direction * knockbackPower + Vector3.up * knockbackUpPower;
        if (rb == null)
        {
            Debug.LogWarning("Rigidbodyが未設定なのでノックバックできません", this);
            return;
        }

        rb.AddForce(force, ForceMode.VelocityChange);
        knockbackTimer = knockbackDuration;
    }

    private void Die()
    {
        Debug.Log("Game Over");
        playerFallPoint.PlayerSpawn(this.gameObject);
    }
}