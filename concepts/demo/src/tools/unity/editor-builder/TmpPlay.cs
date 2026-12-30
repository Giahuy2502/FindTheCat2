using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using MyNamespace;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;

public static class TmpPlay
{
    public static string Log = "";
    public static bool Done = true;
    static int n;
    static CameraController Cam => UnityEngine.Object.FindAnyObjectByType<CameraController>();
    public static void Run(IEnumerator e) { InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus; InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView; if (Touchscreen.current == null) InputSystem.AddDevice<Touchscreen>(); Log = ""; Done = false; System.IO.File.Delete("Temp/Shots/log.txt"); DataManager.Instance.StartCoroutine(Wrap(e)); }
    static IEnumerator Wrap(IEnumerator e) { yield return null; yield return null; yield return null; yield return DataManager.Instance.StartCoroutine(e); Done = true; Log += "[het]"; System.IO.File.WriteAllText("Temp/Shots/log.txt", Log); }
    public static IEnumerator Shot(string name) { yield return new WaitForEndOfFrame(); Texture2D t = ScreenCapture.CaptureScreenshotAsTexture(); System.IO.File.WriteAllBytes("Temp/Shots/" + name + ".png", t.EncodeToPNG()); UnityEngine.Object.Destroy(t); }
    // cham that bang Touchscreen gia
    public static IEnumerator Tap(Vector2 p)
    {
        Touchscreen ts = Touchscreen.current ?? InputSystem.AddDevice<Touchscreen>(); n++;
        InputSystem.QueueStateEvent(ts, new TouchState { touchId = n, phase = UnityEngine.InputSystem.TouchPhase.Began, position = p }); yield return null; yield return null;
        InputSystem.QueueStateEvent(ts, new TouchState { touchId = n, phase = UnityEngine.InputSystem.TouchPhase.Ended, position = p }); yield return null; yield return null;
    }
    public static IEnumerator Drag(Vector2 a, Vector2 b)
    {
        Touchscreen ts = Touchscreen.current ?? InputSystem.AddDevice<Touchscreen>(); n++;
        InputSystem.QueueStateEvent(ts, new TouchState { touchId = n, phase = UnityEngine.InputSystem.TouchPhase.Began, position = a }); yield return null;
        for (int i = 1; i <= 8; i++) { InputSystem.QueueStateEvent(ts, new TouchState { touchId = n, phase = UnityEngine.InputSystem.TouchPhase.Moved, position = Vector2.Lerp(a, b, i / 8f), delta = (b - a) / 8 }); yield return null; }
        InputSystem.QueueStateEvent(ts, new TouchState { touchId = n, phase = UnityEngine.InputSystem.TouchPhase.Ended, position = b }); yield return null; yield return null;
    }
    public static IEnumerator Pinch(Vector2 c, float r0, float r1)
    {
        Touchscreen ts = Touchscreen.current ?? InputSystem.AddDevice<Touchscreen>(); int a = ++n, b = ++n;
        void Q(int id, UnityEngine.InputSystem.TouchPhase ph, float x) => InputSystem.QueueStateEvent(ts, new TouchState { touchId = id, phase = ph, position = c + Vector2.right * x });
        Q(a, UnityEngine.InputSystem.TouchPhase.Began, -r0); Q(b, UnityEngine.InputSystem.TouchPhase.Began, r0); yield return null;
        for (int i = 1; i <= 8; i++) { float r = Mathf.Lerp(r0, r1, i / 8f); Q(a, UnityEngine.InputSystem.TouchPhase.Moved, -r); Q(b, UnityEngine.InputSystem.TouchPhase.Moved, r); yield return null; }
        Q(a, UnityEngine.InputSystem.TouchPhase.Ended, -r1); Q(b, UnityEngine.InputSystem.TouchPhase.Ended, r1); yield return null; yield return null;
    }
    // cham 1 nut dang hien, kiem tra khong bi che
    public static IEnumerator Press(string name)
    {
        Button b = UnityEngine.Object.FindObjectsByType<Button>(FindObjectsSortMode.None).Where(x => x.name == name && x.isActiveAndEnabled).OrderByDescending(x => x.GetComponentInParent<Canvas>().sortingOrder).ThenByDescending(x => x.GetComponentInParent<UICanvas>().transform.GetSiblingIndex()).FirstOrDefault();
        if (b == null) { Log += "KHONG THAY NUT " + name + "\n"; yield break; }
        Vector2 p = ((RectTransform)b.transform).TransformPoint(((RectTransform)b.transform).rect.center);
        List<RaycastResult> hits = new List<RaycastResult>(); EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = p }, hits);
        if (hits.Count == 0 || hits[0].gameObject.GetComponentInParent<Button>() != b) Log += "NUT BI CHE " + name + " boi " + (hits.Count > 0 ? hits[0].gameObject.name : "-") + "\n";
        yield return Tap(p);
    }
    public static IEnumerator TapItem(Item it, bool look = true)
    {
        CameraController c = Cam; if (look) { c.LookAt(it.TouchCenter); yield return new WaitForSeconds(.6f); }
        yield return Tap(c.WorldToScreen(it.TouchCenter)); if (!it.IsFound) Log += "cham khong trung " + it.name + " id " + it.Id + "\n";
    }
    public static IEnumerator W(float s) { yield return new WaitForSeconds(s); }
    public static List<Item> Left() => LevelManager.Instance.Level.Items.Where(i => !i.IsFound && i.Type != ItemType.Key).ToList();
    public static IEnumerator FindAll(int keep = 0) { while (Left().Count > keep && GameManager.Instance.IsPlaying) { yield return TapItem(Left()[0]); yield return W(.1f); } }
    public static IEnumerator WaitState(GameState s, float max = 15) { float t = 0; while (GameManager.Instance.GetGameState() != s && t < max) { t += Time.unscaledDeltaTime; yield return null; } if (t >= max) Log += "cho qua lau " + s + "\n"; }

    public static IEnumerator Tutorial()
    {
        Level lv = LevelManager.Instance.Level; Vector2 mid = new Vector2(540, 1170);
        yield return TapItem(lv.Items[0], false); yield return W(.15f); yield return Shot("t1"); yield return W(.25f); yield return Shot("t2"); yield return W(1.2f); yield return Shot("t3");
        float x = Camera.main.transform.position.x; yield return Drag(mid, mid + new Vector2(-300, 0)); if (Mathf.Abs(Camera.main.transform.position.x - x) < .3f) Log += "keo khong chay\n";
        yield return W(.6f); yield return Shot("t4"); float z = Cam.Scale; yield return Pinch(mid, 120, 260); if (Cam.Scale < z * 1.3f) Log += "chum khong zoom " + z + "->" + Cam.Scale + "\n";
        yield return W(.5f); yield return Shot("t5"); int h = DataManager.Instance.PlayerData.Save.hint; yield return Press("HintButton"); yield return W(.8f); yield return Shot("t6");
        if (DataManager.Instance.PlayerData.Save.hint != h) Log += "hint mien phi bi tru\n"; if (!DataManager.Instance.PlayerData.Save.isTutorialDone) Log += "tutorial chua xong\n";
        yield return FindAll(11); yield return W(.35f); yield return Shot("t7"); Log += "con " + Left().Count + "\n";
    }
    public static IEnumerator Win(string tag)
    {
        yield return FindAll(); yield return W(1f); yield return Shot(tag + "w1"); yield return W(2.1f); yield return Shot(tag + "w2"); yield return W(1.6f); yield return Shot(tag + "w3");
        yield return WaitState(GameState.OnMain, 12); yield return W(.9f); yield return Shot(tag + "h1"); yield return W(1.2f); yield return Shot(tag + "h2");
        PlayerSaveData s = DataManager.Instance.PlayerData.Save; Log += tag + " xong, level " + s.level + " hint " + s.hint + " key " + s.key + "\n";
    }
    public static IEnumerator PlayLevel(string tag)
    {
        yield return Press("PlayButton"); yield return WaitState(GameState.Playing); yield return W(.6f); yield return Shot(tag + "s");
        LevelConfig c = LevelManager.Instance.Config; Log += tag + " map " + c.mapId + " vat " + LevelManager.Instance.Level.Items.Count + "\n";
    }

    static IEnumerator Pop<T>(string n, Action<T> init = null) where T : UICanvas
    {
        T c = UIManager.Instance.Open<T>(); init?.Invoke(c); yield return W(.7f); yield return Shot(n); c.CloseDirectly(); yield return W(.1f);
    }
    public static IEnumerator Popups(string p, bool night)
    {
        PlayerSaveData s = DataManager.Instance.PlayerData.Save; s.isNightOn = night; ThemeManager.Instance.Refresh();
        s.level = 13; s.key = 7; s.keyTier = 2; s.isNewAlbum = true; UIController.Instance.StopAllCoroutines();
        for (int m = 1; m < 4; m++) { MapItems mi = s.collection.Find(x => x.mapId == m); if (mi == null) s.collection.Add(mi = new MapItems { mapId = m }); for (int i = 0; i < 20; i += 2) if (!mi.itemIds.Contains(i)) mi.itemIds.Add(i); }
        UIManager.Instance.GetUI<CanvasHome>().OnInit(false); yield return W(.6f); yield return Shot(p + "home");
        yield return Pop<CanvasSettings>(p + "set"); yield return Pop<CanvasConfirm>(p + "conf", c => c.OnInit("The 3 you found will hide again.", null)); yield return Pop<CanvasNoHint>(p + "nohint");
        yield return Pop<CanvasDaily>(p + "daily", c => c.OnInit(DateTime.Now, DailyMode.Easy)); yield return Pop<CanvasWheel>(p + "wheel"); yield return Pop<CanvasTasks>(p + "tasks"); yield return Pop<CanvasKeyHunt>(p + "keys");
        UIManager.Instance.Open<CanvasAlbum>(); yield return W(.7f); yield return Shot(p + "alb0"); yield return Press("Cats you found"); yield return W(.4f); yield return Shot(p + "alb1"); UIManager.Instance.CloseUI<CanvasAlbum>();
        yield return Pop<CanvasFail>(p + "fail", c => c.OnInit(true, 3)); yield return Pop<CanvasFakeAd>(p + "ad", c => c.OnInit(2f, null));
        CanvasNewAlbum a = UIManager.Instance.Open<CanvasNewAlbum>(); a.OnInit(1, null); yield return W(2.4f); yield return Shot(p + "newalb"); a.CloseDirectly();
    }

    static PlayerSaveData S => DataManager.Instance.PlayerData.Save;
    static void Check(bool ok, string t) => Log += (ok ? "ok  " : "SAI ") + t + "\n";
    static void Quick(int keep) { foreach (Item it in Left().Skip(keep).ToList()) LevelManager.Instance.OnItemFound(it, true); }
    static void Set(int level) { UIController.Instance.StopAllCoroutines(); DataManager.Instance.PlayerData.ResetData(); S.isNightOn = false; ThemeManager.Instance.Refresh(); UIManager.Instance.CloseAll(); S.isTutorialDone = true; S.level = level; for (int i = 0; i < 13; i++) S.seenFeatures.Add(i); GameManager.Instance.GoHome(); }
    static IEnumerator Miss()
    {
        CameraController c = Cam;
        for (int y = 5; y < 16; y++) for (int x = 2; x < 9; x++)
        {
            Vector2 p = new Vector2(Screen.width * x / 10f, Screen.height * y / 20f); Vector3 w = c.ScreenToWorld(p);
            if (LevelManager.Instance.Level.Items.All(i => Vector2.Distance(i.TouchCenter, w) > 1.1f)) { yield return Tap(p); yield break; }
        }
        Log += "khong co cho trong\n";
    }
    static bool Up<T>() where T : UICanvas => UIManager.Instance.IsOpened<T>();
    public static IEnumerator Save8()
    {
        Set(8); yield return W(.5f); yield return PlayLevel("l8"); Level lv = LevelManager.Instance.Level;
        Check(lv.Items.Count == 38, "level 8 co 38 vat: " + lv.Items.Count);
        for (int i = 0; i < 3; i++) yield return TapItem(Left()[0]); yield return TapItem(lv.Items.First(x => x.Type == ItemType.SideA)); yield return W(.2f); yield return Shot("l8a"); yield return TapItem(lv.Items.First(x => x.Type == ItemType.Key)); yield return W(.25f); yield return Shot("l8k");
        yield return W(1f); Check(S.key == 1, "chia khoa " + S.key); List<int> ids = S.playing.foundIds.ToList(); Check(ids.Count == 5, "luu 5 vat");
        yield return Press("SettingsButton"); yield return W(.6f); yield return Shot("l8set"); yield return Press("HomeButton"); yield return WaitState(GameState.OnMain); yield return W(.9f);
        Check(UnityEngine.SceneManagement.SceneManager.sceneCount <= 2, "so scene o Home " + UnityEngine.SceneManagement.SceneManager.sceneCount);
        yield return PlayLevel("l8b"); lv = LevelManager.Instance.Level; Check(lv.Items.Count(x => x.IsFound) == 5 && ids.All(x => lv.Items.First(z => z.Id == x).IsFound), "khoi phuc van do");
        for (int i = 0; i < 4; i++) { yield return Press("HintButton"); yield return W(.7f); yield return TapItem(Left()[0], false); yield return W(.2f); }
        Check(S.hint == 0, "het kinh lup " + S.hint); yield return Press("HintButton"); yield return W(.6f); Check(Up<CanvasNoHint>(), "popup het kinh lup"); yield return Press("AdButton"); yield return W(4f); Check(S.hint == 2, "quang cao cho 2 kinh lup: " + S.hint);
        Quick(5); yield return W(.6f); yield return Shot("l8w"); int n = Left().Count; yield return Press("WandButton"); yield return W(8f); Check(Left().Count == n - 3, "dua phep tim 3: " + n + "->" + Left().Count);
        yield return Press("SettingsButton"); yield return W(.5f); yield return Press("RestartButton"); yield return W(.6f); yield return Shot("l8r"); yield return Press("YesButton"); yield return W(.4f); yield return WaitState(GameState.Playing); Check(S.playing.foundIds.Count == 0 && LevelManager.Instance.Level.Items.All(x => !x.IsFound), "choi lai xoa het");
    }
    public static IEnumerator Hard10()
    {
        Set(10); yield return W(.5f); yield return Shot("l10h"); yield return PlayLevel("l10"); Check(LevelManager.Instance.Config.isHard, "level 10 kho"); Quick(2); yield return W(1.2f);
        yield return Win10(); 
    }
    static IEnumerator Win10()
    {
        yield return FindAll(); yield return W(3.5f); yield return Shot("l10w"); yield return Press("NextButton"); yield return W(3f); yield return Shot("l10n"); if (Up<CanvasNewAlbum>()) yield return Press("ClaimButton"); else Log += "khong thay CanvasNewAlbum\n";
        yield return WaitState(GameState.OnMain); yield return W(2.4f); yield return Shot("l10e"); Check(S.level == 11, "len level " + S.level);
    }
    public static IEnumerator Daily()
    {
        Set(12); yield return W(.5f); yield return Press("Daily"); yield return W(.6f); yield return Press("StartButton"); yield return W(1.2f); yield return Shot("d1"); yield return WaitState(GameState.Playing); yield return W(.3f);
        yield return TapItem(Left()[0]); yield return W(1f); yield return Shot("d2"); float t = LevelManager.Instance.TimeLeft; yield return W(1f); Check(LevelManager.Instance.TimeLeft < t - .8f, "dong ho chay");
        yield return Miss(); yield return W(.15f); yield return Shot("d3"); yield return W(.6f); Check(LevelManager.Instance.Heart == 2, "tim " + LevelManager.Instance.Heart); yield return Miss(); yield return W(.6f); yield return Miss(); yield return W(1.6f); yield return Shot("d4"); Check(Up<CanvasFail>(), "het tim thi thua");
        yield return Press("ReviveButton"); yield return W(4f); Check(GameManager.Instance.IsPlaying && LevelManager.Instance.Heart == 1, "hoi sinh, tim " + LevelManager.Instance.Heart);
        yield return Miss(); yield return W(1.6f); yield return Press("RetryButton"); yield return W(.5f); yield return WaitState(GameState.Playing); Check(LevelManager.Instance.Heart == 3 && Left().Count == 18, "choi lai Daily " + Left().Count);
        int h = S.hint; Quick(1); yield return W(.8f); yield return FindAll(); yield return W(3.4f); yield return Shot("d5"); yield return WaitState(GameState.OnMain, 10); yield return W(1.8f); yield return Shot("d6"); yield return Press("ClaimButton"); yield return W(1.2f); yield return Shot("d7");
        Check(S.dailyWins.Count == 1 && S.level == 12 && S.hint > h, "thang Daily, hint " + h + "->" + S.hint);
    }
    public static IEnumerator Reward()
    {
        Set(12); S.key = 3; S.giftBar = 3; GameManager.Instance.GoHome(); yield return W(2f); yield return Shot("r1"); int h = S.hint; yield return Press("ClaimButton"); yield return W(2f); yield return Shot("r2"); yield return Press("ClaimButton"); yield return W(1.2f); Check(S.key == 3 && S.keyTier == 1 && S.hint == h + 1, "qua + chia khoa: key " + S.key + " tier " + S.keyTier + " hint " + h + "->" + S.hint);
        h = S.hint; yield return Press("Wheel"); yield return W(.6f); yield return Press("SpinButton"); yield return W(1.5f); yield return Shot("r3"); yield return W(4.5f); yield return Shot("r4"); yield return Press("ClaimButton"); yield return W(.8f); yield return Shot("r5"); Check(S.hint > h && S.wheel.spinLeft == 5, "vong quay hint " + h + "->" + S.hint + " con " + S.wheel.spinLeft); yield return Press("CloseButton"); yield return W(.5f);
        S.task = new TaskSave { date = S.task.date, level = 3, item = 60, daily = 1 }; yield return Press("Tasks"); yield return W(.6f); yield return Shot("r6"); h = S.hint; yield return Press("ClaimButton"); yield return W(1f); Check(S.hint == h + 3, "nhiem vu " + h + "->" + S.hint); if (Up<CanvasGift>()) yield return Press("ClaimButton"); yield return W(.6f); yield return Shot("r7");
        Check(!UIManager.Instance.IsAnyPopupOpened() || Up<CanvasTasks>(), "khong con popup la");
    }

    public static IEnumerator All()
    {
        for (int n = 1; n <= 13; n++)
        {
            Set(n); yield return W(.1f); GameManager.Instance.PlayGame(); yield return W(.3f); yield return WaitState(GameState.Playing); Level lv = LevelManager.Instance.Level; LevelConfig c = LevelManager.Instance.Config;
            Cam.LookAll(); yield return W(.5f); yield return Shot("m" + n); Item it = Left()[n % 5]; yield return TapItem(it); yield return W(.3f);
            Check(lv.Items.Count == c.itemIds.Count + c.spotItems.Count && it.IsFound, "level " + n + " map " + c.mapId + " vat " + lv.Items.Count + " scene " + UnityEngine.SceneManagement.SceneManager.sceneCount + " tex " + (UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() >> 20) + "MB");
            if (n == 13) yield return Shot("m13b");
        }
        UIManager.Instance.Open<CanvasSettings>(); yield return W(.3f); UIManager.Instance.OnBackButton(); yield return null; Check(!UIManager.Instance.IsAnyPopupOpened(), "nut Back dong popup");
        yield return W(18f); yield return Shot("m14");
    }

    static Item Sp() => LevelManager.Instance.Level.Items.First(x => x.IsSpecial);
    public static IEnumerator Special()
    {
        Set(1);
        for (int n = 1; n <= 10; n++)
        {
            S.level = n; S.playing = new PlayingSave(); GameManager.Instance.PlayGame(); yield return W(.3f); yield return WaitState(GameState.Playing); UIController.Instance.HideCoach(); Item it = Sp(); int left = LevelManager.Instance.Level.CountLeft(ItemType.Main);
            Cam.LookAt(it.TouchCenter); yield return W(.6f); yield return Shot("s" + n); yield return Tap(Cam.WorldToScreen(it.TouchCenter)); if (n == 1) { yield return W(.12f); yield return Shot("m0"); }
            Check(it.IsFound && Up<CanvasSpecial>() && !GameManager.Instance.IsPlaying, "level " + n + " bam trung, mo man rieng"); yield return W(1.8f); yield return Shot("m" + n); yield return Tap(new Vector2(540, 300)); yield return W(.6f);
            Check(!Up<CanvasSpecial>() && GameManager.Instance.IsPlaying && LevelManager.Instance.Level.CountLeft(ItemType.Main) == left - 1, "  dong lai, con " + (left - 1));
        }
        Check(S.specials.Count == 10, "luu 10 con: " + S.specials.Count);
        GameManager.Instance.GoHome(); yield return W(.5f);
    }
    public static IEnumerator Flow()
    {
        Set(5); yield return W(.5f); yield return Shot("h5"); GameManager.Instance.PlayGame(); yield return W(.3f); yield return WaitState(GameState.Playing); foreach (Item x in Left().Where(x => !x.IsSpecial).ToList()) LevelManager.Instance.OnItemFound(x, true); yield return W(1.2f);
        yield return TapItem(Sp()); yield return W(5.3f); yield return Shot("v1"); yield return W(1.9f); yield return Shot("v2"); yield return W(3f); yield return Shot("na"); Check(Up<CanvasNewAlbum>(), "level 5 nhan hinh album"); yield return Press("ClaimButton"); yield return WaitState(GameState.OnMain); yield return W(2.5f); yield return Shot("h6"); Check(S.level == 6 && RewardManager.Instance.CardCount == 2, "level 6 co 2 hinh");
        yield return Press("AlbumButton"); yield return W(.6f); yield return Shot("a0"); yield return Press("Memes"); yield return W(.4f); yield return Shot("a1"); yield return Press("All cats"); yield return W(.4f); yield return Shot("a2"); UIManager.Instance.CloseUI<CanvasAlbum>();
        Set(26); yield return W(.6f); yield return Shot("h26"); Set(14); yield return W(.6f); yield return Shot("h14");
        S.level = 11; GameManager.Instance.PlayGame(); yield return W(.3f); yield return WaitState(GameState.Playing); Check(!LevelManager.Instance.Level.Items.Any(x => x.IsSpecial), "level 11 khong co con dac biet"); foreach (Item x in Left().Skip(1).ToList()) LevelManager.Instance.OnItemFound(x, true); yield return W(1f); yield return TapItem(Left()[0]); yield return W(5f); yield return Shot("v11"); yield return WaitState(GameState.OnMain); yield return W(.6f); Check(S.level == 12, "len 12");
    }

    public static IEnumerator Home()
    {
        System.IO.Directory.CreateDirectory("Temp/Shots");
        foreach (int n in new[] { 4, 9, 14, 19 })
        {
            Set(n); GameManager.Instance.GoHome(); yield return W(.8f);
            Image im = GameObject.Find("CardRoot").transform.Find("Card").GetComponent<Image>(), bg = UnityEngine.Object.FindAnyObjectByType<CanvasHome>().transform.Find("Background").GetComponent<Image>(); Vector2 p = im.rectTransform.TransformPoint(new Vector2(0, 250));
            yield return Tap(p); yield return W(.6f); yield return Shot("hd" + n); TalkBubble tb = UnityEngine.Object.FindAnyObjectByType<TalkBubble>(); Check(tb != null, "level " + n + " bam vao hinh thi noi, nen " + bg.sprite.name);
            string day = bg.sprite.name; int count = UnityEngine.Object.FindObjectsByType<HomeAir>(FindObjectsSortMode.None).Length;
            yield return Press("SettingsButton"); yield return W(.6f); S.isNightOn = true; ThemeManager.Instance.Refresh(); yield return null; Check(bg.sprite.name == day.Replace("Day", "Night"), "  Night doi ngay sang " + bg.sprite.name + ", vat bay " + count + "->" + UnityEngine.Object.FindObjectsByType<HomeAir>(FindObjectsSortMode.None).Length);
            UIManager.Instance.CloseUI<CanvasSettings>(); yield return W(1.8f); yield return Shot("hn" + n); Check(UnityEngine.Object.FindAnyObjectByType<TalkBubble>() == null, "  bong bong tu an"); S.isNightOn = false;
        }
        for (int i = 0; i < 4; i++) { Tap4(); yield return W(.1f); } yield return W(.8f); RectTransform r = (RectTransform)GameObject.Find("CardRoot").transform; Check(Mathf.Abs(r.anchoredPosition.y - 558) < 1 && Mathf.Abs(r.localScale.x - 1) < .02f, "bam lien tuc van dung cho " + r.anchoredPosition.y);
        yield return Press("PlayButton"); yield return WaitState(GameState.Playing); yield return W(.5f); GameManager.Instance.GoHome(); yield return W(1f); Check(GameObject.Find("CardRoot") != null, "vao choi roi ve Home");
    }
    static void Tap4() => GameObject.Find("CardRoot").transform.Find("Card").GetComponent<Button>().onClick.Invoke();
}
