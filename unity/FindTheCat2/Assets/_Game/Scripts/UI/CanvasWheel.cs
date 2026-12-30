using System.Collections;
using DG.Tweening;
using MyNamespace;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CanvasWheel : HomePopup
{
    private const float SPIN_SECOND = 4f;
    private const int TICK_COUNT = 16;

    [SerializeField] private RectTransform disc;
    [SerializeField] private TextMeshProUGUI[] valueTexts;
    [SerializeField] private TextMeshProUGUI infoText;
    [SerializeField] private Button spinButton;
    [SerializeField] private TextMeshProUGUI spinText;
    [SerializeField] private GameObject adIcon;
    [SerializeField] private Button closeButton;
    private bool isSpinning;

    private RewardManager RewardManager => RewardManager.Instance;

    // noi nut voi ham
    private void Awake()
    {
        closeButton.onClick.AddListener(() => Close(0f));
        spinButton.onClick.AddListener(OnSpinButton);
    }

    // ve lai so tren cac o va luot con lai
    public override void Setup()
    {
        base.Setup();
        isSpinning = false;
        disc.localRotation = Quaternion.identity;
        WheelSave wheel = RewardManager.GetWheel();
        for (int i = 0; i < valueTexts.Length; i++) valueTexts[i].text = wheel.values[i].ToString();
        infoText.text = "Every slice has the same chance. " + wheel.spinLeft + " spins left today.";
        bool isFree = RewardManager.IsFreeSpin();
        spinButton.interactable = wheel.spinLeft > 0;
        spinText.text = wheel.spinLeft <= 0 ? "Come back tomorrow" : isFree ? "Free spin" : "Spin again";
        adIcon.SetActive(wheel.spinLeft > 0 && !isFree);
        closeButton.gameObject.SetActive(true);
    }

    // dang quay thi khong cho dong
    public override void OnBackButton()
    {
        if (!isSpinning) base.OnBackButton();
    }

    // luot dau mien phi, sau do xem quang cao
    private void OnSpinButton()
    {
        if (isSpinning) return;
        if (RewardManager.IsFreeSpin()) StartCoroutine(CoSpin());
        else AdsManager.Instance.ShowRewarded(() => StartCoroutine(CoSpin()));
    }

    // thuong da cong truoc, banh xe chi quay toi dung o do
    private IEnumerator CoSpin()
    {
        int index = RewardManager.Spin(out int hint);
        if (index < 0) yield break;
        isSpinning = true;
        spinButton.interactable = false;
        closeButton.gameObject.SetActive(false);
        float angle = 360f / valueTexts.Length;
        disc.DOLocalRotate(new Vector3(0f, 0f, -(1800f - index * angle)), SPIN_SECOND, RotateMode.FastBeyond360).SetEase(Ease.OutQuart).SetLink(gameObject);
        for (int i = 0; i < TICK_COUNT; i++)
        {
            DOVirtual.DelayedCall(i * i * 0.014f, () => SoundManager.Instance.PlayFx(FxID.Tick)).SetLink(gameObject);
        }
        yield return new WaitForSeconds(SPIN_SECOND + 0.3f);
        isSpinning = false;
        UIController.Instance.ShowGift("YOU WON!", hint, false, Setup);
    }
}
