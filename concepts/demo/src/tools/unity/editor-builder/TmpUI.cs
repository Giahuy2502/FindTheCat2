using System.Collections.Generic;
using System.Linq;
using MyNamespace;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using static K;
using AL = TMPro.TextAlignmentOptions;

public static class TmpUI
{
    static T Root<T>(UILayer layer, bool popup, out RectTransform root) where T : UICanvas
    {
        root = N(null, typeof(T).Name).Fill();
        T c = root.gameObject.AddComponent<T>();
        Sets(c, new { layer, isPopup = popup });
        return c;
    }
    static RectTransform Safe(UICanvas c) { RectTransform s = N(c.transform, "SafeArea").Fill(); Set(c, "safeArea", s); return s; }
    static void Out(Component c) => Save(c, "Resources/UI/" + c.name + ".prefab");

    // tam bang go co ruy bang, tra ve khung xep doc
    static T Popup<T>(string title, string rib, bool hasX, out RectTransform card, out TextMeshProUGUI titleText, out Button x) where T : UICanvas
    {
        T c = Root<T>(UILayer.Popup, true, out RectTransform root);
        I(root, "Dim", null, "#140c1ec4", true).Fill();
        card = N(root, "Card").At(.5f, .5f, 0, 0, 422, 300);
        card.Lay(true, 12, 23, 23, 48, 24, false, true);
        card.GetComponent<VerticalLayoutGroup>().childForceExpandWidth = true;
        Bg(card, "card", ThemeRole.Card);
        Set(c, "card", card);
        RectTransform r = N(card, "Ribbon").At(.5f, 1, 0, 27, 346, 58, 2);
        r.anchoredPosition = new Vector2(0, -2); r.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
        Bg(r, "rib_" + rib);
        titleText = K.T(r, "Title", title, 33, "Rib" + char.ToUpper(rib[0]) + rib.Substring(1)).Fill();
        x = null;
        if (hasX)
        {
            x = Round(card, "CloseButton", "round_x", "ic_x", 28).At(1, 1, 12, 15, 46, 46);
            x.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            Set(c, "closeButton", x);
        }
        return c;
    }
    static TextMeshProUGUI Para(Transform p, string n, string s) => T(p, n, s, 18, "#7a5638", ThemeRole.TextSub).Wrap();

    static T Full<T>(string title, out RectTransform col) where T : UICanvas
    {
        T c = Root<T>(UILayer.Popup, true, out RectTransform root);
        I(root, "Dim", null, "#120c18e6", true).Fill();
        I(root, "Glow", "glow").At(.5f, .55f, 0, 0, 900, 900);
        col = N(root, "Column").At(.5f, .5f, 0, 0, 440, 700);


        return c;
    }

    public static void Rewards()
    {
        CanvasGift g = Full<CanvasGift>("", out RectTransform col);
        col.Lay(true, 6, 0, 0, 0, 0, false, true);
        TextMeshProUGUI t = T(col, "Title", "GIFT UNLOCKED!", 38, "Ink"); t.LE(46);
        N(col, "Gap").LE(30);
        Image icon = I(col, "Icon", "Icons/Icon_Hint").LE(269, 269);
        RectTransform rib = N(col, "Ribbon").LE(58, 269); Bg(rib, "rib_blue");
        TextMeshProUGUI am = T(rib, "Amount", "+2 hints", 33, "RibBlue").Fill(); rib.localRotation = Quaternion.Euler(0, 0, 2);
        N(col, "Gap2").LE(38);
        Button claim = B(col, "ClaimButton", "green", "Claim").LE(58, 346), ad = B(col, "AdButton", "gold", "Claim 6", 58, 25, "ic_play").LE(58, 346);
        Sets(g, new { titleText = t, icon = icon.rectTransform, amountText = am, claimButton = claim, adButton = ad, adText = ad.Label() });
        Out(g);

        CanvasNewAlbum a = Full<CanvasNewAlbum>("", out col);
        T(col, "Title", "New album photo!", 38, "Ink").At(.5f, .5f, 0, 285, 440, 46);
        RectTransform ph = N(col, "Photo").At(.5f, .5f, 0, 20, 336, 409, 2.5f); Bg(ph, "pola");
        RectTransform shot = N(ph, "Shot").At(.5f, 1, 0, -14, 308, 308); I(shot, "Back", "photo_bg", "#fff", false, false).Fill();
        Image im = I(shot, "Image", "Album/Album_1").At(.5f, .5f, 0, 0, 271, 271);
        TextMeshProUGUI nm = T(ph, "Name", "Howdy Dealer", 33).At(.5f, 0, 0, 39, 316, 38), st = T(ph, "Story", "Story", 19, "#8b6b4c").At(.5f, 0, 0, 14, 316, 24);
        Button ok = B(col, "ClaimButton", "green", "Stick it in").At(.5f, .5f, 0, -258, 346, 58);
        Sets(a, new { albumDataSO = SO<AlbumDataSO>(), photo = ph, image = im, nameText = nm, storyText = st, claimButton = ok });
        Out(a);

        CanvasVictory v = Root<CanvasVictory>(UILayer.Popup, false, out RectTransform root);
        Image dim = I(root, "Dim", null, "#140c1e99", true).Fill(); CanvasGroup dg = dim.gameObject.AddComponent<CanvasGroup>();
        RectTransform photo = N(root, "Photo").At(.5f, .5f, 0, 0, 422, 495, 2.5f); Bg(photo, "pola");
        Image mask = I(photo, "Shot", "white", "#f6cf9d", false, false).At(.5f, 1, 0, -14, 394, 394); mask.gameObject.AddComponent<Mask>();
        Image back = I(mask.transform, "Background", "Thumbs/Map_01").At(.5f, .5f, 0, 0, 536, 536);
        RectTransform crowd = N(mask.transform, "Crowd").Fill();
        Image member = I(crowd, "Member", "Album/Album_1").At(.5f, 0, 0, 0, 80, 80); member.rectTransform.pivot = new Vector2(.5f, 0); member.gameObject.SetActive(false);
        TextMeshProUGUI map = T(photo, "Name", "Garage Sale", 33).At(.5f, 0, 0, 39, 400, 38), cnt = T(photo, "Count", "All 20 cats found", 19, "#8b6b4c").At(.5f, 0, 0, 14, 400, 24);
        RectTransform stamp = N(photo, "Stamp").At(1, 0, -10, 12, 82, 82, -14); Bg(stamp, "stamp");
        TextMeshProUGUI s = T(stamp, "Text", "No\nhints!", 20, "#d0453a").Fill(); s.lineSpacing = -20;
        Image next = I(root, "NextButton", null, "#ffffff00", true).Fill(); Button nb = next.gameObject.AddComponent<Button>(); nb.transition = Selectable.Transition.None;
        Image fl = I(root, "Flash", null, "#ffffff00").Fill();
        Sets(v, new { albumDataSO = SO<AlbumDataSO>(), dim = dg, photo, background = back, crowd, crowdPrefab = member, mapText = map, countText = cnt, stamp, flash = fl, nextButton = nb });
        Out(v);
    }

