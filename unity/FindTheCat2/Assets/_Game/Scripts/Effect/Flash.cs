using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

// Chop sang tron ngay cho vua cham trung
public class Flash : UIUnit
{
    [SerializeField] private Image image;
    private Sequence sequence;

    // phong to va mo dan
    public void Play(Vector2 pos, float size)
    {
        Place(pos, Vector2.one * size);
        Rect.localScale = Vector3.one * 0.4f;
        image.color = new Color(1f, 1f, 1f, 0.95f);
        sequence = DOTween.Sequence().OnComplete(() => SimplePool.Despawn(this));
        sequence.Append(Rect.DOScale(1.1f, 0.32f)).Join(image.DOFade(0f, 0.32f));
    }

    // dung tween khi ve pool
    public override void OnDespawn()
    {
        sequence?.Kill();
        sequence = null;
    }
}
