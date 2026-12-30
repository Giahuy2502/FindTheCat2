using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

// Hat roi tu tren xuong o man thang va luc nhan qua
public class Confetti : UIUnit
{
    [SerializeField] private Image image;
    private Sequence sequence;

    // roi tu pos xuong het man hinh, vua roi vua xoay
    public void Play(Sprite sprite, Vector2 pos, float height, float size)
    {
        image.sprite = sprite;
        Place(pos, Vector2.one * size);
        float duration = Random.Range(1.8f, 3.4f);
        sequence = DOTween.Sequence().SetDelay(Random.Range(0f, 0.7f)).OnComplete(() => SimplePool.Despawn(this));
        sequence.Append(Rect.DOAnchorPos(pos + new Vector2(Random.Range(-135f, 135f), -height - 180f), duration).SetEase(Ease.InOutSine));
        sequence.Join(Rect.DOLocalRotate(new Vector3(0f, 0f, Random.Range(-900f, 900f)), duration, RotateMode.FastBeyond360).SetEase(Ease.Linear));
    }

    // dung tween khi ve pool
    public override void OnDespawn()
    {
        sequence?.Kill();
        sequence = null;
    }
}
