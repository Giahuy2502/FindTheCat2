using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Chu nay ra roi bay len: loi khen, chuoi lien tiep, dem nguoc
public class FloatText : UIUnit
{
    [SerializeField] private CanvasGroup group;
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI text;
    private Sequence sequence;

    public float Width => text.preferredWidth;

    // dat chu, hinh kem theo co the de trong
    public void SetContent(string content, Material material, Sprite sprite)
    {
        text.fontSharedMaterial = material;
        text.text = content;
        icon.gameObject.SetActive(sprite != null);
        icon.sprite = sprite;
    }

    // nay ra, dung lai cho doc kip, roi bay len va mo dan
    public void Play(Vector2 pos, float duration)
    {
        Place(pos, Rect.sizeDelta);
        group.alpha = 0f;
        Rect.localScale = Vector3.one * 0.2f;
        Rect.localRotation = Quaternion.Euler(0f, 0f, 8f);
        sequence = DOTween.Sequence().OnComplete(() => SimplePool.Despawn(this));
        sequence.Append(Rect.DOScale(1.22f, duration * 0.13f)).Join(group.DOFade(1f, duration * 0.13f)).Join(Rect.DOLocalRotate(new Vector3(0f, 0f, -3f), duration * 0.13f));
        sequence.Append(Rect.DOScale(1f, duration * 0.09f)).Join(Rect.DOLocalRotate(Vector3.zero, duration * 0.09f));
        sequence.AppendInterval(duration * 0.56f);
        sequence.Append(Rect.DOAnchorPosY(pos.y + 26f, duration * 0.22f)).Join(group.DOFade(0f, duration * 0.22f));
    }

    // dung tween khi ve pool
    public override void OnDespawn()
    {
        sequence?.Kill();
        sequence = null;
    }
}
