using MyNamespace;
using TMPro;
using UnityEngine;

// 1 dong nhiem vu ngay
public class TaskRow : MonoBehaviour
{
    [SerializeField] private ThemeItem background;
    [SerializeField] private RectTransform fill;
    [SerializeField] private TextMeshProUGUI countText;

    // ve tien do
    public void OnInit(int value, int goal)
    {
        value = Mathf.Min(value, goal);
        background.SetRole(value >= goal ? ThemeRole.BoxDone : ThemeRole.Box);
        fill.anchorMax = new Vector2((float)value / goal, 1f);
        fill.gameObject.SetActive(value > 0);
        countText.text = value + "/" + goal;
    }
}
