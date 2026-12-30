using System.Collections.Generic;
using DG.Tweening;
using MyNamespace;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CanvasGamePlay : UICanvas
{
    [SerializeField] private CountSlot[] slots;
    [SerializeField] private RectTransform panel;
    [SerializeField] private ThemeItem barTheme;
    [SerializeField] private Image barImage;
    [SerializeField] private RawImage film;                  // soc phim chay khi co chuoi
    [SerializeField] private Color[] comboColors;
    [SerializeField] private GameObject dailyGroup;
    [SerializeField] private TextMeshProUGUI heartText;
    [SerializeField] private TextMeshProUGUI timeText;
    [SerializeField] private Button fitButton;
    [SerializeField] private Image fitIcon;
    [SerializeField] private Sprite fitSprite;
    [SerializeField] private Sprite fullSprite;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button hintButton;
    [SerializeField] private TextMeshProUGUI hintText;
    [SerializeField] private Button wandButton;
    [SerializeField] private RectTransform coach;
    [SerializeField] private TextMeshProUGUI coachText;
    [SerializeField] private float panelLeftX = 31.5f;
    [SerializeField] private float panelRightX = -162f;
    private readonly Dictionary<ItemType, int> totals = new Dictionary<ItemType, int>();
    private CameraController cameraController;
    private bool isCombo;
    private bool isFitShown;
    private int shownSecond;
    private bool isEnded;

    private HelpManager HelpManager => HelpManager.Instance;
    private LevelManager LevelManager => LevelManager.Instance;

    // noi nut voi ham
    private void Awake()
    {
        cameraController = FindAnyObjectByType<CameraController>();
        settingsButton.onClick.AddListener(OnSettingsButton);
        fitButton.onClick.AddListener(OnFitButton);
        hintButton.onClick.AddListener(() => HelpManager.UseHint());
        wandButton.onClick.AddListener(() => HelpManager.UseWand());
    }

    // sap lai thanh tren theo loai man va cac vat co trong level
    public void OnInit(LevelConfig config)
    {
        bool isDaily = config.mode == LevelMode.Daily;
        isCombo = false;
        isEnded = false;
        shownSecond = -1;
        barTheme.SetRole(isDaily ? ThemeRole.HudBarDaily : config.isHard ? ThemeRole.HudBarHard : ThemeRole.HudBar);
        dailyGroup.SetActive(isDaily);
        fitButton.gameObject.SetActive(!isDaily);
        hintButton.gameObject.SetActive(!isDaily);
        wandButton.gameObject.SetActive(false);
        HideCoach();

        totals.Clear();
        foreach (Item item in LevelManager.Level.Items)
        {
            totals.TryGetValue(item.Type, out int total);
            totals[item.Type] = total + 1;
        }
        int slotCount = 0;
        foreach (CountSlot slot in slots)
        {
            bool isShow = totals.ContainsKey(slot.Type);
            slot.gameObject.SetActive(isShow);
            if (isShow && slot.Type != ItemType.Key) slotCount++;
        }
        foreach (CountSlot slot in slots)
        {
            slot.SetNarrow(slotCount > 2);
            if (slot.gameObject.activeSelf) UpdateCount(slot.Type, LevelManager.Level.CountLeft(slot.Type));
        }
        float side = isDaily ? 1f : 0f;                      // Daily de tim va gio ben trai nen o dem sang phai
        panel.anchorMin = panel.anchorMax = new Vector2(side, 1f);
        panel.pivot = new Vector2(side, 1f);
        panel.anchoredPosition = new Vector2(isDaily ? panelRightX : panelLeftX, panel.anchoredPosition.y);
        LayoutRebuilder.ForceRebuildLayoutImmediate(panel);
    }

    // soc phim chay khi dang co chuoi, doi hinh nut thu phong theo camera
    private void Update()
    {
        if (isCombo)
        {
            Rect uv = film.uvRect;
            uv.x = Mathf.Repeat(uv.x - Time.unscaledDeltaTime / 1.4f, 1f);
            film.uvRect = uv;
        }
        bool isFit = cameraController.IsFit;
        if (isFit == isFitShown && fitIcon.sprite != null) return;
        isFitShown = isFit;
        fitIcon.sprite = isFit ? fullSprite : fitSprite;
    }

    // het man thi an cac nut tro giup
    public void OnEndGame()
    {
        isEnded = true;
        hintButton.gameObject.SetActive(false);
        wandButton.gameObject.SetActive(false);
        HideCoach();
    }

    // vi tri hinh trong o dem, tinh theo pixel man hinh
    public Vector2 GetCountPosition(ItemType type) => GetSlot(type).IconPosition;

    // cap nhat so con lai
    public void UpdateCount(ItemType type, int left)
    {
        totals.TryGetValue(type, out int total);
        GetSlot(type).SetCount(left, total);
    }

    // o dem nay len
    public void BumpCount(ItemType type) => GetSlot(type).Bump();

    // cap nhat so tim
    public void UpdateHeart(int heart) => heartText.text = Mathf.Max(0, heart).ToString();

    // chi doi chu khi sang giay moi, tranh dung lai canvas moi frame
    public void UpdateTime(float time)
    {
        int second = Mathf.CeilToInt(time);
        if (second == shownSecond) return;
        shownSecond = second;
        timeText.text = second / 60 + ":" + (second % 60).ToString("00");
    }

    // so kinh lup con lai, het thi hien dau cong
    public void UpdateHint(int hint, bool isFree) => hintText.text = isFree ? "Free" : hint > 0 ? hint.ToString() : "+";

    // nut dua phep nay ra khi vua mo
    public void UpdateWand(bool isShow)
    {
        isShow &= !isEnded;
        if (wandButton.gameObject.activeSelf == isShow) return;
        wandButton.gameObject.SetActive(isShow);
        if (isShow) wandButton.transform.DOScale(1f, 0.5f).From(0f).SetEase(Ease.OutBack).SetLink(wandButton.gameObject);
    }

    // doi mau thanh tren, step tinh tu 1
    public void SetCombo(int step)
    {
        isCombo = true;
        barImage.DOColor(comboColors[Mathf.Clamp(step, 1, comboColors.Length) - 1], 0.5f).SetLink(gameObject);
    }

    // hien loi dan, time = 0 thi giu lai
    public void ShowCoach(string text, float time)
    {
        CancelInvoke(nameof(HideCoach));
        coachText.text = text;
        coach.gameObject.SetActive(true);
        LayoutRebuilder.ForceRebuildLayoutImmediate(coach);
        coach.DOKill();
        coach.DOScale(1f, 0.3f).From(0f).SetEase(Ease.OutBack).SetLink(gameObject);
        if (time > 0f) Invoke(nameof(HideCoach), time);
    }

    // an loi dan
    public void HideCoach()
    {
        CancelInvoke(nameof(HideCoach));
        coach.DOKill();
        coach.gameObject.SetActive(false);
    }

    // mo Settings, dang chay man thang thi thoi
    private void OnSettingsButton()
    {
        if (GameManager.Instance.IsPlaying) UIManager.Instance.Open<CanvasSettings>();
    }

    // doi giua nhin ca canh va nhin gan
    private void OnFitButton()
    {
        if (!GameManager.Instance.IsPlaying) return;
        cameraController.ToggleFit();
        TutorialManager.Instance.OnAction(TutorialAction.Zoom);
    }

    // tim o dem cua 1 loai vat
    private CountSlot GetSlot(ItemType type)
    {
        foreach (CountSlot slot in slots)
        {
            if (slot.Type == type) return slot;
        }
        return slots[0];
    }
}
