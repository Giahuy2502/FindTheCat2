using System;
using DG.Tweening;
using MyNamespace;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CanvasHome : UICanvas
{
    private const float HALO_PADDING = 24f;                  // phan du quanh hinh trong Halo_x.png, trung voi export_home.py
    private const float TALK_GAP = 30f;

    [SerializeField] private AlbumDataSO albumDataSO;
    [SerializeField] private HomeScenery scenery;
    [SerializeField] private HomePin[] pins;
    [SerializeField] private RectTransform cardRect;         // nhun ca hinh lan quang sang
    [SerializeField] private Image cardImage;
    [SerializeField] private Image haloImage;
    [SerializeField] private Button cardButton;
    [SerializeField] private TalkBubble talkBubble;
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
    private Tween hopTween;
    private AlbumDataSO.Card centerCard;
    private Vector2 cardPos;
    private float cardScale;
    private int talkIndex;

    private GameManager GameManager => GameManager.Instance;
    private RewardManager RewardManager => RewardManager.Instance;
    private DataManager DataManager => DataManager.Instance;
    private UIManager UIManager => UIManager.Instance;
    private PlayerSaveData Save => DataManager.PlayerData.Save;

    // noi nut voi ham
    private void Awake()
    {
        cardPos = cardRect.anchoredPosition;
        cardButton.onClick.AddListener(OnCardButton);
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
        Breathe();
    }

    // dung chuyen dong khi an
    private void OnDisable()
    {
        callTween?.Kill();
        breathTween?.Kill();
        hopTween?.Kill();
        cardRect.localScale = Vector3.one;
        cardRect.anchoredPosition = cardPos;
        talkBubble.Hide();
    }

    // ve lai toan bo theo save
    public void OnInit(bool isLevelUp)
    {
        int level = Save.level;
        int step = RewardManager.RewardConfigSO.AlbumStep;
        int doneCount = (level - 1) % step;
        int owned = RewardManager.CardCount;                  // giua Home la hinh moi nhan nhat, bong o tam cuoi la hinh sap nhan
        centerCard = albumDataSO.GetCard(owned - 1);
        Sprite nextCard = owned < albumDataSO.CardCount ? albumDataSO.GetCard(owned).sprite : null;
        scenery.OnInit((level - 1) / step);
        cardImage.sprite = centerCard.sprite;
        PlaceHalo();
        cardNameText.text = centerCard.name;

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

    // hinh giua tho nhe
    private void Breathe()
    {
        breathTween = cardRect.DOScale(new Vector3(1.015f, 0.985f, 1f), 1.5f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
    }

    // hinh giu ti le va dung o day o, quang sang phai om dung co that cua hinh
    private void PlaceHalo()
    {
        Vector2 size = centerCard.sprite.rect.size;
        cardScale = Mathf.Min(cardRect.rect.width / size.x, cardRect.rect.height / size.y);
        haloImage.sprite = centerCard.halo;
        haloImage.rectTransform.sizeDelta = (size + Vector2.one * HALO_PADDING * 2f) * cardScale;
        haloImage.rectTransform.anchoredPosition = Vector2.down * HALO_PADDING * cardScale;
    }

    // bam vao hinh giua thi no nhun, keu va noi 1 cau
    private void OnCardButton()
    {
        breathTween?.Kill();
        hopTween?.Kill();
        cardRect.localScale = Vector3.one;
        cardRect.anchoredPosition = cardPos;
        float height = centerCard.sprite.rect.height * cardScale;
        hopTween = DOTween.Sequence()
            .Append(cardRect.DOScale(new Vector3(1.08f, 0.86f, 1f), 0.15f))
            .Append(cardRect.DOScale(new Vector3(0.96f, 1.05f, 1f), 0.15f)).Join(cardRect.DOAnchorPosY(cardPos.y + height * 0.12f, 0.15f))
            .Append(cardRect.DOScale(Vector3.one, 0.2f)).Join(cardRect.DOAnchorPosY(cardPos.y, 0.2f).SetEase(Ease.InQuad))
            .OnComplete(Breathe);
        SoundManager.Instance.PlayFx(FxID.Call, UnityEngine.Random.Range(0.9f, 1.2f));
        if (centerCard.talks.Length > 0) talkBubble.Play(centerCard.talks[talkIndex++ % centerCard.talks.Length], cardPos.y + height + TALK_GAP);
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
