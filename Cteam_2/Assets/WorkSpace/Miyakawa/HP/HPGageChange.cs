using UnityEngine;

public class HPGageChange : MonoBehaviour
{
    [Header("変更前の画像")]
    [SerializeField] private GameObject targetSprite0;
    [SerializeField] private GameObject targetSprite1;
    [SerializeField] private GameObject targetSprite2;

    [Header("変更後の画像")]
    [SerializeField] private Sprite nextSprite;

    [Header("取得対象のタグ")]
    [SerializeField] private string itemTag = "WaterSphere";

    private int waterSphereCount;

    private void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag(itemTag))
        {
            return;
        }

        waterSphereCount++;

        ChangeSprite(waterSphereCount);
    }

    private void ChangeSprite(int count)
    {
        switch (count)
        {
            case 1:
                ChangeSpriteRenderer(targetSprite0);
                break;

            case 2:
                ChangeSpriteRenderer(targetSprite1);
                break;

            case 3:
                ChangeSpriteRenderer(targetSprite2);
                break;
        }
    }

    private void ChangeSpriteRenderer(GameObject targetObject)
    {
        if (targetObject == null ||
            nextSprite == null)
        {
            return;
        }

        SpriteRenderer spriteRenderer =
            targetObject.GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = nextSprite;
        }
    }
}
