using DG.Tweening;
using MyNamespace;
using UnityEngine;

// Lop cha cua moi man va popup. Ten prefab trong Resources/UI trung ten class
public class UICanvas : MonoBehaviour
{
    [SerializeField] private RectTransform safeArea;     // khung chua nut bam, nen thi tran man hinh
    [SerializeField] private RectTransform card;         // tam bang nay len khi mo, de trong = khong nay
    [SerializeField] private UILayer layer;
    [SerializeField] private bool isPopup = false;       // popup dang mo thi level tam dung
    [SerializeField] private bool isDestroyOnClose = false;

    public UILayer Layer => layer;
    public bool IsPopup => isPopup;
    public bool IsOpened => gameObject.activeSelf;

    // goi truoc khi hien
    public virtual void Setup()
    {
        ApplySafeArea();
    }

    // hien canvas va dua len tren cung
    public virtual void Open()
    {
        CancelInvoke(nameof(CloseDirectly));             // dang hen dong ma mo lai thi bo hen cu
        transform.SetAsLastSibling();
        gameObject.SetActive(true);
        if (card == null) return;
        card.DOKill();
        card.localScale = Vector3.one * 0.8f;
        card.DOScale(1f, 0.3f).SetEase(Ease.OutBack).SetLink(gameObject);
    }

    // dong canvas sau time giay, 0 la dong ngay
    public virtual void Close(float time)
    {
        if (time <= 0f) CloseDirectly();
        else Invoke(nameof(CloseDirectly), time);
    }

    // dong canvas ngay lap tuc
    public virtual void CloseDirectly()
    {
        CancelInvoke(nameof(CloseDirectly));
        if (isDestroyOnClose) Destroy(gameObject);
        else gameObject.SetActive(false);
    }

    // nut Back cua Android, canvas nao khong cho dong thi override
    public virtual void OnBackButton()
    {
        if (isPopup) Close(0f);
    }

    // chua tai tho va thanh dieu huong cua may
    private void ApplySafeArea()
    {
        if (safeArea == null) return;
        Rect area = Screen.safeArea;
        safeArea.anchorMin = new Vector2(area.xMin / Screen.width, area.yMin / Screen.height);
        safeArea.anchorMax = new Vector2(area.xMax / Screen.width, area.yMax / Screen.height);
        safeArea.offsetMin = Vector2.zero;
        safeArea.offsetMax = Vector2.zero;
    }
}