    static ToggleButton Tog(Transform p, string n, string icon)
    {
        RectTransform r = N(p, n); r.LE(85, 80);
        RectTransform b = N(r, "Button").At(.5f, 1, 0, 0, 62, 62);
        Image bg = Bg(b, "round_big", null, "#fff", true);
        Button bt = Click(b, bg);
        I(b, "Icon", icon).At(.5f, .5f, 0, 0, 37, 37);
        RectTransform sl = N(b, "Slash").At(.5f, .5f, 0, 0, 6, 51, -45); Bg(sl, "slash"); sl.gameObject.SetActive(false);
        T(r, "Text", n, 15, "#7a5638", ThemeRole.TextSub).At(.5f, 0, 0, 0, 80, 18);
        ToggleButton t = r.gameObject.AddComponent<ToggleButton>();
        Sets(t, new { button = bt, background = bg, onSprite = S("round_big"), offSprite = S("round_off"), slash = sl.gameObject });
        return t;
    }
    static Button Tab(Transform p, string text, out GameObject sel)
    {
        RectTransform r = N(p, text); r.LE(44); r.GetComponent<LayoutElement>().flexibleWidth = 1;
        Button b = Click(r, Bg(r, "tab_off", ThemeRole.TabOff, "#fff", true));
        T(r, "Text", text, 18, "#7a5638", ThemeRole.TextSub).Fill();
        RectTransform on = N(r, "Selected").Fill(); Bg(on, "tab_on"); T(on, "Text", text, 18).Fill();
        sel = on.gameObject; return b;
    }
    static RectTransform Row(Transform p, string n, float h, float space = 8)
    {
        RectTransform r = N(p, n); r.LE(h); r.Lay(false, space); return r;
    }
    // dong mau nen bo goc: trai va phai
    static ThemeItem Line(Transform p, string n, out RectTransform l, out RectTransform r)
    {
        RectTransform q = N(p, n); q.LE(48);
        Image bg = Bg(q, "rect14", ThemeRole.Box);
        l = N(q, "Left").Fill(14, 0, 14, 0); l.Lay(false, 7, 0, 0, 0, 0, false, false, TextAnchor.MiddleLeft);
        r = N(q, "Right").Fill(14, 0, 14, 0); r.Lay(false, 7, 0, 0, 0, 0, false, false, TextAnchor.MiddleRight);
        return bg.GetComponent<ThemeItem>();
    }

