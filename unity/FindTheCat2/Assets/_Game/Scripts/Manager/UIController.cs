using System;
using System.Collections;
using MyNamespace;
using UnityEngine;

// Quyet dinh khi nao hien canvas nao. UIManager chi mo va dong
public class UIController : Singleton<UIController>
{
    private const float WIN_DELAY = 2.15f;                   // cho vat cuoi bay xong
    private const float SPECIAL_WIN_DELAY = 0.7f;            // vat cuoi la vat dac biet thi da co man rieng

    [SerializeField] private CameraController cameraController;
    [SerializeField] private Canvas mainCanvas;
    private Coroutine flowRoutine;

    private UIManager UIManager => UIManager.Instance;
    private GameManager GameManager => GameManager.Instance;
    private LevelManager LevelManager => LevelManager.Instance;
    private RewardManager RewardManager => RewardManager.Instance;
    private CanvasGamePlay GamePlay => UIManager.GetUI<CanvasGamePlay>();

    // mo Home, isLevelUp thi co hieu ung them anh moi len day
    public void ShowHome(bool isLevelUp)
    {
        StopFlow();
        SimplePool.CollectAll();
        UIManager.CloseUI<CanvasGamePlay>();
        UIManager.CloseUI<CanvasVictory>();
        UIManager.CloseUI<CanvasNewAlbum>();
        UIManager.CloseUI<CanvasFail>();
        UIManager.CloseUI<CanvasSettings>();
        UIManager.CloseUI<CanvasConfirm>();
        UIManager.Open<CanvasHome>().OnInit(isLevelUp);
        flowRoutine = StartCoroutine(CoHomePopups(isLevelUp ? 1.3f : 0.3f));
    }

    // ve lai Home sau khi dong popup, vi so do va dau bao co the da doi
    public void RefreshHome()
    {
        if (UIManager.IsOpened<CanvasHome>()) UIManager.GetUI<CanvasHome>().OnInit(false);
    }

    // vao man choi
    public void ShowGamePlay(LevelConfig config)
    {
        StopFlow();
        UIManager.CloseUI<CanvasHome>();
        UIManager.CloseUI<CanvasVictory>();
        UIManager.CloseUI<CanvasSettings>();
        UIManager.CloseUI<CanvasConfirm>();
        UIManager.CloseUI<CanvasFail>();
        UIManager.CloseUI<CanvasDaily>();
        UIManager.Open<CanvasGamePlay>().OnInit(config);
        UpdateHeart(LevelManager.Heart);
        UpdateTime(LevelManager.TimeLeft);
    }

    // thang: cho vat cuoi bay xong, chup anh ca dan roi di tiep
    public void ShowWin(LevelConfig config)
    {
        StopFlow();
        flowRoutine = StartCoroutine(CoWin(config));
    }

    // thua Daily
    public void ShowFail(LevelConfig config)
    {
        bool isTimeUp = LevelManager.TimeLeft <= 0f;
        UIManager.Open<CanvasFail>().OnInit(isTimeUp, LevelManager.Level.CountLeft(ItemType.Main));
        SoundManager.Instance.PlayFx(FxID.Lose);
    }

    // man rieng khi tim duoc vat dac biet
    public void ShowSpecial(Item item, Action onDone) => UIManager.Open<CanvasSpecial>().OnInit(LevelManager.Level, item, onDone);

    // bao tai level loi
    public void ShowLoadFail() => EffectManager.Instance.PlayNotice("Could not load. Try again!");

    // het kinh lup
    public void ShowNoHint() => UIManager.Open<CanvasNoHint>();

    // hien popup nhan qua. Qua da cong vao save truoc khi goi
    public void ShowGift(string title, int hint, bool isAdMultiply, Action onClose)
    {
        UIManager.Open<CanvasGift>().OnInit(title, hint, isAdMultiply, onClose);
    }

    // che man hinh truoc khi doi man
    public IEnumerator CoCover() => UIManager.Open<CanvasTransition>().CoCover();

    // mo man che
    public IEnumerator CoUncover() => UIManager.GetUI<CanvasTransition>().CoUncover();

    // cap nhat thanh nap khi level tai lau
    public void UpdateLoading(float progress) => UIManager.GetUI<CanvasTransition>().UpdateProgress(progress);

    // dem 3 2 1 truoc khi Daily bat dau
    public IEnumerator CoCountDown()
    {
        foreach (string text in new[] { "3", "2", "1", "Go!" })
        {
            EffectManager.Instance.PlayCount(text);
            SoundManager.Instance.PlayFx(text == "Go!" ? FxID.CountGo : FxID.Count);
            yield return new WaitForSeconds(0.7f);
        }
    }

