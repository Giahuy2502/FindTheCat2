using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 1 o ngay trong lich Daily
public class DayCell : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private CanvasGroup group;
    [SerializeField] private TextMeshProUGUI dayText;
    [SerializeField] private ThemeItem textTheme;
    [SerializeField] private GameObject selected;
    [SerializeField] private GameObject cup;

    public Button Button => button;

    // day = 0 la o trong
    public void OnInit(int day, bool isOpen, bool isWon, bool isSelected)
    {
        group.alpha = day == 0 ? 0f : isOpen ? 1f : 0.38f;
        button.interactable = day > 0 && isOpen;
        dayText.text = day.ToString();
        dayText.gameObject.SetActive(!isWon);
        cup.SetActive(isWon);
        selected.SetActive(isSelected);
        textTheme.Apply();
        if (isSelected) dayText.color = Color.white;
    }
}