    public static void Popups()
    {
        RectTransform c; TextMeshProUGUI t; Button x;
        var set = Popup<CanvasSettings>("Settings", "coral", true, out c, out t, out x);
        RectTransform tg = N(c, "Toggles"); tg.LE(103); tg.Lay(false, 8); Bg(tg, "rect14", ThemeRole.Box);
        ToggleButton a1 = Tog(tg, "Sound", "ic_snd"), a2 = Tog(tg, "Music", "ic_mus"), a3 = Tog(tg, "Night", "ic_moon");
        Button re = B(c, "RestartButton", "green", "Restart level"), ho = B(c, "HomeButton", "coral", "Home");
        RectTransform test = N(c, "TestGroup"); test.Lay(true, 10); test.GetComponent<VerticalLayoutGroup>().childForceExpandWidth = true;
        T(test, "Text", "For testing only", 20, "#2f211b", ThemeRole.TextMain, AL.Left);
        Button sk = B(test, "SkipButton", "gold", "Skip level", 48, 20), rs = B(test, "ResetButton", "gold", "Start over", 48, 20);
        Sets(set, new { soundToggle = a1, musicToggle = a2, nightToggle = a3, restartButton = re, homeButton = ho, testGroup = test.gameObject, skipButton = sk, resetButton = rs });
        Out(set);

        var cf = Popup<CanvasConfirm>("Restart?", "coral", true, out c, out t, out x);
        Sets(cf, new { contentText = Para(c, "Text", "The 3 you found will hide again."), yesButton = B(c, "YesButton", "green", "Restart level"), noButton = B(c, "NoButton", "coral", "Keep playing") });
        Out(cf);

        var nh = Popup<CanvasNoHint>("No hints left", "coral", true, out c, out t, out x);
        Para(c, "Text", "Watch a video for 2 more, or keep looking. Cats meow when you are stuck.");
        Set(nh, "adButton", B(c, "AdButton", "green", "Get 2 hints", 58, 25, "ic_play"));
        Out(nh);

        var nf = Popup<CanvasNewFeature>("New!", "purple", false, out c, out t, out x);
        Sets(nf, new
        {
            contentText = Para(c, "Text", "Daily Challenge is open: race the clock."),
            okButton = B(c, "OkButton", "green", "Nice"),
            infos = new[] { new { feature = FeatureType.Daily, content = "Daily Challenge is open: race the clock." }, new { feature = FeatureType.Wheel, content = "The wheel is open: one free spin a day." }, new { feature = FeatureType.Tasks, content = "Daily tasks are open: three small goals each day." }, new { feature = FeatureType.KeyHunt, content = "Key Hunt is open: 3 keys hide in every level." } }
        });
        Out(nf);

        var fa = Popup<CanvasFail>("Time is up", "blue", true, out c, out t, out x);
        I(c, "Image", "Album/Album_3").LE(170);
        TextMeshProUGUI left = Para(c, "Text", "Only 3 cats to go");
        Sets(fa, new { titleText = t, leftText = left, reviveButton = B(c, "ReviveButton", "green", "Keep going: +30 s, +1 heart", 58, 23, "ic_play"), retryButton = B(c, "RetryButton", "gold", "Try again") });
        Out(fa);

        var ad = Popup<CanvasFakeAd>("Reward video", "blue", false, out c, out t, out x);
        Para(c, "Text", "Placeholder. No real ad plays yet.");
        Set(ad, "fill", Bar(c, "Bar", 28, "#35b93a", out _));
        Out(ad);

        var ta = Popup<CanvasTasks>("Daily Tasks", "gold", true, out c, out t, out x);
        TaskRow TR(string n)
        {
            ThemeItem bg = Line(c, n, out RectTransform l, out RectTransform r);
            T(l, "Text", n, 19, "#2f211b", ThemeRole.TextMain);
            RectTransform f = Bar(r, "Bar", 20, "#35b93a", out RectTransform bar); bar.LE(20, 92);
            TextMeshProUGUI ct = T(r, "Count", "0/3", 17, "#2f211b", ThemeRole.TextMain, AL.Right); ct.LE(-1, 46);
            TaskRow k = bg.transform.parent.gameObject.AddComponent<TaskRow>(); Sets(k, new { background = bg, fill = f, countText = ct }); return k;
        }
        TaskRow r1 = TR("Finish levels"), r2 = TR("Find cats"), r3 = TR("Win a Daily");
        Para(c, "Text", "Finish all three for 3 hints. New tasks at midnight.");
        Button cl = B(c, "ClaimButton", "green", "Claim 3 hints");
        Sets(ta, new { levelRow = r1, itemRow = r2, dailyRow = r3, claimButton = cl, claimText = cl.Label() });
        Out(ta);

        var kh = Popup<CanvasKeyHunt>("Key Hunt", "gold", true, out c, out t, out x);
        Para(c, "Text", "Three keys hide in every level. They are optional, and the rewards never run out.");
        Line(c, "Have", out RectTransform hl, out RectTransform hr);
        T(hl, "Text", "You have", 19, "#2f211b", ThemeRole.TextMain); I(hr, "Icon", "Icons/Icon_Key").LE(32, 32);
        TextMeshProUGUI kt = T(hr, "Count", "0", 19, "#2f211b", ThemeRole.TextMain);
        List<KeyTierRow> rows = new List<KeyTierRow>();
        for (int i = 0; i < 4; i++)
        {
            ThemeItem bg = Line(c, "Tier" + i, out RectTransform l, out RectTransform r);
            I(l, "Icon", "Icons/Icon_Key").LE(32, 32); TextMeshProUGUI k1 = T(l, "Key", "3 keys", 19, "#2f211b", ThemeRole.TextMain);
            I(r, "Icon", "Icons/Icon_Hint").LE(32, 32); TextMeshProUGUI k2 = T(r, "Hint", "+1", 19, "#2f211b", ThemeRole.TextMain);
            KeyTierRow k = bg.transform.parent.gameObject.AddComponent<KeyTierRow>(); Sets(k, new { background = bg, keyText = k1, hintText = k2 }); rows.Add(k);
        }
        Sets(kh, new { keyText = kt, rows, okButton = B(c, "OkButton", "green", "Got it") });
        Out(kh);

        var wh = Popup<CanvasWheel>("Lucky Wheel", "blue", true, out c, out t, out x);
        TextMeshProUGUI info = Para(c, "Text", "Every slice has the same chance. 6 spins left today.");
        RectTransform w = N(c, "Wheel"); w.LE(332);
        RectTransform rim = N(w, "Rim").At(.5f, .5f, 0, -6, 306, 306); Bg(rim, "wheel_rim");
        RectTransform disc = N(rim, "Disc").At(.5f, .5f, 0, 0, 280, 280); Bg(disc, "wheel_disc");
        List<TextMeshProUGUI> vals = new List<TextMeshProUGUI>();
        for (int i = 0; i < 8; i++)
        {
            RectTransform sl = N(disc, "Slice" + i).Fill(); sl.localRotation = Quaternion.Euler(0, 0, -45 * i);
            I(sl, "Icon", "Icons/Icon_Hint").At(.5f, .5f, 0, 113, 34, 34);
            vals.Add(T(sl, "Value", "1", 27, "Ink").At(.5f, .5f, 0, 82, 56, 32));
        }
        RectTransform hub = N(rim, "Hub").At(.5f, .5f, 0, 0, 67, 67); Bg(hub, "wheel_hub"); I(hub, "Icon", "Icons/Icon_Main").At(.5f, .5f, 0, 0, 54, 54);
        RectTransform ptr = N(rim, "Pointer").At(.5f, 1, 0, 12, 36, 40); Bg(ptr, "wheel_ptr");
        Button sp = B(c, "SpinButton", "green", "Free spin", 58, 25, "ic_play");
        Sets(wh, new { disc, valueTexts = vals, infoText = info, spinButton = sp, spinText = sp.Label(), adIcon = sp.transform.Find("Content/Icon").gameObject });
        Out(wh);
        Daily(); Album();
    }

