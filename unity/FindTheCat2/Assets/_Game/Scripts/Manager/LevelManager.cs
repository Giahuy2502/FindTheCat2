using System.Collections.Generic;
using MyNamespace;
using UnityEngine;

public class LevelManager : Singleton<LevelManager>
{
    [SerializeField] private CameraController cameraController;
    [SerializeField] private DailyConfigSO dailyConfigSO;
    [SerializeField] private Material normalMaterial;
    [SerializeField] private Material grayMaterial;          // Daily ve den trang
    private Level level;
    private int heart;
    private float timeLeft;
    private bool isUsedHint;

    private GameManager GameManager => GameManager.Instance;
    private DataManager DataManager => DataManager.Instance;
    private UIController UIController => UIController.Instance;
    private RewardManager RewardManager => RewardManager.Instance;
    private HelpManager HelpManager => HelpManager.Instance;
    private EffectManager EffectManager => EffectManager.Instance;
    private TutorialManager TutorialManager => TutorialManager.Instance;
    private PlayingSave Playing => DataManager.PlayerData.Save.playing;

    public Level Level => level;
    public int Heart => heart;
    public float TimeLeft => timeLeft;
    public bool IsUsedHint => isUsedHint;
    public LevelConfig Config => level != null ? level.Config : null;
    private bool IsDaily => Config != null && Config.mode == LevelMode.Daily;

    // chuan bi level vua tai xong: camera, tim, dong ho, van do
    public void OnInit(LevelConfig config, Level newLevel)
    {
        level = newLevel;
        level.OnInit(config);
        level.SetMaterial(IsDaily ? grayMaterial : normalMaterial);   // scene dung lai nen phai dat lai moi lan
        cameraController.OnInit(UIController.GetTopBarHeight());
        EffectManager.OnInit();
        isUsedHint = false;
        if (IsDaily)
        {
            heart = dailyConfigSO.Heart;
            timeLeft = dailyConfigSO.GetMode(config.dailyMode).second;
        }
        else RestoreFound();
    }

    // goi khi nguoi choi bat dau duoc cham
    public void OnStart()
    {
        HelpManager.OnInit(level);
        TutorialManager.OnInit(level);
        TutorialManager.ShowIntro();
        if (level.CountLeft() == 0) OnWin();                  // ban cap nhat bot vat, save cu da tim du
    }

    // don level khi doi man hoac ve Home
    public void Despawn()
    {
        if (level == null) return;
        EffectManager.Despawn();
        HelpManager.Despawn();
        TutorialManager.Despawn();
        level = null;
        DataManager.DespawnCurrentLevel();
        SimplePool.CollectAll();
    }

    // dem gio, chi chay trong Daily
    private void Update()
    {
        if (!GameManager.IsPlaying || !IsDaily) return;
        timeLeft = Mathf.Max(0f, timeLeft - Mathf.Min(Time.unscaledDeltaTime, 1f));
        UIController.UpdateTime(timeLeft);
        if (timeLeft <= 0f) GameManager.OnEndGame(false);
    }

    // InputManager goi khi xac nhan la cham, khong phai keo
    public void OnTap(Vector3 worldPos, float dpPerUnit)
    {
        Item item = level.FindAt(worldPos, dpPerUnit);
        if (item != null) OnItemFound(item);
        else OnMiss(worldPos);
    }

    // Duong duy nhat khi tim duoc vat: cham tay, dua phep deu di qua day.
    // Thu tu co y nghia: luu truoc, hien hieu ung sau, xet thang cuoi cung
    public void OnItemFound(Item item, bool isQuiet = false)
    {
        if (level == null || item.IsFound) return;
        level.SetFound(item, IsDaily);
        if (IsDaily) item.SetMaterial(normalMaterial);        // tim duoc thi len mau
        else Playing.foundIds.Add(item.Id);
        RewardManager.OnItemFound(item, Config);
        DataManager.PlayerData.SetDirty();

        int left = level.CountLeft();
        bool isShow = item.IsSpecial && !isQuiet;            // dua phep tim ho thi bay nhu vat thuong
        if (isShow)
        {
            EffectManager.CountFound();
            UIController.ShowSpecial(item, () => TutorialManager.OnAction(TutorialAction.Found));
        }
        else EffectManager.PlayFound(item, left == 0, isQuiet);
        UIController.UpdateCount(item.Type, level.CountLeft(item.Type));
        HelpManager.OnItemFound(left);
        if (!isShow) TutorialManager.OnAction(TutorialAction.Found);
        if (left == 0) OnWin();
    }

    // ghi nho da dung kinh lup, de xet dau No hints
    public void OnHintUsed() => isUsedHint = true;

    // cong tim va gio khi xem xong quang cao
    public void AddRevive()
    {
        heart = Mathf.Max(1, heart + 1);
        timeLeft += dailyConfigSO.ReviveSecond;
        UIController.UpdateHeart(heart);
    }

    // xu ly khi cham khong trung gi
    private void OnMiss(Vector3 worldPos)
    {
        EffectManager.PlayMiss(worldPos, IsDaily);
        if (IsDaily) cameraController.Shake();
        if (!IsDaily) return;                                 // level thuong cham truot khong sao
        heart--;
        UIController.UpdateHeart(heart);
        if (heart > 0) return;
        GameManager.OnEndGame(false);
    }

    // tang level va luu ngay luc thang: tat app giua man thang cung khong mat
    private void OnWin()
    {
        RewardManager.OnWin(Config);
        DataManager.PlayerData.SetDirty();
        DataManager.PlayerData.SaveBackup();
        GameManager.OnEndGame(true);
    }

    // an lai cac vat da tim cua level dang choi do
    private void RestoreFound()
    {
        if (Playing.level != Config.level)
        {
            Playing.level = Config.level;
            Playing.isWandUsed = false;
            Playing.foundIds.Clear();
        }
        List<int> levelIds = new List<int>();
        foreach (Item item in level.Items) levelIds.Add(item.Id);
        Playing.foundIds = FoundRule.Restore(Playing.foundIds, levelIds);
        foreach (Item item in level.Items)
        {
            if (Playing.foundIds.Contains(item.Id)) level.SetFound(item, false);
        }
        DataManager.PlayerData.SetDirty();
    }
}
