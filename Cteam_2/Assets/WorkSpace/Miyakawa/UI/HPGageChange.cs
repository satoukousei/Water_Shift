using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class HPGageChange : MonoBehaviour
{
    [Header("変更前の画像")]
    [SerializeField] private GameObject targetSprite1;
    [SerializeField] private GameObject targetSprite2;
    [SerializeField] private GameObject targetSprite3;

    [Header("変更後の画像")]
    [SerializeField] private Sprite nextSprite;

    [Header("取得対象のタグ")]
    [SerializeField] private string itemTag = "WaterSphere";

    private Image image1;
    private Image image2;
    private Image image3;

    private int waterSphereCount;

    private void Awake()
    {
        image1 = GetImage(targetSprite1);
        image2 = GetImage(targetSprite2);
        image3 = GetImage(targetSprite3);
    }

    private void Update()
    {
        // デバッグが不要になったら、この1行をコメントアウトする
        HandleDebugInput();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag(itemTag))
        {
            return;
        }

        AcquireItem();
    }

    private void AcquireItem()
    {
        waterSphereCount++;
        ChangeImage(waterSphereCount);
    }

    private void ChangeImage(int count)
    {
        switch (count)
        {
            case 1:
                ChangeImage(image1);
                break;

            case 2:
                ChangeImage(image2);
                break;

            case 3:
                ChangeImage(image3);
                break;
        }
    }

    private void ChangeImage(Image targetImage)
    {
        if (targetImage == null ||
            nextSprite == null)
        {
            return;
        }

        targetImage.sprite = nextSprite;
    }

    private Image GetImage(GameObject targetObject)
    {
        if (targetObject == null)
        {
            return null;
        }

        return targetObject.GetComponent<Image>();
    }

    #region デバッグ用

    private void HandleDebugInput()
    {
        if (Keyboard.current == null)
        {
            return;
        }

        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            AcquireItem();
        }
    }

    #endregion
}