using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEditor.SceneManagement;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.U2D;

// Dung scene LevelX tu level_import.json. Scene da co thi khong dung vao, vi co the da chinh tay
public static class LevelImporter
{
    [Serializable] private class MapFile { public int mapId; public string mapName; public ItemInfo[] items; public SpotInfo[] spots; public SpecialInfo special; }
    [Serializable] private struct ItemInfo { public float x, y, touchX, touchY, radius; public bool isCut; public float popX, popY; }
    [Serializable] private struct SpecialInfo { public float x, y, radius; }
    [Serializable] private struct SpotInfo { public float x, y; }

    public const string LEVEL_ROOT = "Assets/_Game/Levels/";
    public const string NORMAL_MATERIAL = "Assets/_Game/Materials/SpriteNormal.mat";

    // duong dan scene cua 1 tranh
    public static string GetScenePath(int mapId) => LEVEL_ROOT + "Level" + mapId + "/Level" + mapId + ".unity";

    // so cua moi thu muc LevelX, xep tang dan
    public static List<int> GetMapIds()
    {
        List<int> ids = new List<int>();
        foreach (string folder in Directory.GetDirectories(LEVEL_ROOT))
        {
            if (int.TryParse(Path.GetFileName(folder).Replace("Level", ""), out int id)) ids.Add(id);
        }
        ids.Sort();
        return ids;
    }