    // chieu cao phan man hinh bi thanh tren che, tinh theo pixel
    public float GetTopBarHeight()
    {
        float notch = Screen.height - Screen.safeArea.yMax;
        return notch + Variables.TOP_BAR_HEIGHT * mainCanvas.scaleFactor;
    }

    // vi tri o dem tren man hinh, hieu ung bay toi day
    public Vector2 GetCountPosition(ItemType type) => GamePlay.GetCountPosition(type);

    // cac ham duoi day chi chuyen tiep cho CanvasGamePlay
    // cap nhat so con lai cua 1 loai vat
    public void UpdateCount(ItemType type, int left) => GamePlay.UpdateCount(type, left);
    // lam o dem nay len khi vat bay toi
    public void BumpCount(ItemType type) => GamePlay.BumpCount(type);
    // cap nhat so tim
    public void UpdateHeart(int heart) => GamePlay.UpdateHeart(heart);
    // cap nhat dong ho
    public void UpdateTime(float time) => GamePlay.UpdateTime(time);
    // cap nhat so kinh lup tren nut
    public void UpdateHint(int hint, bool isFree) => GamePlay.UpdateHint(hint, isFree);
    // hien hoac an nut dua phep
    public void UpdateWand(bool isShow) => GamePlay.UpdateWand(isShow);
    // doi mau thanh tren theo chuoi lien tiep
    public void SetCombo(int step) => GamePlay.SetCombo(step);
    // hien loi dan, time = 0 thi giu toi khi doi cau khac
    public void ShowCoach(string text, float time) => GamePlay.ShowCoach(text, time);
    // an loi dan
    public void HideCoach() => GamePlay.HideCoach();

    // lan luot tung popup khi ve Home: hop qua, moc chia khoa, tinh nang moi. Moi lan 1 cai
    private IEnumerator CoHomePopups(float delay)
    {
        yield return new WaitForSeconds(delay);
        while (true)
        {
            while (UIManager.IsAnyPopupOpened()) yield return null;
            if (!TryShowHomePopup()) yield break;
            yield return null;
        }
    }

    // mo popup tiep theo neu con, tra ve false khi het
    private bool TryShowHomePopup()
    {
        if (RewardManager.TryClaimGift(out int giftHint))
        {
            ShowGift("GIFT UNLOCKED!", giftHint, true, RefreshHome);
            return true;
        }
        if (RewardManager.TryClaimKeyTier(out int keyHint))
        {
            ShowGift("KEY HUNT REWARD", keyHint, false, RefreshHome);
            return true;
        }
        foreach (FeatureType feature in new[] { FeatureType.Daily, FeatureType.Wheel, FeatureType.Tasks, FeatureType.KeyHunt })
        {
            if (!RewardManager.IsUnlocked(feature) || !RewardManager.TrySeeFeature(feature)) continue;
            UIManager.Open<CanvasNewFeature>().OnInit(feature);
            return true;
        }
        return false;
    }

    // trinh tu man thang
    private IEnumerator CoWin(LevelConfig config)
    {
        GamePlay.OnEndGame();
        if (config.mode == LevelMode.Normal) GameManager.PreloadCurrentLevel();   // save da tang level nen day la level ke tiep
        bool isSpecial = UIManager.IsOpened<CanvasSpecial>();
        while (UIManager.IsOpened<CanvasSpecial>()) yield return null;
        yield return new WaitForSeconds(isSpecial ? SPECIAL_WIN_DELAY : WIN_DELAY);
        cameraController.LookAll();
        CanvasVictory victory = UIManager.Open<CanvasVictory>();
        victory.OnInit(LevelManager.Level, LevelManager.IsUsedHint);
        yield return victory.CoWaitDone();

        if (config.mode == LevelMode.Daily)
        {
            GameManager.GoHomeWithCover(false, () => ShowDailyAfterWin(config));
            yield break;
        }
        int card = RewardManager.GetCardOnWin(config.level);
        if (card >= 0)
        {
            bool isDone = false;
            UIManager.Open<CanvasNewAlbum>().OnInit(card, () => isDone = true);
            victory.CloseDirectly();
            while (!isDone) yield return null;
        }
        AdsManager.Instance.TryShowInterstitial(() => GameManager.GoHomeWithCover(true));
    }

    // thang Daily xong thi ve lai lich, lan dau trong ngay thi nhan qua truoc
    private void ShowDailyAfterWin(LevelConfig config)
    {
        void OpenDaily() => UIManager.Open<CanvasDaily>().OnInit(config.date, config.dailyMode);
        if (RewardManager.IsFirstDailyWin) ShowGift("DAILY REWARD", RewardManager.DailyWinHint, false, OpenDaily);
        else OpenDaily();
    }

    // dung chuoi popup dang chay khi doi man
    private void StopFlow()
    {
        if (flowRoutine != null) StopCoroutine(flowRoutine);
        flowRoutine = null;
    }

}
