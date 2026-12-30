using System.Collections;
using DG.Tweening;
using UnityEngine;

public class CanvasSplash : UICanvas
{
    private const float MIN_SECOND = 0.9f;

    [SerializeField] private CanvasGroup group;
    [SerializeField] private RectTransform fill;

    // chay thanh nap toi khi day
    public IEnumerator CoLoad()
    {
        group.alpha = 1f;
        fill.anchorMax = new Vector2(0f, 1f);
        yield return fill.DOAnchorMax(Vector2.one, MIN_SECOND).SetEase(Ease.InOutSine).SetLink(gameObject).WaitForCompletion();
    }

    // mo dan roi moi tat han
    public override void Close(float time)
    {
        group.DOFade(0f, time).SetLink(gameObject);
        base.Close(time);
    }
}
