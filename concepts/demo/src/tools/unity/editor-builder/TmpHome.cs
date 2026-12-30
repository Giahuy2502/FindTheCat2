using System;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

// Gan nen ngay / dem, thu bay, quang sang va bong bong thoai vao CanvasHome. Chay 1 lan
public static class TmpHome
{
    const string G = "Assets/_Game/";
    static GameObject root;
    static Sprite S(string p) { Sprite x = AssetDatabase.LoadAssetAtPath<Sprite>(G + "Art/" + p); if (x == null) throw new Exception("thieu " + p); return x; }
    static void Set(Component c, string f, UnityEngine.Object v) { SerializedObject q = new SerializedObject(c); SerializedProperty p = q.FindProperty(f); if (p == null) throw new Exception(c + "." + f); p.objectReferenceValue = v; q.ApplyModifiedPropertiesWithoutUndo(); }
    static void Full(RectTransform r) { r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero; }
    static RectTransform New(string n, Transform p) { GameObject g = new GameObject(n, typeof(RectTransform)); g.layer = root.layer; g.transform.SetParent(p, false); return (RectTransform)g.transform; }

    public static string Run()
    {
        HomeSceneSO so = AssetDatabase.LoadAssetAtPath<HomeSceneSO>(G + "ScriptableObject/HomeSceneSO.asset");
        if (so == null) { so = ScriptableObject.CreateInstance<HomeSceneSO>(); AssetDatabase.CreateAsset(so, G + "ScriptableObject/HomeSceneSO.asset"); }
        SerializedObject o = new SerializedObject(so); SerializedProperty pl = o.FindProperty("places"); pl.arraySize = 4;
        string[] nm = { "Backyard", "Flower Market", "Seaside Fair", "Balloon Festival" }; int[] air = { 0, 1, 2, 0 }, am = { 3, 6, 3, 3 };
        for (int i = 0; i < 4; i++)
        {
            SerializedProperty e = pl.GetArrayElementAtIndex(i); e.FindPropertyRelative("name").stringValue = nm[i];
            e.FindPropertyRelative("day").objectReferenceValue = S("Home/Home_0" + (i + 1) + "_Day.jpg"); e.FindPropertyRelative("night").objectReferenceValue = S("Home/Home_0" + (i + 1) + "_Night.jpg");
            e.FindPropertyRelative("air").enumValueIndex = air[i]; e.FindPropertyRelative("airAmount").intValue = am[i];
        }
        SerializedProperty ar = o.FindProperty("airs"); ar.arraySize = 4;
        string[][] sp = { new[] { "Fx/Fx_Butterfly.png", "Fx/Fx_Butterfly_270.png", "Fx/Fx_Butterfly_60.png" }, new[] { "Home/Air_Leaf.png" }, new[] { "Fx/Fx_Balloon.png", "Fx/Fx_Balloon_150.png", "Fx/Fx_Balloon_300.png" }, new[] { "Home/Air_Glow.png" } };
        float[] sz = { 75.6f, 36f, 97.2f, 64f }, sec = { 10f, 12f, 16f, 8f };
        for (int i = 0; i < 4; i++)
        {
            SerializedProperty e = ar.GetArrayElementAtIndex(i); e.FindPropertyRelative("type").enumValueIndex = i; e.FindPropertyRelative("size").floatValue = sz[i]; e.FindPropertyRelative("second").floatValue = sec[i];
            SerializedProperty a = e.FindPropertyRelative("sprites"); a.arraySize = sp[i].Length; for (int k = 0; k < sp[i].Length; k++) a.GetArrayElementAtIndex(k).objectReferenceValue = S(sp[i][k]);
        }
        o.ApplyModifiedPropertiesWithoutUndo();

        string[][] tk = { new[] { "Howdy, partner!", "That lamp? Fifty bucks." }, new[] { "Do not ask.", "I meant to do this." }, new[] { "Seen my other half?", "I was warm once." }, new[] { "One more song!", "This is my only chord." }, new[] { "I saw that.", "Go on. I am watching." }, new[] { "Too fluffy to move.", "No touching the hair." } };
        SerializedObject al = new SerializedObject(AssetDatabase.LoadAssetAtPath<AlbumDataSO>(G + "ScriptableObject/AlbumDataSO.asset")); SerializedProperty cs = al.FindProperty("cards");
        for (int i = 0; i < cs.arraySize; i++)
        {
            SerializedProperty e = cs.GetArrayElementAtIndex(i); e.FindPropertyRelative("halo").objectReferenceValue = S("Album/Halo_" + (i + 1) + ".png");
            SerializedProperty t = e.FindPropertyRelative("talks"); t.arraySize = 2; for (int k = 0; k < 2; k++) t.GetArrayElementAtIndex(k).stringValue = tk[i][k];
        }
        al.ApplyModifiedPropertiesWithoutUndo();

        string path = G + "Resources/UI/CanvasHome.prefab"; root = PrefabUtility.LoadPrefabContents(path);
        if (root.transform.Find("Air") != null) { PrefabUtility.UnloadPrefabContents(root); return "da gan roi"; }
        RectTransform bg = (RectTransform)root.transform.Find("Background"); UnityEngine.Object.DestroyImmediate(bg.GetComponent<ThemeItem>());
        Image bi = bg.GetComponent<Image>(); bi.color = Color.white; bi.sprite = S("Home/Home_01_Day.jpg"); bg.pivot = new Vector2(.5f, .3f);
        AspectRatioFitter fit = bg.GetComponent<AspectRatioFitter>(); fit.aspectRatio = 941f / 1672f; fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent; Full(bg);
        RectTransform area = New("Air", root.transform); Full(area); area.SetSiblingIndex(1);
        HomeAir[] list = new HomeAir[9];
        for (int i = 0; i < 9; i++)
        {
            RectTransform r = New("Air" + i, area); r.anchorMin = r.anchorMax = new Vector2(0, 1); r.sizeDelta = new Vector2(60, 60);
            Image im = r.gameObject.AddComponent<Image>(); im.raycastTarget = false; im.sprite = S("Fx/Fx_Butterfly.png"); list[i] = r.gameObject.AddComponent<HomeAir>(); Set(list[i], "rect", r); Set(list[i], "image", im);
        }
        HomeScenery sc = root.AddComponent<HomeScenery>(); Set(sc, "homeSceneSO", so); Set(sc, "background", bi); Set(sc, "airArea", area);
        SerializedObject ss = new SerializedObject(sc); SerializedProperty sa = ss.FindProperty("airs"); sa.arraySize = 9; for (int i = 0; i < 9; i++) sa.GetArrayElementAtIndex(i).objectReferenceValue = list[i]; ss.ApplyModifiedPropertiesWithoutUndo();

        Transform safe = root.transform.Find("SafeArea"); RectTransform card = (RectTransform)safe.Find("Card"); int idx = card.GetSiblingIndex();
        RectTransform cr = New("CardRoot", safe); cr.SetSiblingIndex(idx); cr.anchorMin = cr.anchorMax = cr.pivot = new Vector2(.5f, 0); cr.anchoredPosition = card.anchoredPosition; cr.sizeDelta = new Vector2(713, 729);
        RectTransform hr = New("Halo", cr); hr.anchorMin = hr.anchorMax = hr.pivot = new Vector2(.5f, 0); Image hi = hr.gameObject.AddComponent<Image>(); hi.raycastTarget = false; hi.sprite = S("Album/Halo_1.png");
        card.SetParent(cr, false); card.pivot = new Vector2(.5f, 0); Full(card); Shadow sh = card.GetComponent<Shadow>(); if (sh != null) UnityEngine.Object.DestroyImmediate(sh);
        Image ci = card.GetComponent<Image>(); ci.raycastTarget = true; Button bt = card.gameObject.AddComponent<Button>(); bt.targetGraphic = ci; bt.transition = Selectable.Transition.None;

        Transform tag = safe.Find("Tag"); RectTransform bub = (RectTransform)UnityEngine.Object.Instantiate(tag.gameObject, safe).transform; bub.name = "Bubble"; bub.SetSiblingIndex(tag.GetSiblingIndex() + 1);
        foreach (ThemeItem ti in bub.GetComponentsInChildren<ThemeItem>(true)) UnityEngine.Object.DestroyImmediate(ti);
        bub.anchorMin = bub.anchorMax = bub.pivot = new Vector2(.5f, 0); bub.localRotation = Quaternion.identity; bub.anchoredPosition = new Vector2(0, 1320);
        Image bb = bub.Find("Bg").GetComponent<Image>(); bb.sprite = S("UI/bubble.png"); bb.color = Color.white; bb.type = Image.Type.Sliced; bb.raycastTarget = false; Full(bb.rectTransform);
        TextMeshProUGUI tt = bub.Find("Name").GetComponent<TextMeshProUGUI>(); tt.name = "Talk"; tt.color = new Color32(47, 33, 27, 255); tt.fontSize = 54; tt.text = "Howdy, partner!"; tt.raycastTarget = false;
        RectTransform tl = New("Tail", bub); tl.gameObject.AddComponent<LayoutElement>().ignoreLayout = true; tl.anchorMin = tl.anchorMax = new Vector2(.5f, 0); tl.pivot = new Vector2(.5f, 1); tl.sizeDelta = new Vector2(49.5f, 36); tl.anchoredPosition = new Vector2(0, 7); Image tm = tl.gameObject.AddComponent<Image>(); tm.sprite = S("UI/bubble_tail.png"); tm.raycastTarget = false;
        TalkBubble tb = bub.gameObject.AddComponent<TalkBubble>(); Set(tb, "rect", bub); Set(tb, "talkText", tt); bub.gameObject.SetActive(false);
        CanvasHome ch = root.GetComponent<CanvasHome>(); Set(ch, "scenery", sc); Set(ch, "cardRect", cr); Set(ch, "haloImage", hi); Set(ch, "cardButton", bt); Set(ch, "talkBubble", tb);
        string info = bub.GetComponent<HorizontalLayoutGroup>().padding + " border " + bb.sprite.border + " size " + bub.sizeDelta;
        PrefabUtility.SaveAsPrefabAsset(root, path); PrefabUtility.UnloadPrefabContents(root); AssetDatabase.SaveAssets(); return info;
    }
}