    static void Daily()
    {
        var d = Popup<CanvasDaily>("Daily Challenge", "blue", true, out RectTransform c, out _, out _);
        TextMeshProUGUI month = Para(c, "Month", "December  0 / 31 won");
        RectTransform cal = N(c, "Calendar"); cal.Lay(true, 5, 0, 0, 0, 0);
        RectTransform head = N(cal, "Week"); head.LE(18, 376);
        for (int i = 0; i < 7; i++) T(head, "D" + i, "SMTWTFS".Substring(i, 1), 14, "#a88455", ThemeRole.TextSub).At(0, .5f, i * 54.4f, 0, 49.4f, 18);
        RectTransform grid = N(cal, "Grid"); GridLayoutGroup gl = grid.gameObject.AddComponent<GridLayoutGroup>();
        gl.cellSize = new Vector2(49.4f, 40); gl.spacing = Vector2.one * 5; gl.constraint = GridLayoutGroup.Constraint.FixedColumnCount; gl.constraintCount = 7;
        List<DayCell> cells = new List<DayCell>();
        for (int i = 0; i < 42; i++)
        {
            RectTransform r = N(grid, "Day" + i.ToString("00"));
            CanvasGroup cg = r.gameObject.AddComponent<CanvasGroup>();
            Button b = Click(r, Bg(r, "rect10", ThemeRole.Box, "#fff", true));
            RectTransform sel = N(r, "Selected").Fill(); Bg(sel, "cal_sel");
            RectTransform cup = N(r, "Cup").Fill(); Bg(cup, "rect10", null, "#ffe9a8"); I(cup, "Icon", "Icons/Icon_Cup").Fill(4, 4, 4, 4);
            TextMeshProUGUI tx = T(r, "Text", "1", 17, "#7a5638", ThemeRole.TextSub).Fill();
            DayCell dc = r.gameObject.AddComponent<DayCell>();
            Sets(dc, new { button = b, group = cg, dayText = tx, textTheme = tx.GetComponent<ThemeItem>(), selected = sel.gameObject, cup = cup.gameObject });
            cells.Add(dc);
        }
        RectTransform tabs = Row(c, "Tabs", 44);
        Button m0 = Tab(tabs, "Easy", out GameObject s0), m1 = Tab(tabs, "Normal", out GameObject s1);
        TextMeshProUGUI info = Para(c, "Info", "18 cats, 3 minutes, 3 hearts");
        Sets(d, new { dailyConfigSO = SO<DailyConfigSO>(), monthText = month, cells, modeButtons = new[] { m0, m1 }, modeSelecteds = new[] { s0, s1 }, infoText = info, startButton = B(c, "StartButton", "green", "Start") });
        Out(d);
    }

