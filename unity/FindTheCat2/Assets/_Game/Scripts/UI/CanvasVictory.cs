using System.Collections;
using DG.Tweening;
using MyNamespace;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Tam anh tron canh sau khi tim du, co sticker vat dac biet neu level co
public class CanvasVictory : UICanvas
{
    private const float SHOT_SECOND = 0.75f;
    private const float TOTAL_SECOND = 3.7f;

    [SerializeField] private AlbumDataSO albumDataSO;
    [SerializeField] private CanvasGroup dim;
    [SerializeField] private RectTransform photo;
    [SerializeField] private Image background;
    [SerializeField] private Image sticker;
    [SerializeField] private TextMeshProUGUI mapText;
    [SerializeField] private TextMeshProUGUI countText;
    [SerializeField] private RectTransform stamp;
    [SerializeField] private Image flash;
    [SerializeField] private Button nextButton;              // phu ca man hinh, cham dau cung di tiep
    private bool isDone;

    private SoundManager SoundManager => SoundManager.Instance;

    // cham vao anh thi di tiep luon
    private void Awake() => nextButton.onClick.AddListener(() => isDone = true);

    // dat anh canh vua choi, level lat thi anh cung lat
    public void OnInit(Level level, bool isUsedHint)
    {
        isDone = false;
        background.sprite = level.Background;
        background.rectTransform.localScale = new Vector3(level.Config.isFlip ? -1f : 1f, 1f, 1f);
        int count = 0;
        foreach (Item item in level.Items)
        {
            if (item.Type == ItemType.Main) count++;
        }
        mapText.text = albumDataSO.GetMap(level.Config.mapId).name;
        countText.text = "All " + count + " cats found";

        dim.alpha = 0f;
        dim.DOFade(1f, 0.35f).SetLink(gameObject);
        photo.DOKill();
        photo.anchoredPosition = Vector2.up * 2025f;
        photo.DOAnchorPos(Vector2.zero, 0.5f).SetEase(Ease.OutBack, 1.1f).SetLink(gameObject);
        flash.color = new Color(1f, 1f, 1f, 0f);
        stamp.gameObject.SetActive(!isUsedHint);
        stamp.localScale = Vector3.zero;
        sticker.gameObject.SetActive(level.Config.isSpecial);
        sticker.sprite = level.SpecialPicture;
        sticker.rectTransform.localScale = Vector3.zero;
        if (level.Config.isSpecial) sticker.rectTransform.DOScale(1f, 0.32f).From(2.4f).SetDelay(1f).SetEase(Ease.OutBack).SetLink(gameObject).OnStart(() => sticker.enabled = true);
        sticker.enabled = false;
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
}
