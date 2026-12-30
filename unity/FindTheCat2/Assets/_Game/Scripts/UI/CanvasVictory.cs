using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using MyNamespace;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Chup anh chung ca dan sau khi tim du
public class CanvasVictory : UICanvas
{
    private const float SHOT_SECOND = 1.65f;
    private const float TOTAL_SECOND = 4.6f;

    [SerializeField] private AlbumDataSO albumDataSO;
    [SerializeField] private CanvasGroup dim;
    [SerializeField] private RectTransform photo;
    [SerializeField] private Image background;
    [SerializeField] private RectTransform crowd;
    [SerializeField] private Image crowdPrefab;
    [SerializeField] private TextMeshProUGUI mapText;
    [SerializeField] private TextMeshProUGUI countText;
    [SerializeField] private RectTransform stamp;
    [SerializeField] private Image flash;
    [SerializeField] private Button nextButton;              // phu ca man hinh, cham dau cung di tiep
    private readonly List<Image> members = new List<Image>();
    private bool isDone;

    private SoundManager SoundManager => SoundManager.Instance;

    // cham vao anh thi di tiep luon
    private void Awake() => nextButton.onClick.AddListener(() => isDone = true);

    // xep ca dan len anh cua canh vua choi
    public void OnInit(Level level, bool isUsedHint)
    {
        isDone = false;
        background.sprite = level.Background;
        List<Sprite> sprites = new List<Sprite>();
        foreach (Item item in level.Items)
        {
            if (item.Type == ItemType.Main) sprites.Add(item.PopSprite);
        }
        mapText.text = albumDataSO.GetMap(level.Config.mapId).name;
        countText.text = "All " + sprites.Count + " cats found";
        BuildCrowd(sprites);

        dim.alpha = 0f;
        dim.DOFade(1f, 0.35f).SetLink(gameObject);
        photo.DOKill();
        photo.anchoredPosition = Vector2.up * 2025f;
        photo.DOAnchorPos(Vector2.zero, 0.5f).SetEase(Ease.OutBack, 1.1f).SetLink(gameObject);
        flash.color = new Color(1f, 1f, 1f, 0f);
        stamp.gameObject.SetActive(!isUsedHint);
        stamp.localScale = Vector3.zero;
    }

    // chay het man chup anh hoac toi khi nguoi choi cham
    public IEnumerator CoWaitDone()
    {
        float time = 0f;
        bool isShot = false;
        while (time < TOTAL_SECOND && !isDone)
        {
            time += Time.deltaTime;
            if (!isShot && time >= SHOT_SECOND)
            {
                isShot = true;
                PlayShot();
            }
            yield return null;
        }
        foreach (Image member in members) member.rectTransform.DOKill();
    }

    // chop den, dong dau va hat roi
    private void PlayShot()
    {
        SoundManager.PlayFx(FxID.Shutter);
        SoundManager.PlayFx(FxID.Jingle);
        EffectManager.Instance.PlayConfetti(46);
        flash.color = new Color(1f, 1f, 1f, 0.95f);
        flash.DOFade(0f, 0.5f).SetLink(gameObject);
        if (stamp.gameObject.activeSelf) stamp.DOScale(1f, 0.3f).From(2.6f).SetDelay(0.45f).SetEase(Ease.InQuad).SetLink(gameObject);
    }

    // xep thanh 1 den 4 hang, hang sau cao hon hang truoc
    private void BuildCrowd(List<Sprite> sprites)
    {
        int count = sprites.Count;
        int rows = count < 9 ? 1 : count < 17 ? 2 : count < 26 ? 3 : 4;
        int perRow = Mathf.CeilToInt((float)count / rows);
        float width = crowd.rect.width;
        float size = Mathf.Min(30f, 118f / perRow + 4f) / 100f * width;
        while (members.Count < count) members.Add(Instantiate(crowdPrefab, crowd));
        for (int i = 0; i < members.Count; i++)
        {
            Image member = members[i];
            member.gameObject.SetActive(i < count);
            if (i >= count) continue;
            int row = i / perRow;
            int inRow = Mathf.Min(perRow, count - row * perRow);
            float x = (i % perRow - (inRow - 1) * 0.5f) * 0.84f / perRow * width;
            float y = (3f + (rows - 1 - row) * (rows > 3 ? 13f : 16f)) / 100f * width;
            member.sprite = sprites[i];
            RectTransform rect = member.rectTransform;
            rect.sizeDelta = Vector2.one * size;
            rect.DOKill();
            rect.anchoredPosition = new Vector2(x, y - size * 1.4f);
            rect.localScale = Vector3.zero;
            float delay = 0.35f + i * 0.9f / count;
            float pitch = 1f + i * 0.042f;
            rect.DOScale(1f, 0.3f).SetDelay(delay).SetEase(Ease.OutBack).SetLink(gameObject).OnStart(() => SoundManager.PlayFx(FxID.Hop, pitch));
            rect.DOAnchorPosY(y, 0.42f).SetDelay(delay).SetEase(Ease.OutBack).SetLink(gameObject);
        }
    }
}
