using MyNamespace;
using UnityEngine;
using UnityEngine.UI;

// 1 vat trong tab da tim duoc
public class AlbumCell : MonoBehaviour
{
    [SerializeField] private ThemeItem background;
    [SerializeField] private Image image;
    [SerializeField] private GameObject question;

    // chua tim thay thi hien dau hoi
    public void OnInit(Sprite sprite, bool isFound)
    {
        background.SetRole(isFound ? ThemeRole.Cell : ThemeRole.CellOff);
        image.gameObject.SetActive(isFound);
        image.sprite = sprite;
        question.SetActive(!isFound);
    }
}
