using DG.Tweening;
using MyNamespace;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 1 o dem tren thanh tren: hinh vat va so con lai
public class CountSlot : MonoBehaviour
{
    [SerializeField] private ItemType type;
    [SerializeField] private RectTransform icon;
    [SerializeField] private TextMeshProUGUI countText;
    [SerializeField] private GameObject doneIcon;            // dau tich khi tim du, chia khoa khong co
    [SerializeField] private LayoutElement layout;
    [SerializeField] private float wideWidth = 207f;
    [SerializeField] private float narrowWidth = 175.5f;       // co 3 o thi thu hep

    public ItemType Type => type;
    public Vector2 IconPosition => icon.position;

    // doi be ngang theo so o dang hien
    public void SetNarrow(bool isNarrow)
    {
        if (layout != null) layout.preferredWidth = isNarrow ? narrowWidth : wideWidth;
    }

    // vat bat buoc hien so con lai, chia khoa hien so da nhat tren tong
    public void SetCount(int left, int total)
    {
        bool isKey = type == ItemType.Key;
        countText.text = isKey ? (total - left) + "/" + total : left.ToString();
        if (doneIcon == null) return;
        doneIcon.SetActive(left == 0);
        countText.gameObject.SetActive(left > 0);
    }

    // nay len khi vat bay toi
    public void Bump()
    {
        icon.DOKill(true);
        icon.DOPunchScale(Vector3.one * 0.32f, 0.4f, 4, 0.6f).SetLink(gameObject);
    }
}
