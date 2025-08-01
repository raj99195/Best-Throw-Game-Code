using UnityEngine;
using DG.Tweening;

public class StartManager : MonoBehaviour
{
    public RectTransform rct1;
    public RectTransform rct2;
    public RectTransform logo;

    public float moveAmount = 20f;       // How much it goes up and down
    public float moveDuration = 1f;      // Speed of up/down
    public float scaleDuration = 1f;
    public float scaleAmount = 0.1f;

    void Start()
    {
        // Store starting positions
        float rct1StartY = rct1.anchoredPosition.y;
        float rct2StartY = rct2.anchoredPosition.y;

        // rct1 up/down loop
        rct1.DOAnchorPosY(rct1StartY - moveAmount, moveDuration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);

        // rct2 up/down loop
        rct2.DOAnchorPosY(rct2StartY + moveAmount, moveDuration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);

        // Logo breathing scale
        Vector3 originalScale = logo.localScale;
        Vector3 targetScale = originalScale * (1f + scaleAmount);

        logo.DOScale(targetScale, scaleDuration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);
    }
}
