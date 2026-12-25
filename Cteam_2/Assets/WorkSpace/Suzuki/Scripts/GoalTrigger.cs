using System.Collections;
using UnityEngine;

/// <summary>
/// 【使い方】
/// ・ゴール判定オブジェクト（Trigger Collider 付き）にアタッチします。
/// ・Flower Models に 4 要素（0:待機, 1:①, 2:②, 3:③）を設定します。
/// ・プレイヤーの PlayerSize.Level（0, 1, 2）に応じて、1 / 1→2 / 1→2→3 の順で切り替えます。
///
/// 【目的】
/// ・ゴール到達時のプレイヤーサイズに応じた段階成長演出と、拡大・縮小ポップ演出を再生するためにあります。
/// </summary>
public class GoalTrigger : MonoBehaviour
{
    [Header("プレイヤー参照")]
    [SerializeField] private PlayerSize playerSize;

    [Header("植物モデル設定（0:待機, 1:①, 2:②, 3:③）")]
    [SerializeField] private GameObject[] flowerModels = new GameObject[4];

    [Header("演出タイミング設定")]
    [SerializeField] private float startDelay = 1.0f;          // ゴール到達から最初の成長までの待機時間（1秒）
    [SerializeField] private float stepInterval = 0.5f;        // モデル切り替え間隔（0.5秒）
    [SerializeField] private float popDuration = 0.2f;         // 拡大・縮小演出の時間（0.2秒）
    [SerializeField] private float popScaleMultiplier = 1.25f; // 一瞬大きくなる倍率
    [SerializeField] private float finalDisplayTime = 2.0f;    // 最終段階表示後の待機時間（2秒）

    private Vector3[] initialScales;
    private Coroutine popCoroutine;
    private bool isGoalTriggered = false;

    private void Awake()
    {
        if (playerSize == null)
        {
            playerSize = FindFirstObjectByType<PlayerSize>();
        }

        int count = flowerModels != null ? flowerModels.Length : 0;
        initialScales = new Vector3[count];

        // 各モデルの初期スケールを記憶し、最初は「0（待機）」だけ表示する
        for (int i = 0; i < count; i++)
        {
            if (flowerModels[i] != null)
            {
                initialScales[i] = flowerModels[i].transform.localScale;
                flowerModels[i].SetActive(i == 0);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isGoalTriggered || playerSize == null || flowerModels == null || flowerModels.Length <= 1)
        {
            return;
        }

        PlayerSize hitSize = other.GetComponentInParent<PlayerSize>();
        if (hitSize == null || hitSize != playerSize)
        {
            return;
        }

        isGoalTriggered = true;

        // プレイヤーサイズ(0, 1, 2) に対して、目標段階を (1, 2, 3) に設定
        int targetStage = Mathf.Clamp(playerSize.Level + 1, 1, flowerModels.Length - 1);
        StartCoroutine(PlayGrowthSequence(targetStage));
    }

    private IEnumerator PlayGrowthSequence(int targetStage)
    {
        // 1. ゴール到達から待機（この間は「0」が表示されている）
        if (startDelay > 0.0f)
        {
            yield return new WaitForSeconds(startDelay);
        }

        // 2. 「1」から順番に targetStage（最大3）まで切り替え
        for (int currentStage = 1; currentStage <= targetStage; currentStage++)
        {
            if (flowerModels[currentStage - 1] != null)
            {
                flowerModels[currentStage - 1].SetActive(false);
            }

            GameObject nextModel = flowerModels[currentStage];
            if (nextModel != null)
            {
                nextModel.SetActive(true);
                if (popCoroutine != null)
                {
                    StopCoroutine(popCoroutine);
                }
                popCoroutine = StartCoroutine(AnimatePopScale(nextModel.transform, initialScales[currentStage]));
            }

            if (currentStage < targetStage && stepInterval > 0.0f)
            {
                yield return new WaitForSeconds(stepInterval);
            }
        }

        // 3. 最終段階を表示したまま待機
        if (finalDisplayTime > 0.0f)
        {
            yield return new WaitForSeconds(finalDisplayTime);
        }

        // 4. 演出完了後の処理（最終モデルはそのまま表示し続ける）
        OnGrowthSequenceComplete();
    }

    private IEnumerator AnimatePopScale(Transform target, Vector3 baseScale)
    {
        if (target == null)
        {
            yield break;
        }

        float elapsed = 0.0f;
        float halfDuration = Mathf.Max(0.01f, popDuration * 0.5f);
        Vector3 peakScale = baseScale * popScaleMultiplier;

        while (elapsed < halfDuration)
        {
            if (target == null)
            {
                yield break;
            }
            elapsed += Time.deltaTime;
            target.localScale = Vector3.Lerp(baseScale, peakScale, elapsed / halfDuration);
            yield return null;
        }

        elapsed = 0.0f;
        while (elapsed < halfDuration)
        {
            if (target == null)
            {
                yield break;
            }
            elapsed += Time.deltaTime;
            target.localScale = Vector3.Lerp(peakScale, baseScale, elapsed / halfDuration);
            yield return null;
        }

        target.localScale = baseScale;
        popCoroutine = null;
    }

    private void OnGrowthSequenceComplete()
    {
        // ここにリザルト画面の表示やシーン遷移処理を追加
    }
}