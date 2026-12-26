using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 効果音（SE）の再生を管理する
/// 複数のAudioSourceを順番に使い回して同時再生に対応する
/// 移動音は専用のAudioSourceでループ再生する
/// </summary>
public class SoundEffectManager : MonoBehaviour
{
    private const int audioSourceCount = 10;
    private const float minVolume = 0f;
    private const float maxVolume = 1f;
    private const float defaultVolume = 1f;

    /// <summary>
    /// 再生できるSEの種類
    /// </summary>
    public enum SoundEffectName
    {
        StageClear,
        Damaged,
        GetWaterdrop,
        ButtonSelecting,
        ButtonDecide,
        Move,
        Jump
    }

    private AudioSource[] audioSources = System.Array.Empty<AudioSource>();

    [SerializeField]
    private AudioClip[] audioClips = System.Array.Empty<AudioClip>();

    private int currentIndex = 0;

    // 各SEごとの音量を管理
    [Range(minVolume, maxVolume)]
    [SerializeField]
    private float[] seVolumes = System.Array.Empty<float>();

    // 移動音のループ再生用
    private AudioSource moveSource;

    // 移動音の再生を要求しているオブジェクト
    private readonly HashSet<Object> moveRequesters = new HashSet<Object>();

    private void Awake()
    {
        Initialize();
    }

    /// <summary>
    /// 再生用のAudioSourceを必要な数だけ生成する（2回目以降は何もしない）
    /// Awakeより先に呼ばれた場合にも対応する
    /// </summary>
    private void Initialize()
    {
        if (moveSource != null) return;

        audioSources = new AudioSource[audioSourceCount];
        for (int i = 0; i < audioSourceCount; i++)
        {
            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            audioSources[i] = source;
        }

        moveSource = gameObject.AddComponent<AudioSource>();
        moveSource.playOnAwake = false;
        moveSource.loop = true;
    }

    /// <summary>
    /// 指定したSEを一度だけ再生する
    /// </summary>
    /// <param name="seNum">再生するSEの種類</param>
    public void OnPlayOneShot(SoundEffectName seNum)
    {
        Initialize();

        AudioSource source = GetFreeAudioSource();

        // 個別音量で再生
        float volume = seVolumes[(int)seNum];
        source.PlayOneShot(audioClips[(int)seNum], volume);
    }

    /// <summary>
    /// 移動音のループ再生を開始する
    /// </summary>
    /// <param name="requester">再生を要求するオブジェクト</param>
    public void StartMoveSound(Object requester)
    {
        Initialize();

        moveRequesters.Add(requester);
        if (moveSource.isPlaying) return;

        moveSource.clip = audioClips[(int)SoundEffectName.Move];
        moveSource.volume = seVolumes[(int)SoundEffectName.Move];
        moveSource.Play();
    }

    /// <summary>
    /// 移動音の要求を取り下げ、要求がなくなれば停止する
    /// </summary>
    /// <param name="requester">再生を要求したオブジェクト</param>
    public void StopMoveSound(Object requester)
    {
        moveRequesters.Remove(requester);
        if (moveRequesters.Count == 0 && moveSource != null)
        {
            moveSource.Stop();
        }
    }

    /// <summary>
    /// 使われていないAudioSourceを選んで返す
    /// </summary>
    /// <returns>再生に使うAudioSource</returns>
    private AudioSource GetFreeAudioSource()
    {
        int startIndex = currentIndex;

        while (audioSources[currentIndex].isPlaying)
        {
            currentIndex = (currentIndex + 1) % audioSources.Length;
            if (currentIndex == startIndex)
            {
                break;
            }
        }

        AudioSource source = audioSources[currentIndex];
        currentIndex = (currentIndex + 1) % audioSources.Length;
        return source;
    }

    /// <summary>
    /// Inspectorで配列サイズを自動調整する
    /// </summary>
    private void OnValidate()
    {
        int enumLength = System.Enum.GetValues(typeof(SoundEffectName)).Length;
        if (seVolumes != null && seVolumes.Length == enumLength)
        {
            return;
        }

        float[] newVolumes = new float[enumLength];
        for (int i = 0; i < enumLength; i++)
        {
            newVolumes[i] = (seVolumes != null && i < seVolumes.Length) ? seVolumes[i] : defaultVolume;
        }

        seVolumes = newVolumes;
    }
}