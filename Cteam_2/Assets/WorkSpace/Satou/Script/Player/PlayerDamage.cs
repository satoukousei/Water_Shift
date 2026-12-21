using UnityEngine;

public class PlayerDamage : MonoBehaviour
{
    [SerializeField] private PlayerSize size;   // Inspectorで設定
    [SerializeField] private float invincibleTime = 1.0f;
    [SerializeField] private PlayerFallPoint playerFallPoint;

    //追加
   // [SerializeField] PlayerDamageEffects playerDamageEffects;
    [SerializeField] private float invinciDamageDuration = 2f;
    //ここまで

    private float invincibleTimer = 0f;

    private void Update()
    {
        if (invincibleTimer > 0f)
        {
            invincibleTimer -= Time.deltaTime;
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
    }

    private void Die()
    {
        Debug.Log("Game Over");
        playerFallPoint.PlayerSpawn(this.gameObject);
    }
}