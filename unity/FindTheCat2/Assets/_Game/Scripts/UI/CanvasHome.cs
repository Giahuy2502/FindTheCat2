using System;
using DG.Tweening;
using MyNamespace;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CanvasHome : UICanvas
{
    [SerializeField] private AlbumDataSO albumDataSO;
    [SerializeField] private HomePin[] pins;
    [SerializeField] private Image cardImage;
    [SerializeField] private TextMeshProUGUI cardNameText;
    [SerializeField] private Button playButton;
    [SerializeField] private Image playImage;
    [SerializeField] private TextMeshProUGUI playText;
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite hardSprite;
    [SerializeField] private Material normalMaterial;
    [SerializeField] private Material hardMaterial;
    [SerializeField] private Button albumButton;
    [SerializeField] private GameObject albumBadge;
    [SerializeField] private Button settingsButton;
    [SerializeField] private GiftDot[] giftDots;
    [SerializeField] private DockButton[] dockButtons;
    private Tween callTween;
    private Tween breathTween;

    private GameManager GameManager => GameManager.Instance;
    private RewardManager RewardManager => RewardManager.Instance;
    private DataManager DataManager => DataManager.Instance;
    private UIManager UIManager => UIManager.Instance;
    private PlayerSaveData Save => DataManager.PlayerData.Save;

    // noi nut voi ham
    private void Awake()
    {
        playButton.onClick.AddListener(() => GameManager.PlayGame());
        albumButton.onClick.AddListener(() => UIManager.Open<CanvasAlbum>());
        settingsButton.onClick.AddListener(() => UIManager.Open<CanvasSettings>());
        foreach (DockButton dock in dockButtons)
        {
            FeatureType feature = dock.Feature;
            dock.Button.onClick.AddListener(() => OnDockButton(feature));
        }
    }

    // nut Play va hinh giua cu dong nhe
    private void OnEnable()
    {
        callTween = DOTween.Sequence().SetLoops(-1).AppendInterval(1.8f)
            .Append(playButton.transform.DOScale(1.035f, 0.26f)).Append(playButton.transform.DOScale(0.99f, 0.26f)).Append(playButton.transform.DOScale(1f, 0.26f));
        breathTween = cardImage.rectTransform.DOScale(new Vector3(1.015f, 0.985f, 1f), 1.5f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
    }

    // dung chuyen dong khi an
    private void OnDisable()
    {
        callTween?.Kill();
        breathTween?.Kill();
        cardImage.rectTransform.localScale = Vector3.one;
    }

    // ve lai toan bo theo save
    public void OnInit(bool isLevelUp)
    {
        int level = Save.level;
        int step = RewardManager.RewardConfigSO.AlbumStep;
        int doneCount = (level - 1) % step;
        int owned = RewardManager.CardCount;                  // giua Home la hinh moi nhan nhat, bong o tam cuoi la hinh sap nhan
        AlbumDataSO.Card card = albumDataSO.GetCard(owned - 1);
        Sprite nextCard = owned < albumDataSO.CardCount ? albumDataSO.GetCard(owned).sprite : null;
        cardImage.sprite = card.sprite;
        cardNameText.text = card.name;

        for (int i = 0; i < pins.Length; i++)
        {
            int pinLevel = level - doneCount + i;
            bool isDone = i < doneCount;
            bool isLast = i == pins.Length - 1;
            LevelConfig config = DataManager.MapDataSO.GetNormal(pinLevel);
            Sprite picture = isDone ? albumDataSO.GetMap(config.mapId).thumb : null;
            pins[i].OnInit(pinLevel, picture, !isDone && isLast ? nextCard : null, config.isFlip, i == doneCount, isLevelUp && i == doneCount - 1);
        }

        bool isHard = DataManager.MapDataSO.GetNormal(level).isHard;
        playImage.sprite = isHard ? hardSprite : normalSprite;
        playText.fontSharedMaterial = isHard ? hardMaterial : normalMaterial;
        playText.text = (isHard ? "Hard Level " : "Level ") + level;
        albumBadge.SetActive(Save.isNewAlbum);

        int goal = RewardManager.RewardConfigSO.GetGiftGoal(Save.giftCount);
        for (int i = 0; i < giftDots.Length; i++)
        {
            giftDots[i].gameObject.SetActive(i < goal);
            giftDots[i].OnInit(i < Save.giftBar, isLevelUp && i == Save.giftBar - 1);
        }
        foreach (DockButton dock in dockButtons)
        {
            dock.OnInit(RewardManager.IsUnlocked(dock.Feature), RewardManager.RewardConfigSO.GetUnlockLevel(dock.Feature), GetBadge(dock.Feature));
        }
    }

    // dau do tren nut: con viec de lam hom nay
    private string GetBadge(FeatureType feature)
    {
        switch (feature)
        {
            case FeatureType.Daily: return RewardManager.IsDailyWon(DateTime.Now) ? null : "!";
            case FeatureType.Wheel: return RewardManager.IsFreeSpin() ? "1" : null;
            case FeatureType.Tasks: return RewardManager.IsTaskDone() && !RewardManager.GetTask().isClaimed ? "!" : null;
            default: return null;
        }
    }

    // mo popup cua nut duoi, chua mo khoa thi bao level can toi
    private void OnDockButton(FeatureType feature)
    {
        if (!RewardManager.IsUnlocked(feature))
        {
            EffectManager.Instance.PlayNotice("Reach level " + RewardManager.RewardConfigSO.GetUnlockLevel(feature));
            return;
        }
        switch (feature)
        {
            case FeatureType.Daily: UIManager.Open<CanvasDaily>().OnInit(DateTime.Now, DailyMode.Easy); break;
            case FeatureType.Wheel: UIManager.Open<CanvasWheel>(); break;
            case FeatureType.Tasks: UIManager.Open<CanvasTasks>(); break;
            case FeatureType.KeyHunt: UIManager.Open<CanvasKeyHunt>(); break;
        }
    }
}