    static void Album()
    {
        RectTransform ce = N(null, "AlbumCell"); ce.sizeDelta = Vector2.one * 70;
        Image cbg = Bg(ce, "cell", ThemeRole.Cell); Image ci = I(ce, "Image", "Album/Album_1").Fill(6, 6, 6, 6);
        TextMeshProUGUI q = T(ce, "Question", "?", 24, "#9b8258").Fill();
        AlbumCell ac = ce.gameObject.AddComponent<AlbumCell>(); Sets(ac, new { background = cbg.GetComponent<ThemeItem>(), image = ci, question = q.gameObject });
        AlbumCell cellPrefab = Save(ce, "Prefabs/UI/AlbumCell.prefab").GetComponent<AlbumCell>();

        RectTransform se = N(null, "AlbumSection"); se.sizeDelta = new Vector2(376, 200); se.Lay(true, 7, 0, 0, 0, 0, false, true);
        RectTransform h = N(se, "Header"); h.LE(26, 376);
        TextMeshProUGUI n1 = T(h, "Name", "Garage Sale", 20, "#2f211b", ThemeRole.TextMain, AL.Left).Fill(4, 0, 4, 0), n2 = T(h, "Count", "0 / 26", 20, "#2f211b", ThemeRole.TextMain, AL.Right).Fill(4, 0, 4, 0);
        RectTransform g = N(se, "Grid"); GridLayoutGroup gl = g.gameObject.AddComponent<GridLayoutGroup>(); gl.cellSize = Vector2.one * 70; gl.spacing = Vector2.one * 6; gl.constraint = GridLayoutGroup.Constraint.FixedColumnCount; gl.constraintCount = 5;
        AlbumSection sec = se.gameObject.AddComponent<AlbumSection>(); Sets(sec, new { nameText = n1, countText = n2, grid = g, cellPrefab });
        AlbumSection sectionPrefab = Save(se, "Prefabs/UI/AlbumSection.prefab").GetComponent<AlbumSection>();

        var a = Popup<CanvasAlbum>("Album", "purple", true, out RectTransform c, out _, out _);
        RectTransform tabs = Row(c, "Tabs", 44);
        Button t0 = Tab(tabs, "Collection", out GameObject s0), t1 = Tab(tabs, "Cats you found", out GameObject s1);
        RectTransform box = N(c, "Content"); box.LE(312);
        RectTransform p0 = N(box, "Collection").Fill();
        List<AlbumCard> cards = new List<AlbumCard>();
        for (int i = 0; i < 6; i++)
        {
            RectTransform k = N(p0, "Card" + i).At(0, 1, (i % 3) * 128.6f, -(i / 3) * 160, 118.6f, 150, i % 2 == 0 ? 1.5f : -1.5f);
            Image paper = Bg(k, "pola");
            Image back = I(k, "Back", "photo_bg", "#fff", false, false).At(.5f, 1, 0, -7, 106, 106);
            Image im = I(back.transform, "Image", "Album/Album_" + (i + 1)).Fill(3, 3, 3, 3);
            TextMeshProUGUI nm = T(k, "Name", "Howdy Dealer", 15).At(.5f, 0, 0, 9, 112, 20);
            AlbumCard card = k.gameObject.AddComponent<AlbumCard>(); Sets(card, new { image = im, paper, nameText = nm }); cards.Add(card);
        }
        Image view = I(box, "Found", null, "#ffffff00", true).Fill(); view.gameObject.AddComponent<RectMask2D>();
        RectTransform cont = N(view.transform, "List"); cont.anchorMin = new Vector2(0, 1); cont.anchorMax = Vector2.one; cont.pivot = new Vector2(.5f, 1); cont.sizeDelta = Vector2.zero; cont.anchoredPosition = Vector2.zero;
        cont.Lay(true, 14, 0, 0, 2, 4, false, true);
        ScrollRect sr = view.gameObject.AddComponent<ScrollRect>(); sr.content = cont; sr.viewport = view.rectTransform; sr.horizontal = false; sr.scrollSensitivity = 20;
        Sets(a, new { albumDataSO = SO<AlbumDataSO>(), itemThumbSO = SO<ItemThumbSO>(), cards, tabButtons = new[] { t0, t1 }, tabSelecteds = new[] { s0, s1 }, tabContents = new[] { p0.gameObject, view.gameObject }, sectionParent = cont, sectionPrefab });
        Out(a);
    }

