using UnityEngine;

public class PlayerGrowth : MonoBehaviour
{
    [SerializeField] private PlayerSize size;   // Inspectorで設定
    [SerializeField] private int cubesPerLevelUp = 1;

    private int cubeCount = 0;

    private void OnEnable()
    {
        if (size != null)
        {
            size.OnLevelChanged += OnLevelChanged;
        }
    }

    private void OnDisable()
    {
        if (size != null)
        {
            size.OnLevelChanged -= OnLevelChanged;
        }
    }

    // 段階が変わったらカウントをリセット(成長時・縮小時どちらも)
    private void OnLevelChanged(int level)
    {
        cubeCount = 0;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("WaterSphere"))
        {
            return;
        }

        Collect();
        Destroy(other.gameObject);
    }

    private void Collect()
    {
        // 大サイズからは増えない
        if (size.IsMax)
        {
            return;
        }

        cubeCount++;
        if (cubeCount >= cubesPerLevelUp)
        {
            size.GrowUp();
        }
    }
}