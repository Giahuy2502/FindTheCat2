using System;
using System.Collections;
using MyNamespace;
using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    private GameState gameState = GameState.OnMain;
    private Coroutine playRoutine;

    private LevelManager LevelManager => LevelManager.Instance;
    private DataManager DataManager => DataManager.Instance;
    private UIController UIController => UIController.Instance;
    private UIManager UIManager => UIManager.Instance;

    // cho duy nhat quyet dinh co nhan cham, chay dong ho va goi y hay khong
    public bool IsPlaying => gameState == GameState.Playing && !UIManager.IsAnyPopupOpened();
    // lay trang thai game hien tai
    public GameState GetGameState() => gameState;

    // cai dat chung va doc save truoc khi moi thu chay
    private void Awake()
    {
        Application.targetFrameRate = 60;
        DataManager.PlayerData.LoadData();
    }

    // tai truoc level trong luc scene Loading con hien
    private void Start()
    {
        SoundManager.Instance.ChangeSound(SoundID.Music, 1f);
        PreloadCurrentLevel();
    }

    // LoadingManager goi khi tai xong. onCovered chay luc man hinh da kin, de go scene Loading
    public void EnterGame(Action onCovered) => playRoutine = StartCoroutine(CoEnterGame(onCovered));

    // che man Loading roi vao Home, lan dau thi vao thang level 1
    private IEnumerator CoEnterGame(Action onCovered)
    {
        yield return UIController.CoCover();
        onCovered?.Invoke();
        PlayerSaveData save = DataManager.PlayerData.Save;
        LevelConfig testConfig = GetTestConfig();
        if (testConfig != null) Play(testConfig);
        else if (save.isTutorialDone || save.level > 1)
        {
            GoHome();
            yield return UIController.CoUncover();
        }
        else PlayGame();
    }

    // trong Editor, bam Play khi dang mo LevelX thi choi luon tranh do. Ban build luon tra ve null
    private LevelConfig GetTestConfig()
    {
#if UNITY_EDITOR
        int mapId = UnityEditor.SessionState.GetInt("Game.TestMap", 0);
        for (int level = 1; mapId > 0 && level <= 100; level++)
        {
            LevelConfig config = DataManager.MapDataSO.GetNormal(level);
            if (config.mapId == mapId) return config;
        }
#endif
        return null;
    }

    // tai truoc tranh cua level nguoi choi sap vao
    public void PreloadCurrentLevel()
    {
        DataManager.PreloadLevel(DataManager.MapDataSO.GetNormal(DataManager.PlayerData.Save.level).mapId);
    }

    // choi level hien tai cua nguoi choi, nut Play goi vao day
    public void PlayGame() => Play(DataManager.MapDataSO.GetNormal(DataManager.PlayerData.Save.level));

    // choi lai man dang choi tu dau
    public void Restart()
    {
        LevelConfig config = LevelManager.Config;
        if (config.mode == LevelMode.Normal) RewardManager.Instance.OnRestart();
        Play(config);
    }

    // choi Daily cua 1 ngay
    public void PlayDaily(DateTime date, DailyMode mode, int itemAmount)
    {
        Play(DataManager.MapDataSO.GetDaily(date, mode, itemAmount));
    }

    // nut thu: bo qua level hien tai
    public void SkipLevel()
    {
        PlayerSaveData save = DataManager.PlayerData.Save;
        save.level++;
        save.playing = new PlayingSave();
        save.isTutorialDone = true;
        DataManager.PlayerData.SetDirty();
        GoHomeWithCover();
    }

    // nut thu: xoa save va choi lai tu level 1, giu cai dat am thanh
    public void ResetSave()
    {
        DataManager.PlayerData.ResetData();
        PlayGame();
    }

    // vao 1 man theo cau hinh, dung chung cho level thuong va Daily
    public void Play(LevelConfig config)
    {
        if (playRoutine != null) StopCoroutine(playRoutine);
        playRoutine = StartCoroutine(CoPlay(config));
    }

    // ve Home co man che, dung khi bam nut hoac xem xong man thang
    public void GoHomeWithCover(bool isLevelUp = false, Action onDone = null)
    {
        if (playRoutine != null) StopCoroutine(playRoutine);
        playRoutine = StartCoroutine(CoGoHome(isLevelUp, onDone));
    }

    // che man hinh roi moi doi man
    private IEnumerator CoGoHome(bool isLevelUp, Action onDone)
    {
        gameState = GameState.Loading;
        yield return UIController.CoCover();
        GoHome(isLevelUp);
        onDone?.Invoke();
        yield return UIController.CoUncover();
    }

    // bo man dang choi va ve Home
    public void GoHome(bool isLevelUp = false)
    {
        gameState = GameState.OnMain;
        LevelManager.Despawn();
        PreloadCurrentLevel();
        UIController.ShowHome(isLevelUp);
    }

    // LevelManager goi khi du vat, het tim hoac het gio
    public void OnEndGame(bool isWin)
    {
        if (gameState != GameState.Playing) return;
        gameState = GameState.EndGame;
        if (isWin) UIController.ShowWin(LevelManager.Config);
        else UIController.ShowFail(LevelManager.Config);
    }

    // xem xong quang cao o CanvasFail
    public void Revive()
    {
        LevelManager.AddRevive();
        gameState = GameState.Playing;
    }

    // trinh tu vao man: che, don level cu, tai level moi, mo ra
    private IEnumerator CoPlay(LevelConfig config)
    {
        gameState = GameState.Loading;
        yield return UIController.CoCover();                  // che man hinh
        LevelManager.Despawn();
        Level level = null;
        yield return DataManager.CoLoadLevel(config.mapId, UIController.UpdateLoading, result => level = result);
        if (level == null)
        {
            GoHome();
            UIController.ShowLoadFail();                      // cho nguoi choi thu lai, khong de ket man che
            yield return UIController.CoUncover();
            yield break;
        }
        LevelManager.OnInit(config, level);
        UIController.ShowGamePlay(config);
        yield return UIController.CoUncover();
        if (config.mode == LevelMode.Daily) yield return UIController.CoCountDown();
        gameState = GameState.Playing;
        LevelManager.OnStart();
    }
}