    public static void Screens()
    {
        // man chao
        CanvasSplash s = Root<CanvasSplash>(UILayer.Cover, false, out RectTransform root);
        I(root, "Back", null, "#f7d7ad", true).Fill(); CanvasGroup g = root.gameObject.AddComponent<CanvasGroup>();
        RectTransform logo = N(root, "Logo").At(.5f, .5f, 0, 215, 440, 170, 4);
        T(logo, "A", "Cat", 91, "Ink").At(.5f, .5f, -10, 39, 440, 100).color = C("#ffc23d"); T(logo, "B", "Finder", 91, "Ink").At(.5f, .5f, 28, -39, 440, 100);
        T(root, "Text", "A cozy moment with the cats", 22, "#5a3a4c").At(.5f, .5f, 0, 98, 440, 30);
        foreach (var q in new[] { (4, -159, 154), (2, 159, 154), (1, 0, 192) }) { Image im = I(root, "Friend" + q.Item1, "Album/Album_" + q.Item1).At(.5f, .5f, q.Item2, 0, q.Item3, 240); im.rectTransform.pivot = new Vector2(.5f, 0); im.rectTransform.anchoredPosition = new Vector2(q.Item2, -190); }
        RectTransform f = Bar(root, "Bar", 30, null, out RectTransform bar); bar.At(.5f, .5f, 0, -239, 294, 30);
        Sets(s, new { group = g, fill = f }); Out(s);

        // man che
        CanvasTransition tr = Root<CanvasTransition>(UILayer.Cover, false, out root);
        Theme(I(root, "Back", null, "#fdf8ee", true).Fill(), ThemeRole.Cover); g = root.gameObject.AddComponent<CanvasGroup>(); g.alpha = 0;
        f = Bar(root, "Bar", 30, null, out bar); bar.At(.5f, .5f, 0, 0, 294, 30);
        Sets(tr, new { group = g, bar = bar.gameObject, fill = f }); Out(tr);
        Home(); Play();
    }

    static void Home()
    {
        CanvasHome h = Root<CanvasHome>(UILayer.Screen, false, out RectTransform root);
        Image bg = I(root, "Background", null).At(.5f, 0, 0, 0, 100, 100);
        bg.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(G + "Art/HomeBackground.png"); bg.rectTransform.anchorMin = new Vector2(.5f, 0); bg.rectTransform.anchorMax = new Vector2(.5f, 1.19f); bg.rectTransform.sizeDelta = new Vector2(100, 0); bg.rectTransform.anchoredPosition = Vector2.zero;
        AspectRatioFitter ar = bg.gameObject.AddComponent<AspectRatioFitter>(); ar.aspectMode = AspectRatioFitter.AspectMode.HeightControlsWidth; ar.aspectRatio = 1; Theme(bg, ThemeRole.HomeBackground);
        RectTransform sa = Safe(h);
        // hang tren
        Button al = Round(sa, "AlbumButton", "round_teal", "ic_book", 30).At(0, 1, 19, -15, 50, 50); RectTransform ab = Badge(al.transform, "badge_red", "!", 1, 1, 7, 7, 25, 15);
        Button st = Round(sa, "SettingsButton", "round_teal", "ic_gear", 30).At(1, 1, -19, -15, 50, 50);
        RectTransform gf = N(sa, "Gift").At(.5f, 1, 0, -19, 150, 42); gf.Lay(false, 7, 49, 19, 0, 0, true); Bg(gf, "pill_cream", ThemeRole.PillCream);
        Image gi = I(gf, "Icon", "Icons/Icon_Gift").At(0, 0, -7, -1, 54, 54); gi.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
        List<GiftDot> dots = new List<GiftDot>();
        for (int i = 0; i < 5; i++) { RectTransform d = N(gf, "Dot" + i); d.LE(20, 20); Bg(d, "dot_off", ThemeRole.DotOff); RectTransform on = N(d, "On").Fill(); Bg(on, "dot_on"); GiftDot gd = d.gameObject.AddComponent<GiftDot>(); Set(gd, "onObject", on.gameObject); dots.Add(gd); }
        // day treo anh
        Image rope = I(sa, "Rope", "rope", "#fff", false, false); rope.rectTransform.anchorMin = new Vector2(0, 1); rope.rectTransform.anchorMax = Vector2.one; rope.rectTransform.pivot = new Vector2(.5f, 1); rope.rectTransform.sizeDelta = new Vector2(16, 68); rope.rectTransform.anchoredPosition = new Vector2(0, -77);
        List<HomePin> pins = new List<HomePin>();
        float[] rot = { 5, -3, 2, -5, 3 }, dy = { 0, 9, 13, 9, 0 };
        for (int i = 0; i < 5; i++)
        {
            RectTransform p = N(sa, "Pin" + (i + 1)).At(.5f, 1, (i - 2) * 89.3f, -97 - dy[i], 78.7f, 87, rot[i]); p.pivot = new Vector2(.5f, 1); p.anchoredPosition = new Vector2((i - 2) * 89.3f, -97 - dy[i]);
            Image fr = Bg(p, "photo");
            Image paper = I(p, "Paper", "white", "#ecdcbd", false, false).At(.5f, 1, 0, -5, 68.7f, 68.7f); paper.gameObject.AddComponent<Mask>();
            Image pic = I(paper.transform, "Picture", "Thumbs/Map_01").At(.5f, .5f, 0, 0, 158, 158), cd = I(paper.transform, "Card", "Album/Album_1").At(.5f, .5f, 0, 0, 60, 60);
            TextMeshProUGUI nt = T(paper.transform, "Number", "3", 25, "#a98a5d").Fill();
            RectTransform clip = N(p, "Clip").At(.5f, 1, 0, 10, 9, 20); Bg(clip, "clip");
            HomePin hp = p.gameObject.AddComponent<HomePin>(); Sets(hp, new { rect = p, frame = fr, picture = pic, card = cd, paper, numberText = nt, normalFrame = S("photo"), currentFrame = S("photo_cur") }); pins.Add(hp);
        }
        // hinh giua
        Image ci = I(sa, "Card", "Album/Album_1").At(.5f, 0, 0, 0, 355, 376); ci.rectTransform.pivot = new Vector2(.5f, 0); ci.rectTransform.anchoredPosition = new Vector2(0, 248);
        Shadow sh = ci.gameObject.AddComponent<Shadow>(); sh.effectColor = C("#6b351a55"); sh.effectDistance = new Vector2(0, -8);
        RectTransform tag = N(sa, "Tag").At(.5f, 0, 0, 206, 200, 48, 1.5f); tag.Lay(false, 0, 27, 27, 0, 0, true); Bg(tag, "tag", ThemeRole.Tag); TextMeshProUGUI tn = T(tag, "Name", "Howdy Dealer", 27, "#2f211b", ThemeRole.TextMain);
        Button pb = B(sa, "PlayButton", "green", "Level 1", 80, 41).At(.5f, 0, 0, 111, 317, 80);
        TextMeshProUGUI pt = pb.Label(); Object.DestroyImmediate(pb.transform.Find("Content").GetComponent<HorizontalLayoutGroup>()); pt.Fill(16, 0, 16, 0); pt.enableAutoSizing = true; pt.fontSizeMax = 41; pt.fontSizeMin = 26;
        // hang duoi
        RectTransform dock = N(sa, "Dock"); dock.anchorMin = Vector2.zero; dock.anchorMax = new Vector2(1, 0); dock.pivot = new Vector2(.5f, 0); dock.sizeDelta = new Vector2(0, 94);
        I(dock, "Line", null, "#2f211b", true).Fill(0, 0, 0, -200); Theme(I(dock, "Back", null, "#fff3d9").Fill(0, 3, 0, -200), ThemeRole.Dock);
        RectTransform row = N(dock, "Row").Fill(8, 12, 8, 12); row.Lay(false, 0); row.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = true;
        List<DockButton> docks = new List<DockButton>();
        foreach (var q in new[] { (FeatureType.Daily, "Daily", "Daily"), (FeatureType.Wheel, "Wheel", "Wheel"), (FeatureType.Tasks, "Tasks", "Clip"), (FeatureType.KeyHunt, "Keys", "Key") })
        {
            RectTransform r = N(row, q.Item2); r.LE(70, 100); Image hit = r.gameObject.AddComponent<Image>(); hit.color = Color.clear; Button b = Click(r, hit);
            Image ic = I(r, "Icon", "Icons/Icon_" + q.Item3).At(.5f, 1, 0, 0, 58, 46);
            TextMeshProUGUI tx = T(r, "Text", q.Item2, 17, "#6e4526", ThemeRole.TextDock).At(.5f, 0, 0, 0, 110, 21);
            RectTransform bd = Badge(r, "badge_red", "!", 1, 1, -14, 10, 25, 15);
            DockButton db = r.gameObject.AddComponent<DockButton>();
            Sets(db, new { feature = q.Item1, title = q.Item2, button = b, icon = ic, titleText = tx, titleTheme = tx.GetComponent<ThemeItem>(), badge = bd.gameObject, badgeText = bd.GetComponentInChildren<TextMeshProUGUI>() }); docks.Add(db);
        }
        Sets(h, new { albumDataSO = SO<AlbumDataSO>(), pins, cardImage = ci, cardNameText = tn, playButton = pb, playImage = pb.targetGraphic, playText = pt, normalSprite = S("btn_green"), hardSprite = S("btn_purple"), normalMaterial = M("Green"), hardMaterial = M("Purple"), albumButton = al, albumBadge = ab.gameObject, settingsButton = st, giftDots = dots, dockButtons = docks });
        Out(h);
    }

