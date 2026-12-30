using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 1 hinh trong tab Collection
public class AlbumCard : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private Image paper;
    [SerializeField] private TextMeshProUGUI nameText;

    // chua co thi hien bong den va level can toi
    public void OnInit(AlbumDataSO.Card card, bool isOwned, int level)
    {
        image.sprite = card.sprite;
        image.color = isOwned ? Color.white : new Color(0f, 0f, 0f, 0.3f);
        paper.color = isOwned ? Color.white : new Color(0.93f, 0.9f, 0.86f);
        nameText.text = isOwned ? card.name : "Level " + level;
    }
}
