using System;
using UnityEngine;

public class PlayerSize : MonoBehaviour
{
    [Header("サイズ設定 (小, 中, 大)")]
    [SerializeField] private float[] sizeMultipliers = { 1.0f, 1.5f, 2.0f };
    [SerializeField] private SoundEffectManager soundEffectManager;

    private Vector3 baseScale;

    public int Level { get; private set; } = 0;
    public int MaxLevel => sizeMultipliers.Length - 1;
    public bool IsMax => Level >= MaxLevel;
    public bool IsMin => Level <= 0;

    private SoundEffectManager.SoundEffectName GetWaterdrop = SoundEffectManager.SoundEffectName.GetWaterdrop;

    // 段階が変わったときに通知(UI更新などにも使える)
    public event Action<int> OnLevelChanged;

    private void Awake()
    {
        baseScale = transform.localScale;
        ApplySize();
    }

    // 大きくする(最大なら何もしない)
    public bool GrowUp()
    {
        if (IsMax)
        {
            return false;
        }

        Level++;
        ApplySize();
        soundEffectManager.OnPlayOneShot(GetWaterdrop);
        return true;
    }

    // 小さくする(最小なら何もしない)
    public bool Shrink()
    {
        if (IsMin)
        {
            return false;
        }

        Level--;
        ApplySize();
        return true;
    }

    private void ApplySize()
    {
        transform.localScale = baseScale * sizeMultipliers[Level];
        OnLevelChanged?.Invoke(Level);
    }
}