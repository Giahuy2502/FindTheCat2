using System;
using DG.Tweening;
using MyNamespace;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Hien qua da nhan. Qua cong vao save tu truoc, popup nay chi de xem va nhan them bang quang cao
public class CanvasGift : UICanvas
{
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private RectTransform icon;
    [SerializeField] private TextMeshProUGUI amountText;
    [SerializeField] private Button claimButton;
    [SerializeField] private Button adButton;
    [SerializeField] private TextMeshProUGUI adText;
    private int hint;
    private Action onClose;

    private RewardManager RewardManager => RewardManager.Instance;

    // noi nut voi ham
    private void Awake()
    {
        claimButton.onClick.AddListener(Finish);
        adButton.onClick.AddListener(OnAdButton);
    }

    // isAdMultiply: co nut xem quang cao de nhan nhieu lan
    public void OnInit(string title, int hintAmount, bool isAdMultiply, Action onDone)
    {
        hint = hintAmount;
        onClose = onDone;
        titleText.text = title;
        amountText.text = "+" + hint + (hint == 1 ? " hint" : " hints");
        adButton.gameObject.SetActive(isAdMultiply);
        adText.text = "Claim " + hint * RewardManager.RewardConfigSO.AdMultiply;
        icon.DOKill();
        icon.DOScale(1f, 0.55f).From(0f).SetEase(Ease.OutBack).SetLink(gameObject);
        SoundManager.Instance.PlayFx(FxID.Jingle);
        EffectManager.Instance.PlayConfetti(40);
    }

    // nut Back cung la nhan
    public override void OnBackButton() => Finish();

    // xem quang cao thi cong them phan chenh
    private void OnAdButton()
    {
        AdsManager.Instance.ShowRewarded(() =>
        {
            RewardManager.AddHint(hint * (RewardManager.RewardConfigSO.AdMultiply - 1));
            Finish();
        });
    }

    // dong va chay viec tiep theo
    private void Finish()
    {
        Close(0f);
        Action action = onClose;
        onClose = null;
        action?.Invoke();
    }
}
