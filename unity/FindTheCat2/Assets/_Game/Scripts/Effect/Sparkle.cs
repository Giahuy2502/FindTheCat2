using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

// Hat nho quanh vat vua tim va vet hat khi vat bay
public class Sparkle : UIUnit
{
    [SerializeField] private Image image;
    private Sequence sequence;

    // hat hien ra tren vien cua vat, troi ra ngoai roi mo dan
    public void PlayBurst(Sprite sprite, Vector2 pos, Vector2 drift, float size)
    {
        Begin(sprite, pos - drift, size);
        float duration = Random.Range(0.72f, 0.98f);
        float angle = Random.Range(-25f, 25f);
        Rect.localScale = Vector3.zero;
        Insert(0f, duration * 0.22f, pos, 1.15f, angle);
        Insert(duration * 0.22f, duration * 0.43f, pos + drift * 0.5f, 1f, angle);
        Insert(duration * 0.65f, duration * 0.35f, pos + drift + Vector2.down * 22f, 0.3f, angle * 2f);
        sequence.Insert(duration * 0.65f, image.DOFade(0f, duration * 0.35f));
    }

    // vet hat roi lai sau vat dang bay
    public void PlayTrail(Sprite sprite, Vector2 pos, float size)
    {
        Begin(sprite, pos, size);
        Rect.localScale = Vector3.one * 0.4f;
        Insert(0f, 0.19f, pos + Vector2.down * 11f, 1f, 0f);
        Insert(0.19f, 0.43f, pos + Vector2.down * 40f, 0.2f, Random.Range(-40f, 40f));
        sequence.Insert(0.19f, image.DOFade(0f, 0.43f));
    }

    // dung tween khi ve pool, neu khong hat van tu di chuyen
    public override void OnDespawn()
    {
        sequence?.Kill();
        sequence = null;
    }

    // dat hinh va tao sequence tu tra ve pool khi xong
    private void Begin(Sprite sprite, Vector2 pos, float size)
    {
        image.sprite = sprite;
        image.color = Color.white;
        Place(pos, Vector2.one * size);
        sequence = DOTween.Sequence().OnComplete(() => SimplePool.Despawn(this));
    }

    // them 1 chang: di chuyen, doi co, xoay cung luc
    private void Insert(float at, float duration, Vector2 pos, float scale, float angle)
    {
        sequence.Insert(at, Rect.DOAnchorPos(pos, duration).SetEase(Ease.OutQuad));
        sequence.Insert(at, Rect.DOScale(scale, duration).SetEase(Ease.OutQuad));
        sequence.Insert(at, Rect.DOLocalRotate(new Vector3(0f, 0f, angle), duration));
    }
}
