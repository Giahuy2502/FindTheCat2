using DG.Tweening;
using TMPro;
using UnityEngine;

// Bong bong thoai hien len roi tu an
public class TalkBubble : MonoBehaviour
{
    private const float SHOW_SECOND = 1.9f;

    [SerializeField] private RectTransform rect;
    [SerializeField] private TextMeshProUGUI talkText;

    // hien cau noi, bottom la do cao cua mui nhon tinh tu day man
    public void Play(string talk, float bottom)
    {
        gameObject.SetActive(true);
        talkText.text = talk;
        rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, bottom);
        rect.DOKill();
        rect.localScale = Vector3.one * 0.3f;
        DOTween.Sequence().SetTarget(rect).SetLink(gameObject).Append(rect.DOScale(1f, 0.25f).SetEase(Ease.OutBack))
            .AppendInterval(SHOW_SECOND - 0.25f).OnComplete(Hide);
    }

    // an ngay, dung khi mo lai Home
    public void Hide()
    {
        rect.DOKill();
        gameObject.SetActive(false);
    }
}
