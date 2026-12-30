using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

// Vat vua tim: nay ra khoi canh nguyen con roi bay cong ve o dem
public class FoundFly : UIUnit
{
    public const float POP_SECOND = 0.48f;
    public const float LAST_POP_SECOND = 1.5f;               // con cuoi bay ra giua man hinh truoc
    public const float FLY_SECOND = 0.43f;
    private const float END_SIZE = 76f;

    [SerializeField] private Image image;
    private Sequence sequence;

    // startScale: ti le giua co dang thay trong canh va co luc bat ra
    public void Play(Sprite sprite, Vector2 from, Vector2 size, float startScale, bool isFlip, Vector2 target, Vector2? center, Action onArrive)
    {
        image.sprite = sprite;
        Place(from, size);
        image.rectTransform.localScale = new Vector3(isFlip ? -1f : 1f, 1f, 1f);
        Rect.localScale = Vector3.one * startScale;
        sequence = DOTween.Sequence().OnComplete(() => SimplePool.Despawn(this));
        Add(0f, 0.11f, 1.16f, 4f);
        Add(0.11f, 0.09f, 0.95f, -3f);
        Add(0.2f, 0.08f, 1f, 0f);

        Vector2 mid = center ?? from;
        float popEnd = center.HasValue ? LAST_POP_SECOND : POP_SECOND;
        float popScale = center.HasValue ? 1.4f : 1.04f;
        if (center.HasValue)
        {
            Vector2 way = mid - from;
            Add(0.42f, 0.22f, 1.1f, 8f);
            sequence.Insert(0.42f, Rect.DOAnchorPos(from + way * 0.55f + Vector2.up * 158f, 0.22f).SetEase(Ease.OutSine));
            Add(0.64f, 0.22f, 1.25f, 0f);
            sequence.Insert(0.64f, Rect.DOAnchorPos(mid, 0.22f).SetEase(Ease.InSine));
            Add(0.86f, 0.14f, 1.45f, 0f);
            Add(1f, 0.2f, 1.3f, -5f);
            Add(1.2f, 0.3f, popScale, 0f);
        }
        else Add(0.28f, 0.2f, popScale, 0f);

        float endScale = END_SIZE / Mathf.Max(size.x, size.y);
        sequence.Insert(popEnd, DOVirtual.Float(0f, 1f, FLY_SECOND, p =>
        {
            Rect.anchoredPosition = GetArc(mid, target, p);
            Rect.localScale = Vector3.one * Mathf.Lerp(popScale, endScale, Mathf.Pow(p, 1.3f));
            Rect.localRotation = Quaternion.Euler(0f, 0f, 10f * p);
        }).SetEase(Ease.Linear));
        sequence.AppendCallback(() => onArrive?.Invoke());
    }

    // diem tren duong bay cong, p tu 0 den 1. Vet hat cung dung duong nay
    public static Vector2 GetArc(Vector2 from, Vector2 to, float p)
    {
        Vector2 way = to - from;
        float bend = Mathf.Min(202f, Mathf.Abs(way.x) * 0.3f + 45f) * (way.x < 0f ? 1f : -1f);
        return new Vector2(from.x + way.x * p + Mathf.Sin(p * Mathf.PI) * bend, from.y + way.y * (p * p * 0.55f + p * 0.45f));
    }

    // dung tween khi ve pool
    public override void OnDespawn()
    {
        sequence?.Kill();
        sequence = null;
    }

    // them 1 chang doi co va xoay
    private void Add(float at, float duration, float scale, float angle)
    {
        sequence.Insert(at, Rect.DOScale(scale, duration).SetEase(Ease.Linear));
        sequence.Insert(at, Rect.DOLocalRotate(new Vector3(0f, 0f, angle), duration).SetEase(Ease.Linear));
    }
}
