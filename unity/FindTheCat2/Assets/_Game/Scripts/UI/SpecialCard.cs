using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 1 vat dac biet trong album: hinh, ten va cau chu
public class SpecialCard : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private Image paper;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI lineText;

    // chua tim thay thi hien bong va level can toi
    public void OnInit(SpecialDataSO.Special data, bool isFound, int level)
    {
        image.sprite = data.thumb;
        image.color = isFound ? Color.white : new Color(0f, 0f, 0f, 0.3f);
        paper.color = isFound ? Color.white : new Color(0.93f, 0.9f, 0.86f);
        nameText.text = isFound ? data.name : "Level " + level;
        lineText.text = isFound ? data.topText + " " + data.bottomText : "";
    }
}