    // dung moi level chua co scene
    [MenuItem("Game/Level/Dung cac level con thieu")]
    public static void BuildMissing()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        foreach (int mapId in GetMapIds())
        {
            if (!File.Exists(GetScenePath(mapId))) Build(mapId);
            SetAddress(mapId);
        }
        AssetDatabase.SaveAssets();
    }

    // dung lai scene level dang mo tu dau, mat het chinh sua tay
    [MenuItem("Game/Level/Dung lai level dang mo")]
    public static void RebuildCurrent()
    {
        if (!int.TryParse(SceneManager.GetActiveScene().name.Replace("Level", ""), out int mapId)) return;
        if (!EditorUtility.DisplayDialog("Dung lai Level" + mapId, "Moi chinh sua tay trong scene nay se mat.", "Dung lai", "Thoi")) return;
        Build(mapId);
        SetAddress(mapId);
    }

    // them vat dac biet vao cac scene chua co, khong dung toi vat khac
    [MenuItem("Game/Level/Them vat dac biet con thieu")]
    public static void AddMissingSpecials()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        foreach (int mapId in GetMapIds())
        {
            if (!File.Exists(GetScenePath(mapId))) continue;
            string folder = LEVEL_ROOT + "Level" + mapId + "/";
            Scene scene = EditorSceneManager.OpenScene(GetScenePath(mapId));
            Level level = scene.GetRootGameObjects()[0].GetComponent<Level>();
            if (new SerializedObject(level).FindProperty("specialItem").objectReferenceValue != null) continue;
            MapFile map = JsonUtility.FromJson<MapFile>(File.ReadAllText(folder + "level_import.json"));
            if (!AddSpecial(level, level.transform.Find("Root"), folder, map.special)) continue;
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }
    }

    // dat vat dac biet, tranh khong co hinh Special.png thi bo qua
    private static bool AddSpecial(Level level, Transform root, string folder, SpecialInfo info)
    {
        if (!File.Exists(folder + "Textures/Special.png")) return false;
        Item item = AddChild(root, "Special", new Vector2(info.x, info.y)).gameObject.AddComponent<Item>();
        SpriteRenderer renderer = AddChild(item.transform, "Visual", Vector2.zero).gameObject.AddComponent<SpriteRenderer>();
        renderer.sprite = LoadSprite(folder + "Textures/Special.png");
        renderer.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(NORMAL_MATERIAL);
        renderer.sortingOrder = 100;
        SerializedObject data = new SerializedObject(item);
        data.FindProperty("spriteRenderer").objectReferenceValue = renderer;
        data.FindProperty("touchRadius").floatValue = info.radius;
        data.ApplyModifiedPropertiesWithoutUndo();
        SerializedObject levelData = new SerializedObject(level);
        levelData.FindProperty("specialItem").objectReferenceValue = item;
        levelData.FindProperty("specialPicture").objectReferenceValue = LoadSprite(folder + "Textures/Special_Pop.png");
        levelData.ApplyModifiedPropertiesWithoutUndo();
        return true;
    }

    // tao scene chi co 1 object goc la Level
    private static void Build(int mapId)
    {
        string folder = LEVEL_ROOT + "Level" + mapId + "/";
        MapFile map = JsonUtility.FromJson<MapFile>(File.ReadAllText(folder + "level_import.json"));
        Material material = AssetDatabase.LoadAssetAtPath<Material>(NORMAL_MATERIAL);
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        RenderSettings.skybox = null;                        // project 2D, khong de bau troi mac dinh cua 3D
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        Level level = new GameObject("Level").AddComponent<Level>();
        Transform root = AddChild(level.transform, "Root", Vector2.zero);

        SpriteRenderer background = AddChild(root, "Background", Vector2.zero).gameObject.AddComponent<SpriteRenderer>();
        background.sprite = LoadSprite(folder + "Textures/Background.png");
        background.sharedMaterial = material;

        Transform itemParent = AddChild(root, "MainItems", Vector2.zero);
        List<UnityEngine.Object> items = new List<UnityEngine.Object>();
        for (int i = 0; i < map.items.Length; i++)
        {
            ItemInfo info = map.items[i];
            string name = "Item_" + i.ToString("00");
            Item item = AddChild(itemParent, name, new Vector2(info.x, info.y)).gameObject.AddComponent<Item>();
            SpriteRenderer renderer = AddChild(item.transform, "Visual", Vector2.zero).gameObject.AddComponent<SpriteRenderer>();
            renderer.sprite = LoadSprite(folder + "Textures/" + name + ".png");
            renderer.sharedMaterial = material;
            renderer.sortingOrder = i + 1;
            SerializedObject data = new SerializedObject(item);
            data.FindProperty("spriteRenderer").objectReferenceValue = renderer;
            data.FindProperty("popSprite").objectReferenceValue = info.isCut ? LoadSprite(folder + "Textures/" + name + "_Pop.png") : null;
            data.FindProperty("popOffset").vector2Value = new Vector2(info.popX, info.popY);
            data.FindProperty("touchOffset").vector2Value = new Vector2(info.touchX, info.touchY);
            data.FindProperty("touchRadius").floatValue = info.radius;
            data.ApplyModifiedPropertiesWithoutUndo();
            items.Add(item);
        }

        Transform spotParent = AddChild(root, "Spots", Vector2.zero);
        List<UnityEngine.Object> spots = new List<UnityEngine.Object>();
        for (int i = 0; i < map.spots.Length; i++) spots.Add(AddChild(spotParent, "Spot_" + i.ToString("00"), new Vector2(map.spots[i].x, map.spots[i].y)));

        SerializedObject levelData = new SerializedObject(level);
        levelData.FindProperty("root").objectReferenceValue = root;
        levelData.FindProperty("background").objectReferenceValue = background;
        SetArray(levelData.FindProperty("mainItems"), items);
        SetArray(levelData.FindProperty("spots"), spots);
        levelData.ApplyModifiedPropertiesWithoutUndo();
        AddSpecial(level, root, folder, map.special);
        EditorSceneManager.SaveScene(scene, GetScenePath(mapId));
        BuildAtlas(folder, mapId);
    }

    // gom hinh vat cua level vao 1 atlas. Nen de rieng vi da lon san
    private static void BuildAtlas(string folder, int mapId)
    {
        string path = folder + "Atlas" + mapId + ".spriteatlasv2";
        if (File.Exists(path)) return;
        SpriteAtlasAsset atlas = new SpriteAtlasAsset();
        List<UnityEngine.Object> textures = new List<UnityEngine.Object>();
        foreach (string file in Directory.GetFiles(folder + "Textures", "Item_*.png")) textures.Add(AssetDatabase.LoadAssetAtPath<Texture2D>(file.Replace('\\', '/')));
        atlas.Add(textures.ToArray());
        SpriteAtlasAsset.Save(atlas, path);
        AssetDatabase.ImportAsset(path);
        SpriteAtlasImporter importer = (SpriteAtlasImporter)AssetImporter.GetAtPath(path);
        importer.packingSettings = new SpriteAtlasPackingSettings { enableRotation = false, enableTightPacking = false, padding = 4 };
        foreach (string platform in new[] { "Android", "iPhone" })
        {
            importer.SetPlatformSettings(new TextureImporterPlatformSettings { name = platform, overridden = true, maxTextureSize = 2048, format = TextureImporterFormat.ASTC_4x4 });
        }
        importer.SaveAndReimport();
    }

    // moi level 1 group va 1 dia chi LevelX
    private static void SetAddress(int mapId)
    {
        AddressableAssetSettings settings = AddressableAssetSettingsDefaultObject.GetSettings(true);
        string name = "Level" + mapId;
        AddressableAssetGroup group = settings.FindGroup(name);
        if (group == null) group = settings.CreateGroup(name, false, false, true, null, typeof(BundledAssetGroupSchema), typeof(ContentUpdateGroupSchema));
        settings.CreateOrMoveEntry(AssetDatabase.AssetPathToGUID(GetScenePath(mapId)), group).address = name;
    }

    // tao object con o vi tri pos
    private static Transform AddChild(Transform parent, string name, Vector2 pos)
    {
        Transform child = new GameObject(name).transform;
        child.SetParent(parent, false);
        child.localPosition = pos;
        return child;
    }

    // nap sprite, thieu thi bao ngay
    private static Sprite LoadSprite(string path)
    {
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite == null) Debug.LogError("Thieu sprite " + path);
        return sprite;
    }

    // ghi danh sach object vao field mang
    private static void SetArray(SerializedProperty property, List<UnityEngine.Object> values)
    {
        property.arraySize = values.Count;
        for (int i = 0; i < values.Count; i++) property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
    }
}
