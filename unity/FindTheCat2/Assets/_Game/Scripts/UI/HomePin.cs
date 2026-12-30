using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 1 tam anh treo tren day o Home
public class HomePin : MonoBehaviour
{
    private static readonly Color SHADOW = new Color(0f, 0f, 0f, 0.3f);

    [SerializeField] private RectTransform rect;
    [SerializeField] private Image frame;
    [SerializeField] private Image picture;                  // anh canh da choi, phu kin o
    [SerializeField] private Image card;                     // bong hinh album o tam cuoi
    [SerializeField] private Image paper;
    [SerializeField] private TextMeshProUGUI numberText;
    [SerializeField] private Sprite normalFrame;
    [SerializeField] private Sprite currentFrame;
    private Vector2 basePos;
    private float baseAngle;

    // nho vi tri dat trong prefab de dien hieu ung roi xuong
    private void Awake()
    {
        basePos = rect.anchoredPosition;
        baseAngle = rect.localEulerAngles.z;
    }

    // picture co thi la level da xong, card co thi la hinh album sap nhan
    public void OnInit(int level, Sprite pictureSprite, Sprite cardSprite, bool isCurrent, bool isNew)
    {
        frame.sprite = isCurrent ? currentFrame : normalFrame;
        paper.color = isCurrent ? new Color32(255, 230, 168, 255) : new Color32(236, 220, 189, 255);
        picture.gameObject.SetActive(pictureSprite != null);
        picture.sprite = pictureSprite;
        card.gameObject.SetActive(cardSprite != null);
        card.sprite = cardSprite;
        card.color = SHADOW;
        numberText.gameObject.SetActive(pictureSprite == null && cardSprite == null);
        numberText.text = level.ToString();
        numberText.color = isCurrent ? new Color32(184, 108, 16, 255) : new Color32(169, 138, 93, 255);
        rect.DOKill();
        rect.anchoredPosition = basePos;
        rect.localRotation = Quaternion.Euler(0f, 0f, baseAngle);
        if (!isNew) return;
        rect.anchoredPosition = basePos + Vector2.up * 220f;
        rect.localRotation = Quaternion.Euler(0f, 0f, -30f);
        rect.DOAnchorPos(basePos, 0.7f).SetDelay(0.35f).SetEase(Ease.OutBack).SetLink(gameObject);
        rect.DOLocalRotate(new Vector3(0f, 0f, baseAngle), 0.7f).SetDelay(0.35f).SetEase(Ease.OutBack).SetLink(gameObject);
    }
}
