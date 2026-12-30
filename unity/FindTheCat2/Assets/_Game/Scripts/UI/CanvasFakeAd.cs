using System;
using DG.Tweening;
using UnityEngine;

// Quang cao gia, chi dung khi chua gan SDK that
public class CanvasFakeAd : UICanvas
{
    [SerializeField] private RectTransform fill;

    // chay thanh cho day roi goi onDone
    public void OnInit(float second, Action onDone)
    {
        fill.DOKill();
        fill.anchorMax = new Vector2(0f, 1f);
        fill.DOAnchorMax(Vector2.one, second).SetEase(Ease.Linear).SetLink(gameObject).OnComplete(() =>
        {
            Close(0f);
            onDone?.Invoke();
        });
    }

    // khong cho dong giua chung
    public override void OnBackButton()
    {
    }
}
