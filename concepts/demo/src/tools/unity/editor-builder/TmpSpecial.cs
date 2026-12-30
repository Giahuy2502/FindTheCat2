using System; using System.IO; using System.Linq; using TMPro; using UnityEditor; using UnityEditor.SceneManagement; using UnityEngine; using UnityEngine.UI;
public static class TmpSpecial
{
    [Serializable] class F { public I[] items; } [Serializable] class I { public int mapId; public string name, topText, bottomText; public int[] hideIds; }
    const string G = "Assets/_Game/";
    static T A<T>(string p) where T : UnityEngine.Object { T a = AssetDatabase.LoadAssetAtPath<T>(G + p); if (a == null) Debug.LogError("thieu " + p); return a; }
    static void Set(UnityEngine.Object o, params object[] kv) { var so = new SerializedObject(o); for (int i = 0; i < kv.Length; i += 2) { var p = so.FindProperty((string)kv[i]); if (p == null) { Debug.LogError("thieu field " + kv[i]); continue; } object v = kv[i + 1]; if (v is UnityEngine.Object[] arr) { p.arraySize = arr.Length; for (int k = 0; k < arr.Length; k++) p.GetArrayElementAtIndex(k).objectReferenceValue = arr[k]; } else if (v is float f) p.floatValue = f; else p.objectReferenceValue = (UnityEngine.Object)v; } so.ApplyModifiedPropertiesWithoutUndo(); }
    static RectTransform N(Transform parent, string name) { var g = new GameObject(name, typeof(RectTransform)); g.layer = 5; var r = (RectTransform)g.transform; r.SetParent(parent, false); return r; }
    static void Fill(RectTransform r) { r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero; }
    static TextMeshProUGUI Text(Transform p, string n, string mat, float size, Color c, TMP_Text like) { var t = N(p, n).gameObject.AddComponent<TextMeshProUGUI>(); t.font = like.font; t.fontSharedMaterial = mat == null ? like.font.material : A<Material>("Fonts/Materials/" + mat + ".mat"); t.fontSize = size; t.color = c; t.alignment = TextAlignmentOptions.Center; t.textWrappingMode = TextWrappingModes.NoWrap; t.raycastTarget = false; return t; }
    public static string Data()
    {
        var f = JsonUtility.FromJson<F>(File.ReadAllText("Temp/special.json"));
        string p = G + "ScriptableObject/SpecialDataSO.asset"; var d = AssetDatabase.LoadAssetAtPath<SpecialDataSO>(p); if (d == null) { d = ScriptableObject.CreateInstance<SpecialDataSO>(); AssetDatabase.CreateAsset(d, p); }
        var so = new SerializedObject(d); var a = so.FindProperty("specials"); a.arraySize = f.items.Length;
        for (int i = 0; i < f.items.Length; i++) { var e = a.GetArrayElementAtIndex(i); var x = f.items[i]; e.FindPropertyRelative("mapId").intValue = x.mapId; e.FindPropertyRelative("name").stringValue = x.name; e.FindPropertyRelative("topText").stringValue = x.topText; e.FindPropertyRelative("bottomText").stringValue = x.bottomText; e.FindPropertyRelative("thumb").objectReferenceValue = A<Sprite>("Art/SpecialThumbs/Special_" + x.mapId.ToString("00") + ".png"); }
        so.ApplyModifiedPropertiesWithoutUndo();
        var ms = new SerializedObject(A<MapDataSO>("ScriptableObject/MapDataSO.asset")); var L = ms.FindProperty("levels");
        for (int i = 0; i < L.arraySize; i++) { var e = L.GetArrayElementAtIndex(i); var x = f.items.First(q => q.mapId == e.FindPropertyRelative("mapId").intValue); e.FindPropertyRelative("isSpecial").boolValue = true; var h = e.FindPropertyRelative("hideIds"); h.arraySize = x.hideIds.Length; for (int k = 0; k < x.hideIds.Length; k++) h.GetArrayElementAtIndex(k).intValue = x.hideIds[k]; }
        ms.ApplyModifiedPropertiesWithoutUndo(); AssetDatabase.SaveAssets(); LevelImporter.AddMissingSpecials(); return "ok";
    }
    public static string UI()
    {
        var special = A<SpecialDataSO>("ScriptableObject/SpecialDataSO.asset"); string r = "";
        // man thang
        string p = G + "Resources/UI/CanvasVictory.prefab"; var g = PrefabUtility.LoadPrefabContents(p); var photo = g.transform.Find("Photo"); var shot = photo.Find("Shot");
        var like = photo.Find("Name").GetComponent<TMP_Text>(); UnityEngine.Object.DestroyImmediate(shot.Find("Crowd").gameObject); var bg = shot.Find("Background").GetComponent<Image>(); bg.color = Color.white; bg.rectTransform.sizeDelta = new Vector2(886.5f, 886.5f);
        var st = N(photo, "Sticker"); st.anchorMin = st.anchorMax = Vector2.zero; st.pivot = new Vector2(.5f, .5f); st.sizeDelta = new Vector2(300, 330); st.anchoredPosition = new Vector2(135, 165); st.localRotation = Quaternion.Euler(0, 0, 7); var si = st.gameObject.AddComponent<Image>(); si.preserveAspect = true; si.raycastTarget = false;
        Set(g.GetComponent<CanvasVictory>(), "sticker", si); PrefabUtility.SaveAsPrefabAsset(g, p); PrefabUtility.UnloadPrefabContents(g);
        // Home: anh treo tron canh
        p = G + "Resources/UI/CanvasHome.prefab"; g = PrefabUtility.LoadPrefabContents(p); foreach (var h in g.GetComponentsInChildren<HomePin>(true)) ((RectTransform)h.transform.Find("Paper/Picture")).sizeDelta = new Vector2(154.6f, 154.6f); PrefabUtility.SaveAsPrefabAsset(g, p); PrefabUtility.UnloadPrefabContents(g);
        // album: 3 tab
        p = G + "Resources/UI/CanvasAlbum.prefab"; g = PrefabUtility.LoadPrefabContents(p); var card = g.transform.Find("Card"); var tabs = card.Find("Tabs"); var t0 = tabs.Find("Collection"); var t2 = tabs.Find("Cats you found"); var t1 = UnityEngine.Object.Instantiate(t0.gameObject, tabs).transform; t1.SetSiblingIndex(1);
        void Name(Transform t, string n) { t.name = n; foreach (var x in t.GetComponentsInChildren<TMP_Text>(true)) x.text = n; } Name(t0, "Stars"); Name(t1, "Memes"); Name(t2, "All cats");
        var content = card.Find("Content"); var stars = content.Find("Collection"); var found = content.Find("Found"); var memes = UnityEngine.Object.Instantiate(found.gameObject, content).transform; memes.name = "Memes"; memes.SetSiblingIndex(1); var list = memes.Find("List");
        foreach (Transform c in list.Cast<Transform>().ToArray()) UnityEngine.Object.DestroyImmediate(c.gameObject); UnityEngine.Object.DestroyImmediate(list.GetComponent<VerticalLayoutGroup>()); var grid = list.gameObject.AddComponent<GridLayoutGroup>(); grid.cellSize = new Vector2(266.85f, 360); grid.spacing = new Vector2(20, 22); grid.padding = new RectOffset(3, 0, 10, 18); grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount; grid.constraintCount = 3;
        // o meme lam tu the cua tab Stars
        var c0 = UnityEngine.Object.Instantiate(stars.Find("Card0").gameObject); c0.name = "SpecialCard"; var ac = c0.GetComponent<AlbumCard>(); var aso = new SerializedObject(ac); var img = aso.FindProperty("image").objectReferenceValue; var pap = aso.FindProperty("paper").objectReferenceValue; UnityEngine.Object.DestroyImmediate(ac); ((RectTransform)c0.transform).sizeDelta = new Vector2(266.85f, 360); c0.transform.localRotation = Quaternion.identity;
        var nt = c0.transform.Find("Name").GetComponent<TextMeshProUGUI>(); nt.rectTransform.anchoredPosition = new Vector2(0, 74); nt.fontSize = 32; var lt = Text(c0.transform, "Line", null, 25, new Color(.545f, .42f, .3f), nt); lt.rectTransform.anchorMin = lt.rectTransform.anchorMax = new Vector2(.5f, 0); lt.rectTransform.anchoredPosition = new Vector2(0, 38); lt.rectTransform.sizeDelta = new Vector2(250, 34); lt.enableAutoSizing = true; lt.fontSizeMin = 16; lt.fontSizeMax = 25;
        ((Image)img).preserveAspect = true; Set(c0.AddComponent<SpecialCard>(), "image", img, "paper", pap, "nameText", nt, "lineText", lt); var cp = PrefabUtility.SaveAsPrefabAsset(c0, G + "Prefabs/UI/SpecialCard.prefab"); UnityEngine.Object.DestroyImmediate(c0);
        Set(g.GetComponent<CanvasAlbum>(), "specialDataSO", special, "specialParent", list, "specialPrefab", cp.GetComponent<SpecialCard>(), "tabButtons", new UnityEngine.Object[] { t0.GetComponent<Button>(), t1.GetComponent<Button>(), t2.GetComponent<Button>() }, "tabSelecteds", new UnityEngine.Object[] { t0.Find("Selected").gameObject, t1.Find("Selected").gameObject, t2.Find("Selected").gameObject }, "tabContents", new UnityEngine.Object[] { stars.gameObject, memes.gameObject, found.gameObject });
        PrefabUtility.SaveAsPrefabAsset(g, p); PrefabUtility.UnloadPrefabContents(g);
        // man meme
        var root = N(null, "CanvasSpecial"); Fill(root); var cv = root.gameObject.AddComponent<CanvasSpecial>(); var dim = N(root, "Dim"); Fill(dim); var di = dim.gameObject.AddComponent<Image>(); di.color = new Color(.078f, .047f, .118f, .8f); var dg = dim.gameObject.AddComponent<CanvasGroup>(); var btn = dim.gameObject.AddComponent<Button>(); btn.transition = Selectable.Transition.None; btn.targetGraphic = di;
        var gl = N(dim, "Glow"); gl.anchorMin = gl.anchorMax = new Vector2(.5f, .5f); gl.anchoredPosition = new Vector2(0, 60); gl.sizeDelta = new Vector2(1900, 1900); var gi = gl.gameObject.AddComponent<Image>(); gi.sprite = A<Sprite>("Art/UI/glow.png"); gi.raycastTarget = false;
        var pic = N(root, "Picture"); pic.anchorMin = pic.anchorMax = new Vector2(.5f, .5f); pic.anchoredPosition = new Vector2(0, 60); pic.sizeDelta = new Vector2(700, 700); var pi = pic.gameObject.AddComponent<Image>(); pi.raycastTarget = false;
        TextMeshProUGUI Big(string n) { var t = Text(root, n, "Lilita_Ink", 140, Color.white, like); t.fontStyle = FontStyles.UpperCase; t.rectTransform.sizeDelta = new Vector2(1000, 170); t.enableAutoSizing = true; t.fontSizeMin = 80; t.fontSizeMax = 140; return t; } var tt = Big("Top"); var bt = Big("Bottom"); var no = Text(root, "Note", null, 43, new Color(1f, .914f, .71f), like); no.text = "Meme cat found!"; no.rectTransform.sizeDelta = new Vector2(900, 60);
        var so = new SerializedObject(cv); so.FindProperty("isPopup").boolValue = true; so.FindProperty("layer").enumValueIndex = 1; so.ApplyModifiedPropertiesWithoutUndo();
        Set(cv, "specialDataSO", special, "dim", dg, "rect", root, "picture", pi, "topText", tt, "bottomText", bt, "noteText", no, "skipButton", btn); PrefabUtility.SaveAsPrefabAsset(root.gameObject, G + "Resources/UI/CanvasSpecial.prefab"); UnityEngine.Object.DestroyImmediate(root.gameObject);
        // scene Game
        var sc = EditorSceneManager.OpenScene(G + "Scenes/Game.unity"); Set(UnityEngine.Object.FindAnyObjectByType<RewardManager>(), "albumDataSO", A<AlbumDataSO>("ScriptableObject/AlbumDataSO.asset")); EditorSceneManager.MarkSceneDirty(sc); EditorSceneManager.SaveScene(sc); AssetDatabase.SaveAssets(); return "ok " + r;
    }
}
