using MyNamespace;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 1 nut o hang duoi Home, chua mo thi xam va ghi level can toi
public class DockButton : MonoBehaviour
{
    [SerializeField] private FeatureType feature;
    [SerializeField] private string title;
    [SerializeField] private Button button;
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private ThemeItem titleTheme;
    [SerializeField] private GameObject badge;
    [SerializeField] private TextMeshProUGUI badgeText;

    public FeatureType Feature => feature;
    public Button Button => button;

    // badgeContent rong thi khong hien dau do
    public void OnInit(bool isUnlocked, int unlockLevel, string badgeContent)
    {
        icon.color = isUnlocked ? Color.white : new Color(0.55f, 0.55f, 0.55f, 0.45f);
        titleText.text = isUnlocked ? title : "Level " + unlockLevel;
        titleTheme.SetRole(isUnlocked ? ThemeRole.TextDock : ThemeRole.TextDockLock);
        bool isBadge = isUnlocked && !string.IsNullOrEmpty(badgeContent);
        badge.SetActive(isBadge);
        if (isBadge) badgeText.text = badgeContent;
    }
}
