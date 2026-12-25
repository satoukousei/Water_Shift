using UnityEngine;
using UnityEngine.UI;

public class ScaleUpButton : MonoBehaviour
{
    [Header("MenuSelector‚ðŽw’è")]
    [SerializeField] private MenuSelector menuSelector;

    [Header("ƒ{ƒ^ƒ“‰æ‘œ")]
    [SerializeField] private Image[] buttonImages;

    [Header("‘I‘ð’†‚ÌŠg‘å”{—¦")]
    [SerializeField] private float selectedScale = 1.1f;

    private Vector3[] originalScales;
    private int previousIndex = -1;

    private void Awake()
    {
        if (buttonImages == null)
        {
            return;
        }

        originalScales = new Vector3[buttonImages.Length];

        for (int i = 0; i < buttonImages.Length; i++)
        {
            if (buttonImages[i] != null)
            {
                originalScales[i] =
                    buttonImages[i].rectTransform.localScale;
            }
        }
    }

    private void Update()
    {
        if (menuSelector == null ||
            buttonImages == null ||
            buttonImages.Length == 0)
        {
            return;
        }

        int currentIndex = menuSelector.MenuCurrentIndex;

        if (currentIndex == previousIndex)
        {
            return;
        }

        previousIndex = currentIndex;
        UpdateButtonScales(currentIndex);
    }

    private void UpdateButtonScales(int selectedIndex)
    {
        for (int i = 0; i < buttonImages.Length; i++)
        {
            if (buttonImages[i] == null)
            {
                continue;
            }

            RectTransform rectTransform =
                buttonImages[i].rectTransform;

            if (i == selectedIndex)
            {
                rectTransform.localScale =
                    originalScales[i] * selectedScale;
            }
            else
            {
                rectTransform.localScale =
                    originalScales[i];
            }
        }
    }
}
