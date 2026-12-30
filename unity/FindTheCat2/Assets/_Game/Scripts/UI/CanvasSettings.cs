using MyNamespace;
using UnityEngine;
using UnityEngine.UI;

public class CanvasSettings : HomePopup
{
    [SerializeField] private ToggleButton soundToggle;
    [SerializeField] private ToggleButton musicToggle;
    [SerializeField] private ToggleButton nightToggle;
    [SerializeField] private Button closeButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button homeButton;
    [SerializeField] private GameObject testGroup;           // chi hien trong Editor va ban build thu
    [SerializeField] private Button skipButton;
    [SerializeField] private Button resetButton;

    private GameManager GameManager => GameManager.Instance;
    private PlayerData PlayerData => DataManager.Instance.PlayerData;

    // noi nut voi ham
    private void Awake()
    {
        closeButton.onClick.AddListener(() => Close(0f));
        restartButton.onClick.AddListener(OnRestartButton);
        homeButton.onClick.AddListener(() =>
        {
            Close(0f);
            GameManager.GoHomeWithCover();
        });
        skipButton.onClick.AddListener(() =>
        {
            Close(0f);
            GameManager.SkipLevel();
        });
        resetButton.onClick.AddListener(() =>
        {
            Close(0f);
            GameManager.ResetSave();
        });
    }

    // doc trang thai hien tai, nut choi lai va ve Home chi co trong man choi
    public override void Setup()
    {
        base.Setup();
        PlayerSaveData save = PlayerData.Save;
        soundToggle.OnInit(save.isSoundOn, isOn =>
        {
            save.isSoundOn = isOn;
            PlayerData.SetDirty();
        });
        musicToggle.OnInit(save.isMusicOn, isOn =>
        {
            save.isMusicOn = isOn;
            PlayerData.SetDirty();
            SoundManager.Instance.RefreshMusic();
        });
        nightToggle.OnInit(save.isNightOn, isOn =>
        {
            save.isNightOn = isOn;
            PlayerData.SetDirty();
            ThemeManager.Instance.Refresh();
        });
        bool isInGame = GameManager.GetGameState() == GameState.Playing;
        restartButton.gameObject.SetActive(isInGame);
        homeButton.gameObject.SetActive(isInGame);
        testGroup.SetActive(Debug.isDebugBuild);
    }

    // da tim duoc vat thi hoi lai, chua tim gi thi choi lai luon
    private void OnRestartButton()
    {
        Close(0f);
        int found = 0;
        foreach (Item item in LevelManager.Instance.Level.Items)
        {
            if (item.IsFound) found++;
        }
        if (found == 0) GameManager.Restart();
        else UIManager.Instance.Open<CanvasConfirm>().OnInit("The " + found + " you found will hide again.", GameManager.Restart);
    }
}
