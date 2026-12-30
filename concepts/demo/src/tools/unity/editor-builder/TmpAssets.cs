using System;
using System.IO;
using System.Linq;
using MyNamespace;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using static K;

public static class TmpAssets
{
    public static void Settings()
    {
        PlayerSettings.colorSpace = ColorSpace.Gamma;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        PlayerSettings.allowedAutorotateToLandscapeLeft = PlayerSettings.allowedAutorotateToLandscapeRight = PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        EditorSettings.spritePackerMode = SpritePackerMode.SpriteAtlasV2;
    }
    public static void Fonts()
    {
        Mk(G + "Fonts/Materials");
        string path = G + "Fonts/Lilita SDF.asset";
        AssetDatabase.DeleteAsset(path);
        Font font = AssetDatabase.LoadAssetAtPath<Font>(G + "Fonts/LilitaOne-Regular.ttf");
        TMP_FontAsset fa = TMP_FontAsset.CreateFontAsset(font, 90, 16, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, true);
        string chars = new string(Enumerable.Range(32, 95).Select(i => (char)i).ToArray()) + "\u00a0\u00b7\u2019\u2026";
        fa.TryAddCharacters(chars, out string miss);
        if (!string.IsNullOrEmpty(miss)) Debug.LogWarning("font thieu: " + miss);
        fa.name = "Lilita SDF";
        AssetDatabase.CreateAsset(fa, path);
        fa.atlasTextures[0].name = "Lilita Atlas"; AssetDatabase.AddObjectToAsset(fa.atlasTextures[0], fa);
        fa.material.name = "Lilita Material"; AssetDatabase.AddObjectToAsset(fa.material, fa);
        fa.atlasPopulationMode = AtlasPopulationMode.Static;
        EditorUtility.SetDirty(fa); AssetDatabase.SaveAssets();
        void Mat(string n, string c, float d = .4f)
        {
            string p = G + "Fonts/Materials/Lilita_" + n + ".mat";
            Material m = AssetDatabase.LoadAssetAtPath<Material>(p);
            if (m == null) { m = new Material(fa.material); AssetDatabase.CreateAsset(m, p); }
            m.shader = Shader.Find("TextMeshPro/Mobile/Distance Field - 2 Pass"); m.CopyPropertiesFromMaterial(fa.material);
            m.SetColor("_OutlineColor", C(c)); m.SetFloat("_FaceDilate", 0f); m.SetFloat("_OutlineWidth", 2f * d);
            m.EnableKeyword("OUTLINE_ON"); EditorUtility.SetDirty(m);
        }
        string[] a = { "Ink:#2f211b", "Green:#17571c", "Coral:#862a22", "Gold:#8a4c05", "Purple:#4d2280", "Blue:#1f3580", "Grey:#5f5954", "RibCoral:#7a261e", "RibPurple:#4d2280", "RibGold:#7d4406", "RibBlue:#1f4f6b", "Coach:#6e3a12", "Heart:#7a1712" };
        foreach (string s in a) Mat(s.Split(':')[0], s.Split(':')[1]);
        string[] b = { "Say0:#1f7a28", "Say1:#a35a08", "Say2:#a02b22", "Say3:#1f4f8f", "Say4:#8a4c05", "Say5:#8a3f10", "Combo1:#1f7a3c", "Combo2:#2747a6", "Combo3:#7a2aa6", "Combo4:#a85d06", "Miss:#8d1f18", "Count:#2f211b" };
        foreach (string s in b) Mat(s.Split(':')[0], s.Split(':')[1], .48f);
        AssetDatabase.SaveAssets();
    }
    static T New<T>(object v) where T : ScriptableObject
    {
        Mk(G + "ScriptableObject");
        string p = G + "ScriptableObject/" + typeof(T).Name + ".asset";
        T o = AssetDatabase.LoadAssetAtPath<T>(p);
        if (o == null) { o = ScriptableObject.CreateInstance<T>(); AssetDatabase.CreateAsset(o, p); }
        Sets(o, v); EditorUtility.SetDirty(o);
        return o;
    }
    static object R(ThemeRole r, string d, string n, string sd = null, string sn = null) => new { role = r, day = C(d), night = C(n), daySprite = S(sd), nightSprite = S(sn) };
    static object P(ThemeRole r, string s) => R(r, "#fff", "#fff", s, s + "_night");
    public static void Data()
    {
        Mk(G + "Materials");
        Material nm = new Material(Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default"));
        if (!File.Exists(G + "Materials/SpriteNormal.mat")) AssetDatabase.CreateAsset(nm, G + "Materials/SpriteNormal.mat");
        if (!File.Exists(G + "Materials/SpriteGray.mat")) AssetDatabase.CreateAsset(new Material(Shader.Find("Game/SpriteGray")), G + "Materials/SpriteGray.mat");

        New<HelpConfigSO>(new { });
        New<AdsConfigSO>(new { isInterstitialOn = false, fakeAdSecond = 3f });
        New<DailyConfigSO>(new { modes = new[] { new { itemAmount = 18, second = 180f }, new { itemAmount = 26, second = 120f } } });
        New<RewardConfigSO>(new
        {
            unlocks = new[] { new { feature = FeatureType.Wheel, level = 2 }, new { feature = FeatureType.Daily, level = 3 }, new { feature = FeatureType.KeyHunt, level = 6 }, new { feature = FeatureType.Tasks, level = 9 } },
            keyTiers = new[] { new { key = 3, hint = 1 }, new { key = 6, hint = 1 }, new { key = 9, hint = 2 }, new { key = 15, hint = 3 } },
            moreTier = new { key = 9, hint = 2 }, wheelValues = new[] { 6, 1, 3, 1, 4, 2, 2, 1 }
        });
        int[] none = { };
        object L(int m, int a, int b, bool h, int[] ids = null) => new { mapId = m, itemIds = ids ?? none, sideACount = a, sideBCount = b, isHard = h, isFlip = false };
        New<MapDataSO>(new
        {
            levels = new[] { L(1, 0, 0, false, new[] { 13, 12, 14, 15, 16, 18, 19, 9, 6, 10, 22, 0, 1, 2, 4, 7, 17, 20, 21, 25 }), L(3, 0, 0, false), L(2, 0, 0, false), L(4, 6, 0, false), L(5, 10, 0, true), L(6, 6, 0, false), L(7, 0, 8, false), L(8, 8, 0, false), L(9, 0, 8, false), L(10, 6, 6, true) },
            loopMaps = Enumerable.Range(1, 10).ToArray()
        });
        string[] names = { "Garage Sale", "Houseboat", "Laundromat", "Village Bakery", "Lake Camp", "Winter Market", "Seaside Boardwalk", "Old Bookshop", "Pumpkin Farm", "Greenhouse" };
        string[,] pr = { { "Howdy Dealer", "He overpriced that lamp." }, { "Rope Loaf", "Has never once untied a boat." }, { "The Odd Sock", "Lost in the wash since Tuesday." }, { "Solo Master", "Knows one chord. Plays it loud." }, { "Sir Stare", "He saw what you did." }, { "Fresh Puff", "Tumble dried on high." } };
        New<AlbumDataSO>(new
        {
            cards = Enumerable.Range(0, 6).Select(i => new { name = pr[i, 0], story = pr[i, 1], sprite = S("Album/Album_" + (i + 1)) }).ToArray(),
            maps = Enumerable.Range(0, 10).Select(i => new { name = names[i], thumb = S($"Thumbs/Map_{i + 1:00}") }).ToArray()
        });
        New<ItemThumbSO>(new
        {
            maps = Enumerable.Range(1, 10).Select(m => new { mapId = m, sprites = Directory.GetFiles(G + $"Art/ItemThumbs/Map_{m:00}", "*.png").OrderBy(f => f).Select(f => AssetDatabase.LoadAssetAtPath<Sprite>(f.Replace('\\', '/'))).ToArray() }).ToArray()
        });
        AudioClip A(string n) => AssetDatabase.LoadAssetAtPath<AudioClip>(G + "Audio/" + n + ".wav");
        New<SoundDataSO>(new
        {
            fxs = ((FxID[])Enum.GetValues(typeof(FxID))).Select(id => new { id, clip = A(id == FxID.CountGo ? "Count" : id.ToString()), volume = 1f, pitch = id == FxID.CountGo ? 2f : 1f }).ToArray(),
            sounds = new[] { new { id = SoundID.Music, clip = A("Music"), volume = 1f } }
        });
        New<ThemeSO>(new
        {
            roles = new[] {
                P(ThemeRole.Card,"card"),P(ThemeRole.Panel,"panel"),P(ThemeRole.Slot,"slot"),P(ThemeRole.Cell,"cell"),P(ThemeRole.CellOff,"cell_no"),P(ThemeRole.DotOff,"dot_off"),P(ThemeRole.PillCream,"pill_cream"),P(ThemeRole.Tag,"tag"),P(ThemeRole.TabOff,"tab_off"),
                R(ThemeRole.TextMain,"#2f211b","#f4ecff"),R(ThemeRole.TextSub,"#7a5638","#d9cdf2"),R(ThemeRole.TextCount,"#7a4313","#ffffff"),R(ThemeRole.TextDock,"#6e4526","#f4ecff"),R(ThemeRole.TextDockLock,"#8d7a62","#b3abd6"),
                R(ThemeRole.Box,"#f1dcb4","#45457a"),R(ThemeRole.BoxDone,"#c9ecb0","#2f6b4a"),R(ThemeRole.Dock,"#fff3d9","#34345a"),R(ThemeRole.HomeBackground,"#ffffff","#6a62a0"),R(ThemeRole.Cover,"#fdf8ee","#23233f"),
                R(ThemeRole.HudBar,"#5a3a4c","#2b2b4d"),R(ThemeRole.HudBarHard,"#7d4bb8","#7d4bb8"),R(ThemeRole.HudBarDaily,"#4a5fc0","#4a5fc0") }
        });
        AssetDatabase.SaveAssets();
    }
}
