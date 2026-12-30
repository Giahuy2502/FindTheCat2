using System;
using System.Collections;
using DG.Tweening;
using MyNamespace;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Man rieng khi tim duoc vat dac biet: nhay ra giua, hien chu tren va duoi, roi bay ve o dem. La popup nen game tu tam dung
public class CanvasSpecial : UICanvas
{
    private const float JUMP_SECOND = 0.62f;
    private const float HOLD_SECOND = 3f;                    // tong thoi gian neu nguoi choi khong cham
    private const float SKIP_AFTER = 0.7f;
    private const float FLY_SECOND = 0.42f;
    private const float END_SCALE = 0.12f;

    [SerializeField] private SpecialDataSO specialDataSO;
    [SerializeField] private CanvasGroup dim;
    [SerializeField] private RectTransform rect;
    [SerializeField] private Image picture;
    [SerializeField] private TextMeshProUGUI topText;
    [SerializeField] private TextMeshProUGUI bottomText;
    [SerializeField] private TextMeshProUGUI noteText;
    [SerializeField] private Button skipButton;              // phu ca man hinh
    [SerializeField] private float maxSize = 700f;
    private CameraController cameraController;
    private bool isSkip;

    private SoundManager SoundManager => SoundManager.Instance;
    private UIController UIController => UIController.Instance;

    // noi nut va tim camera
    private void Awake()
    {
        cameraController = FindAnyObjectByType<CameraController>();
        skipButton.onClick.AddListener(() => isSkip = true);
    }

    // nut Back cua Android: bo qua cho nhanh, khong dong ngang
    public override void OnBackButton() => isSkip = true;

    // chieu vat vua tim, xong thi goi onDone
    public void OnInit(Level level, Item item, Action onDone)
    {
        SpecialDataSO.Special data = specialDataSO.Get(level.Config.mapId);
        topText.text = data.topText;
        bottomText.text = data.bottomText;
        picture.sprite = level.SpecialPicture;
        Vector2 size = picture.sprite.bounds.size;
        picture.rectTransform.sizeDelta = size * (maxSize / Mathf.Max(size.x, size.y));
        Vector2 half = picture.rectTransform.sizeDelta * 0.5f;
        topText.rectTransform.anchoredPosition = picture.rectTransform.anchoredPosition + Vector2.up * (half.y + 80f);
        bottomText.rectTransform.anchoredPosition = picture.rectTransform.anchoredPosition + Vector2.down * (half.y + 80f);
        noteText.rectTransform.anchoredPosition = bottomText.rectTransform.anchoredPosition + Vector2.down * 125f;
        StartCoroutine(CoPlay(item, onDone));
    }

    // nhay ra, cho doc chu, bay ve o dem
    private IEnumerator CoPlay(Item item, Action onDone)
    {
        isSkip = false;
        RectTransform image = picture.rectTransform;
        Vector2 center = image.anchoredPosition;
        Vector2 from = ToCanvas(cameraController.WorldToScreen(item.PopCenter));
        float itemHeight = item.PopSprite.bounds.size.y / cameraController.WorldPerPixel() * rect.rect.height / Screen.height;
        float startScale = itemHeight / image.sizeDelta.y;

        dim.alpha = 0f;
        dim.DOFade(1f, 0.3f).SetLink(gameObject);
        SetTextScale(0f);
        image.anchoredPosition = from;
        image.localScale = Vector3.one * startScale;
        image.localRotation = Quaternion.identity;
        Sequence jump = DOTween.Sequence().SetLink(gameObject);
        jump.Append(image.DOScale(startScale * 1.5f, JUMP_SECOND * 0.3f)).Join(image.DOLocalRotate(new Vector3(0f, 0f, 6f), JUMP_SECOND * 0.3f));
        jump.Append(image.DOAnchorPos(center, JUMP_SECOND * 0.42f)).Join(image.DOScale(1.14f, JUMP_SECOND * 0.42f)).Join(image.DOLocalRotate(new Vector3(0f, 0f, -4f), JUMP_SECOND * 0.42f));
        jump.Append(image.DOScale(1f, JUMP_SECOND * 0.28f)).Join(image.DOLocalRotate(Vector3.zero, JUMP_SECOND * 0.28f));
        jump.OnComplete(() => SoundManager.PlayFx(FxID.Call, 0.62f));
        topText.rectTransform.DOScale(1f, 0.35f).SetDelay(0.62f).SetEase(Ease.OutBack).SetLink(gameObject);
        bottomText.rectTransform.DOScale(1f, 0.35f).SetDelay(1.15f).SetEase(Ease.OutBack).SetLink(gameObject);
        noteText.rectTransform.DOScale(1f, 0.25f).SetDelay(1.5f).SetLink(gameObject);
        SoundManager.PlayFx(FxID.Combo);

        float time = 0f;
        while (time < HOLD_SECOND && !(isSkip && time >= SKIP_AFTER))
        {
            time += Time.unscaledDeltaTime;
            yield return null;
        }

        jump.Kill();
        KillText();
        SetTextScale(0f);
        dim.DOFade(0f, FLY_SECOND).SetLink(gameObject);
        image.DOLocalRotate(new Vector3(0f, 0f, 12f), FLY_SECOND).SetLink(gameObject);
        image.DOScale(END_SCALE, FLY_SECOND).SetEase(Ease.InQuad).SetLink(gameObject);
        yield return image.DOAnchorPos(ToCanvas(UIController.GetCountPosition(item.Type)), FLY_SECOND).SetEase(Ease.InQuad).SetLink(gameObject).WaitForCompletion();
        image.anchoredPosition = center;
        CloseDirectly();
        UIController.BumpCount(item.Type);
        SoundManager.PlayFx(FxID.Collect);
        onDone?.Invoke();
    }

    // doi pixel man hinh ra vi tri tinh tu giua canvas
    private Vector2 ToCanvas(Vector2 screenPos)
    {
        return new Vector2((screenPos.x / Screen.width - 0.5f) * rect.rect.width, (screenPos.y / Screen.height - 0.5f) * rect.rect.height);
    }

    // dat co ba dong chu, 0 la an
    private void SetTextScale(float scale)
    {
        topText.rectTransform.localScale = bottomText.rectTransform.localScale = noteText.rectTransform.localScale = Vector3.one * scale;
    }

    // dung chuyen dong cua chu khi nguoi choi bo qua som
    private void KillText()
    {
        topText.rectTransform.DOKill();
        bottomText.rectTransform.DOKill();
        noteText.rectTransform.DOKill();
    }
}
