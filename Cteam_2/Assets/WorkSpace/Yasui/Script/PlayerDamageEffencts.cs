using UnityEngine;
using System.Collections;

public class PlayerDamageEffects : MonoBehaviour
{
    [Header("点滅用設定")]
    [SerializeField] private Renderer targetRenderer;
    [SerializeField] private Material damageFlashMaterial;
    [SerializeField] private float DamageInterval = 0.1f;

    private Coroutine DamageCoroutine;
    private Material originalMaterial;

    private void Awake()
    { 
        // 元のマテリアルを保存
        originalMaterial = targetRenderer.material;
    }

    public void StartDamageEffect(float duration)
    {   
        if (DamageCoroutine != null)
        {
            StopCoroutine(DamageCoroutine);
            targetRenderer.material = originalMaterial;
        }

        DamageCoroutine = StartCoroutine(DamageEffect(duration));
    }

    private IEnumerator DamageEffect(float duration)
    {
        float currentTime = 0f;
        float interval = Mathf.Max(DamageInterval, 0.01f);
        bool isDamageColor = false;

        while (currentTime < duration)
        {
            isDamageColor = !isDamageColor;
            targetRenderer.material =
                isDamageColor ? damageFlashMaterial : originalMaterial;

            yield return new WaitForSeconds(interval);
            currentTime += interval;
        }

        // 点滅終了後に元のマテリアルへ戻す
        targetRenderer.material = originalMaterial;
        DamageCoroutine = null;
    }
}