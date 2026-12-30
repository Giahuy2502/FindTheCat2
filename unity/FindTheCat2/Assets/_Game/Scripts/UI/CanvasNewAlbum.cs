using System;
using DG.Tweening;
using MyNamespace;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Nhan hinh album moi sau level kho
public class CanvasNewAlbum : UICanvas
{
    [SerializeField] private AlbumDataSO albumDataSO;
    [SerializeField] private RectTransform photo;
    [SerializeField] private Image image;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI storyText;
    [SerializeField] private Button claimButton;
    private Action onClose;

    // noi nut
    private void Awake() => claimButton.onClick.AddListener(() =>
    {
        Action action = onClose;
        onClose = null;
        action?.Invoke();
    });

    // anh roi xuong roi hien dan nhu anh chup lay lien
    public void OnInit(int index, Action onDone)
    {
        onClose = onDone;
        AlbumDataSO.Card card = albumDataSO.GetCard(index);
        nameText.text = card.name;
        storyText.text = card.story;
        image.sprite = card.sprite;
        photo.DOKill();
        photo.anchoredPosition = new Vector2(photo.anchoredPosition.x, 2025f);
        photo.DOAnchorPosY(45f, 0.6f).SetEase(Ease.OutBack).SetLink(gameObject);
        image.DOKill();
        image.color = new Color(0f, 0f, 0f, 0.25f);
        image.DOColor(Color.white, 1.5f).SetDelay(0.5f).SetLink(gameObject);
        SoundManager.Instance.PlayFx(FxID.Shutter);
        DOVirtual.DelayedCall(0.9f, () =>
        {
            SoundManager.Instance.PlayFx(FxID.Jingle);
            EffectManager.Instance.PlayConfetti(60);
        }).SetLink(gameObject);
    }
}