    static CountSlot Slot(Transform p, ItemType type, string icon, bool key)
    {
        RectTransform r = N(p, type.ToString());
        CountSlot c = r.gameObject.AddComponent<CountSlot>();
        if (!key)
        {
            r.LE(36, 92); Bg(r, "slot", ThemeRole.Slot);
            float z = type == ItemType.Main ? 58 : 50;
            Image im = I(r, "Icon", "Icons/" + icon).At(0, .5f, type == ItemType.Main ? -7 : -2, 2, z, z);
            TextMeshProUGUI t = T(r, "Count", "20", 25, "#7a4313", ThemeRole.TextCount).Fill(48, 0, 8, 0);
            Image ok = I(r, "Done", "ic_ok", "#1f9d2b").At(1, .5f, -11, 0, 28, 28);
            Sets(c, new { type, icon = im.rectTransform, countText = t, doneIcon = ok.gameObject, layout = r.GetComponent<LayoutElement>() });
        }
        else
        {
            Bg(r, "pill_cream", ThemeRole.PillCream);
            Image im = I(r, "Icon", "Icons/" + icon).At(0, .5f, 8, 0, 28, 28);
            TextMeshProUGUI t = T(r, "Count", "0/3", 19, "#7a4313", ThemeRole.TextCount).Fill(38, 0, 12, 0);
            Sets(c, new { type, icon = im.rectTransform, countText = t });
        }
        return c;
    }

