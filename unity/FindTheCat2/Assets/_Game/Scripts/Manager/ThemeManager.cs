using UnityEngine;

// Doi giao dien ngay / dem
public class ThemeManager : Singleton<ThemeManager>
{
    [SerializeField] private ThemeSO themeSO;

    private DataManager DataManager => DataManager.Instance;

    public ThemeSO ThemeSO => themeSO;
    public bool IsNight => DataManager.PlayerData.Save.isNightOn;

    // doi mau moi phan tu dang co, phan tu mo sau tu lay mau trong OnEnable
    public void Refresh()
    {
        foreach (ThemeItem item in FindObjectsByType<ThemeItem>(FindObjectsInactive.Include, FindObjectsSortMode.None)) item.Apply();
        foreach (HomeScenery scenery in FindObjectsByType<HomeScenery>(FindObjectsInactive.Include, FindObjectsSortMode.None)) scenery.Apply();
    }
}
