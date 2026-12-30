using System.Collections.Generic;
using System.Linq;
using MyNamespace;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using static K;

public static class TmpScene
{
    static void ItemP(string n, PoolType t, float baseH)
    {
        GameObject g = new GameObject("Item_" + n); Item it = g.AddComponent<Item>();
        GameObject v = new GameObject("Visual"); v.transform.SetParent(g.transform, false); SpriteRenderer r = v.AddComponent<SpriteRenderer>();
        r.sprite = S("Items/" + n); r.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(LevelImporter.NORMAL_MATERIAL);
        Sets(it, new { poolType = t, spriteRenderer = r, popSprite = S("Items/" + n + "_Pop"), touchOffset = new Vector2(0, .03f), touchRadius = .28f, baseHeight = baseH });
        Save(it, "Prefabs/Item/Item_" + n + ".prefab");
    }
    static void FxP<T>(string n, PoolType t, string spr) where T : UIUnit
    {
        RectTransform r = N(null, n).At(.5f, .5f, 0, 0, 40, 40); T u = r.gameObject.AddComponent<T>();
        Image i = I(r, "Image", spr).Fill(); Sets(u, new { poolType = t, image = i });
        Save(u, "Prefabs/Effect/" + n + ".prefab");
    }
    public static void Prefabs()
    {
        ItemP("SideA", PoolType.SideA, .14f); ItemP("SideB", PoolType.SideB, .13f); ItemP("Key", PoolType.Key, .085f);
        FxP<FoundFly>("FoundFly", PoolType.FoundFly, "Album/Album_1"); FxP<Sparkle>("Sparkle", PoolType.Sparkle, "Fx/Fx_Star"); FxP<Confetti>("Confetti", PoolType.Confetti, "Fx/Fx_Star"); FxP<Flash>("Flash", PoolType.Flash, "flash");
        RectTransform f = N(null, "FloatText").At(.5f, .5f, 0, 0, 300, 100); CanvasGroup g = f.gameObject.AddComponent<CanvasGroup>(); f.Lay(true, 0);
        Image ic = I(f, "Icon", "Fx/Fx_Star").LE(64, 64); TextMeshProUGUI t = T(f, "Text", "Gotcha!", 36, "Say0");
        FloatText ft = f.gameObject.AddComponent<FloatText>(); Sets(ft, new { poolType = PoolType.FloatText, group = g, icon = ic, text = t }); Save(ft, "Prefabs/Effect/FloatText.prefab");

        GameObject h = new GameObject("HintRing"); HintRing hr = h.AddComponent<HintRing>();
        Transform ring = new GameObject("Ring").transform; ring.SetParent(h.transform, false);
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(LevelImporter.NORMAL_MATERIAL);
        SpriteRenderer rs = new GameObject("Image").AddComponent<SpriteRenderer>(); rs.transform.SetParent(ring, false); rs.sprite = S("ring"); rs.sharedMaterial = mat; rs.sortingOrder = 201; rs.transform.localScale = Vector3.one * (300f / (160 * 3));
        SpriteMask m = new GameObject("Hole").AddComponent<SpriteMask>(); m.transform.SetParent(ring, false); m.sprite = S("circle"); m.transform.localScale = Vector3.one * (300f / (64 * 3));
        SpriteRenderer sh = new GameObject("Shade").AddComponent<SpriteRenderer>(); sh.transform.SetParent(h.transform, false); sh.sprite = S("white"); sh.sharedMaterial = mat; sh.color = C("#1c1320a8"); sh.sortingOrder = 200; sh.maskInteraction = SpriteMaskInteraction.VisibleOutsideMask; sh.transform.localScale = Vector3.one * 2000;
        Sets(hr, new { poolType = PoolType.HintRing, ring, shade = sh.gameObject }); Save(hr, "Prefabs/Effect/HintRing.prefab");
    }
    static T Mg<T>(Transform p) where T : Component { GameObject g = new GameObject(typeof(T).Name); g.transform.SetParent(p); return g.AddComponent<T>(); }
    static RectTransform Cv(Transform p, string n, int order, bool ray)
    {
        GameObject g = new GameObject(n, typeof(Canvas), typeof(CanvasScaler)); g.layer = 5; g.transform.SetParent(p, false);
        Canvas c = g.GetComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = order; c.additionalShaderChannels = AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.Normal | AdditionalCanvasShaderChannels.Tangent;
        CanvasScaler s = g.GetComponent<CanvasScaler>(); s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = new Vector2(480, 854); s.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        if (ray) g.AddComponent<GraphicRaycaster>();
        return (RectTransform)g.transform;
    }
    public static void Game()
    {
        Mk(G + "Scenes");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        Transform rig = new GameObject("CameraRig").transform;
        Camera cam = new GameObject("Main Camera").AddComponent<Camera>(); cam.transform.SetParent(rig); cam.transform.localPosition = new Vector3(0, 0, -10); cam.gameObject.tag = "MainCamera"; cam.gameObject.AddComponent<AudioListener>();
        cam.orthographic = true; cam.orthographicSize = 6.27f; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = C("#1e1713"); cam.nearClipPlane = .1f; cam.farClipPlane = 50; cam.allowHDR = false; cam.allowMSAA = false;
        CameraController cc = rig.gameObject.AddComponent<CameraController>(); Set(cc, "cam", cam);

        Transform ui = new GameObject("UI").transform;
        RectTransform c0 = Cv(ui, "CanvasScreen", 0, true), c1 = Cv(ui, "CanvasEffect", 10, false), c2 = Cv(ui, "CanvasPopup", 20, true), c3 = Cv(ui, "CanvasEffectTop", 25, false), c4 = Cv(ui, "CanvasCover", 30, true);
        GameObject es = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule)); es.transform.SetParent(ui); es.GetComponent<EventSystem>().sendNavigationEvents = false;

        Transform mg = new GameObject("Managers").transform;
        Material nm = AssetDatabase.LoadAssetAtPath<Material>(G + "Materials/SpriteNormal.mat"), gm = AssetDatabase.LoadAssetAtPath<Material>(G + "Materials/SpriteGray.mat");
        Mg<GameManager>(mg);
        Sets(Mg<LevelManager>(mg), new { cameraController = cc, dailyConfigSO = SO<DailyConfigSO>(), normalMaterial = nm, grayMaterial = gm });
        Set(Mg<DataManager>(mg), "mapDataSO", SO<MapDataSO>());
        Set(Mg<UIManager>(mg), "layerParents", new Transform[] { c0, c2, c4 });
        Sets(Mg<UIController>(mg), new { cameraController = cc, mainCanvas = c0.GetComponent<Canvas>() });
        Set(Mg<InputManager>(mg), "cameraController", cc);
        Sets(Mg<HelpManager>(mg), new { helpConfigSO = SO<HelpConfigSO>(), cameraController = cc });
        Set(Mg<TutorialManager>(mg), "cameraController", cc);
        Sets(Mg<RewardManager>(mg), new { rewardConfigSO = SO<RewardConfigSO>(), dailyConfigSO = SO<DailyConfigSO>() });
        Set(Mg<AdsManager>(mg), "adsConfigSO", SO<AdsConfigSO>());
        Set(Mg<ThemeManager>(mg), "themeSO", SO<ThemeSO>());
        SoundManager sm = Mg<SoundManager>(mg);
        AudioSource Au(bool loop) { AudioSource a = sm.gameObject.AddComponent<AudioSource>(); a.playOnAwake = false; a.loop = loop; return a; }
        Sets(sm, new { soundDataSO = SO<SoundDataSO>(), musicSource = Au(true), fxSources = Enumerable.Range(0, 8).Select(_ => Au(false)).ToArray() });
        string[][] sets = { new[] { "Star" }, new[] { "Heart" }, new[] { "Balloon", "Balloon_150", "Balloon_300" }, new[] { "Butterfly", "Butterfly_60", "Butterfly_270" }, new[] { "Bubble", "Bubble_70", "Bubble_160" }, new[] { "Fish" }, new[] { "Star", "Star_150", "Star_280" } };
        string[,] pr = { { "Gotcha!", "Fx/Fx_Thumb" }, { "Boop!", "Fx/Fx_Star" }, { "Purrfect!", "Fx/Fx_Heart" }, { "Busted!", "Icons/Icon_Hint" }, { "Sharp eyes!", "Fx/Fx_Crown" }, { "Meowsome!", "Fx/Fx_Face" } };
        Sets(Mg<EffectManager>(mg), new
        {
            cameraController = cc, canvasRect = c1, sparkleSets = sets.Select(a => new { sprites = a.Select(n => S("Fx/Fx_" + n)).ToArray() }).ToArray(),
            praises = Enumerable.Range(0, 6).Select(i => new { text = pr[i, 0], icon = S(pr[i, 1]), material = M("Say" + i) }).ToArray(),
            comboMaterials = Enumerable.Range(1, 4).Select(i => M("Combo" + i)).ToArray(), missMaterial = M("Miss"), countMaterial = M("Count")
        });
        PoolControl pc = Mg<PoolControl>(mg);
        Transform world = new GameObject("Pool").transform;
        object Pa(string p, Transform par, int n) => new { prefab = AssetDatabase.LoadAssetAtPath<GameObject>(G + "Prefabs/" + p + ".prefab").GetComponent<GameUnit>(), parent = par, amount = n };
        Set(pc, "poolAmounts", new[] { Pa("Item/Item_SideA", world, 10), Pa("Item/Item_SideB", world, 8), Pa("Item/Item_Key", world, 3), Pa("Effect/HintRing", world, 1), Pa("Effect/Flash", c1, 2), Pa("Effect/Sparkle", c1, 60), Pa("Effect/FoundFly", c1, 3), Pa("Effect/FloatText", c1, 3), Pa("Effect/Confetti", c3, 60) });
        EditorSceneManager.SaveScene(scene, G + "Scenes/Game.unity");
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(G + "Scenes/Game.unity", true) };
    }
}