    static void Play()
    {
        CanvasGamePlay c = Root<CanvasGamePlay>(UILayer.Screen, false, out RectTransform root);
        RectTransform sa = Safe(c);
        RectTransform top = N(sa, "TopBar"); top.anchorMin = new Vector2(0, 1); top.anchorMax = Vector2.one; top.pivot = new Vector2(.5f, 1); top.sizeDelta = new Vector2(0, 52);
        I(top, "Line3", null, "#2f211b").Fill(-60, -200, -60, 0); I(top, "Line2", null, "#f5ddb4").Fill(-60, -200, -60, 3); I(top, "Line1", null, "#2f211b").Fill(-60, -200, -60, 6);
        Image bar = I(top, "Bar", null, "#5a3a4c").Fill(-60, -200, -60, 9); ThemeItem bt = Theme(bar, ThemeRole.HudBar);
        RawImage film = N(top, "Film").gameObject.AddComponent<RawImage>(); film.texture = AssetDatabase.LoadAssetAtPath<Texture2D>(G + "Art/UI/film.png"); film.raycastTarget = false; film.uvRect = new Rect(0, 0, 10, 1);
        film.rectTransform.anchorMin = Vector2.zero; film.rectTransform.anchorMax = new Vector2(1, 0); film.rectTransform.pivot = new Vector2(.5f, 0); film.rectTransform.sizeDelta = new Vector2(0, 8); film.rectTransform.anchoredPosition = new Vector2(0, 14);
        RectTransform panel = N(sa, "Panel"); panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(0, 1); panel.sizeDelta = new Vector2(150, 62); panel.anchoredPosition = new Vector2(14, -9);
        panel.Lay(false, 7, 12, 15, 0, 0, true); Bg(panel, "panel", ThemeRole.Panel);
        CountSlot s0 = Slot(panel, ItemType.Main, "Icon_Main_Hud", false), s1 = Slot(panel, ItemType.SideA, "Icon_SideA_Hud", false), s2 = Slot(panel, ItemType.SideB, "Icon_SideB_Hud", false);
        CountSlot s3 = Slot(sa, ItemType.Key, "Icon_Key", true).At(1, 1, -12, -80, 88, 36);
        Button gear = Round(sa, "SettingsButton", "round_teal", "ic_gear", 30).At(1, 1, -12, -9, 50, 50), fit = Round(sa, "FitButton", "round_teal_sq", "ic_fit", 25).At(1, 1, -71, -13, 42, 42);
        RectTransform dl = N(sa, "DailyInfo").At(0, 1, 12, -7, 160, 50);
        Image hp = I(dl, "Heart", "Fx/Fx_Heart").At(0, .5f, 0, 0, 52, 50); TextMeshProUGUI ht = T(hp.transform, "Text", "3", 24, "Heart").Fill();
        RectTransform ck = N(dl, "Clock").At(0, .5f, 62, 0, 88, 42); Bg(ck, "clock"); TextMeshProUGUI tt = T(ck, "Text", "3:00", 24, "#fff").Fill();
        Button hint = Round(sa, "HintButton", "disc_coral", null, 54).At(0, 0, 16, 22, 80, 80); hint.transform.Find("Icon").GetComponent<Image>().sprite = S("Icons/Icon_Hint");
        RectTransform hb = Badge(hint.transform, "badge_teal", "4", 1, 0, 3, -3, 29, 18);
        Button wand = Round(sa, "WandButton", "disc_purple", null, 54).At(1, 0, -16, 22, 80, 80); wand.transform.Find("Icon").GetComponent<Image>().sprite = S("Icons/Icon_Wand");
        foreach (Button b in new[] { hint, wand }) b.transform.Find("Icon").GetComponent<Image>().preserveAspect = true;
        RectTransform wb = N(wand.transform, "Badge").At(1, 0, 3, -3, 33, 29); Bg(wb, "badge_green"); I(wb, "Icon", "ic_play").At(.5f, .5f, 0, 0, 18, 18);
        RectTransform co = N(sa, "Coach"); co.anchorMin = co.anchorMax = new Vector2(.5f, .79f); co.pivot = new Vector2(.5f, 1); co.Lay(false, 0, 26, 26, 17, 19, true, true); Bg(co, "coach"); TextMeshProUGUI ct = T(co, "Text", "Did you spot the cat?\nTap on it!", 25, "Coach");
        Sets(c, new
        {
            slots = new[] { s0, s1, s2, s3 }, panel, barTheme = bt, barImage = bar, film, comboColors = new[] { C("#23894a"), C("#3b62cf"), C("#9b46c8"), C("#f5ad28") },
            dailyGroup = dl.gameObject, heartText = ht, timeText = tt, fitButton = fit, fitIcon = fit.transform.Find("Icon").GetComponent<Image>(), fitSprite = S("ic_fit"), fullSprite = S("ic_full"),
            settingsButton = gear, hintButton = hint, hintText = hb.GetComponentInChildren<TextMeshProUGUI>(), wandButton = wand, coach = co, coachText = ct
        });
        Out(c);
    }
}
