using MyNamespace;
using UnityEngine;
using UnityEngine.UI;

// Gan vao Image hoac Text de doi mau theo ngay / dem
public class ThemeItem : MonoBehaviour
{
    [SerializeField] private Graphic graphic;
    [SerializeField] private ThemeRole role;

    // moi lan hien thi lay dung mau hien tai
    private void OnEnable() => Apply();

    // doi vai tro luc dang chay, vi du o nhiem vu vua xong
    public void SetRole(ThemeRole newRole)
    {
        role = newRole;
        Apply();
    }

    // lay mau va hinh tu ThemeSO
    public void Apply()
    {
        ThemeManager manager = ThemeManager.Instance;
        if (manager == null || graphic == null) return;
        ThemeSO.Role data = manager.ThemeSO.GetRole(role);
        graphic.color = manager.IsNight ? data.night : data.day;
        Sprite sprite = manager.IsNight ? data.nightSprite : data.daySprite;
        if (sprite != null && graphic is Image image) image.sprite = sprite;
    }
}
