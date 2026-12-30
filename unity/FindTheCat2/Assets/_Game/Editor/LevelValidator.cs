using System.Collections.Generic;
using System.IO;
using MyNamespace;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Mo tung scene level, dien so vat vao MapDataSO va bao loi
public static class LevelValidator
{
    private const float HALF_SCENE = Variables.SCENE_SIZE / Variables.PIXELS_PER_UNIT / 2f;
    private const float MIN_SPOT_DISTANCE = 0.54f;
    private static readonly HashSet<int> specialMaps = new HashSet<int>();
    private const string MAP_DATA = "Assets/_Game/ScriptableObject/MapDataSO.asset";

    // kiem tra het va in ket qua ra Console
    [MenuItem("Game/Level/Kiem tra moi level")]
    public static void CheckAll()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        List<string> errors = Run();
        foreach (string error in errors) Debug.LogError(error);
        Debug.Log("LevelValidator: " + LevelImporter.GetMapIds().Count + " level, " + errors.Count + " loi");
    }

    // tra ve danh sach loi, test cung dung ham nay
    public static List<string> Run()
    {
        List<string> errors = new List<string>();
        MapDataSO mapData = AssetDatabase.LoadAssetAtPath<MapDataSO>(MAP_DATA);
        SerializedObject data = new SerializedObject(mapData);
        SerializedProperty infos = data.FindProperty("mapInfos");
        List<int> mapIds = LevelImporter.GetMapIds();
        infos.arraySize = mapIds.Count;
        specialMaps.Clear();
        Dictionary<int, int> spotCounts = new Dictionary<int, int>();
        for (int i = 0; i < mapIds.Count; i++)
        {
            int mapId = mapIds[i];
            CheckMap(mapId, errors, out int itemCount, out int spotCount);
            spotCounts[mapId] = spotCount;
            SerializedProperty info = infos.GetArrayElementAtIndex(i);
            info.FindPropertyRelative("mapId").intValue = mapId;
            info.FindPropertyRelative("itemCount").intValue = itemCount;
            info.FindPropertyRelative("spotCount").intValue = spotCount;
        }
        data.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.SaveAssetIfDirty(mapData);

        for (int level = 1; level <= 60; level++)            // du de quay het moi tranh va moi kieu level
        {
            LevelConfig config = mapData.GetNormal(level);
            if (config.isSpecial && !specialMaps.Contains(config.mapId)) errors.Add("Level " + level + " can vat dac biet, Level" + config.mapId + " chua co");
            int need = config.spotItems.Count;
            int expect = CountExpected(level, data);
            if (need < expect) errors.Add("Level " + level + " can " + expect + " cho dat, Level" + config.mapId + " chi co " + spotCounts[config.mapId]);
        }
        return errors;
    }

    // so do phu ma bang level yeu cau
    private static int CountExpected(int level, SerializedObject data)
    {
        SerializedProperty levels = data.FindProperty("levels");
        List<LevelEntry> table = new List<LevelEntry>();
        for (int i = 0; i < levels.arraySize; i++)
        {
            SerializedProperty entry = levels.GetArrayElementAtIndex(i);
            table.Add(new LevelEntry
            {
                mapId = entry.FindPropertyRelative("mapId").intValue,
                sideACount = entry.FindPropertyRelative("sideACount").intValue,
                sideBCount = entry.FindPropertyRelative("sideBCount").intValue
            });
        }
        SerializedProperty loops = data.FindProperty("loopMaps");
        List<int> loopMaps = new List<int>();
        for (int i = 0; i < loops.arraySize; i++) loopMaps.Add(loops.GetArrayElementAtIndex(i).intValue);
        LevelEntry result = LevelRule.GetEntry(level, table, loopMaps);
        int key = level >= data.FindProperty("keyFromLevel").intValue ? data.FindProperty("keyPerLevel").intValue : 0;
        return result.sideACount + result.sideBCount + key;
    }

    // kiem tra 1 scene level
    private static void CheckMap(int mapId, List<string> errors, out int itemCount, out int spotCount)
    {
        itemCount = spotCount = 0;
        string name = "Level" + mapId;
        string path = LevelImporter.GetScenePath(mapId);
        if (!File.Exists(path))
        {
            errors.Add(name + ": chua co scene");
            return;
        }
        Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
        GameObject[] roots = scene.GetRootGameObjects();
        if (roots.Length != 1 || !roots[0].TryGetComponent(out Level level))
        {
            errors.Add(name + ": phai co dung 1 object goc gan Level");
            return;
        }
        if (RenderSettings.skybox != null) errors.Add(name + ": con bau troi 3D, vao Window > Rendering > Lighting > Environment de bo");
        if (level.GetComponentInChildren<Camera>(true) != null) errors.Add(name + ": co Camera trong scene level");
        if (level.GetComponentInChildren<Canvas>(true) != null) errors.Add(name + ": co Canvas trong scene level");
        if (level.GetComponentInChildren<UnityEngine.EventSystems.EventSystem>(true) != null) errors.Add(name + ": co EventSystem trong scene level");

        foreach (SpriteRenderer renderer in level.GetComponentsInChildren<SpriteRenderer>(true))
        {
            Sprite sprite = renderer.sprite;
            if (sprite == null) errors.Add(name + "/" + renderer.transform.parent.name + ": thieu hinh");
            else if ((sprite.pivot - sprite.rect.size / 2f).magnitude > 0.6f) errors.Add(name + "/" + sprite.name + ": pivot khong o giua");
        }

        SerializedObject data = new SerializedObject(level);
        SerializedProperty items = data.FindProperty("mainItems");
        Item special = data.FindProperty("specialItem").objectReferenceValue as Item;
        if (special != null && level.SpecialPicture == null) errors.Add(name + ": vat dac biet thieu hinh lon");
        if (special != null && (Mathf.Abs(special.TouchCenter.x) > HALF_SCENE || Mathf.Abs(special.TouchCenter.y) > HALF_SCENE)) errors.Add(name + ": vat dac biet nam ngoai tranh");
        if (special != null) specialMaps.Add(mapId);
        SerializedProperty spots = data.FindProperty("spots");
        itemCount = items.arraySize;
        spotCount = spots.arraySize;
        List<Item> list = new List<Item>();
        for (int i = 0; i < itemCount; i++)
        {
            Item item = items.GetArrayElementAtIndex(i).objectReferenceValue as Item;
            if (item == null) errors.Add(name + ": mainItems o " + i + " bi trong");
            else list.Add(item);
        }
        for (int i = 0; i < list.Count; i++)
        {
            Vector2 center = list[i].TouchCenter;
            if (Mathf.Abs(center.x) > HALF_SCENE || Mathf.Abs(center.y) > HALF_SCENE) errors.Add(name + "/" + list[i].name + ": nam ngoai tranh");
            for (int j = 0; j < i; j++)
            {
                if (Vector2.Distance(center, list[j].TouchCenter) < Mathf.Max(list[i].TouchRadius, list[j].TouchRadius))
                    errors.Add(name + ": " + list[i].name + " va " + list[j].name + " qua gan nhau");
            }
        }
        for (int i = 0; i < spotCount; i++)
        {
            Transform spot = spots.GetArrayElementAtIndex(i).objectReferenceValue as Transform;
            if (spot == null)
            {
                errors.Add(name + ": spots o " + i + " bi trong");
                continue;
            }
            for (int j = 0; j < i; j++)
            {
                Transform other = spots.GetArrayElementAtIndex(j).objectReferenceValue as Transform;
                if (other != null && Vector2.Distance(spot.position, other.position) < MIN_SPOT_DISTANCE) errors.Add(name + ": " + spot.name + " va " + other.name + " qua gan nhau");
            }
        }

        foreach (string dependency in AssetDatabase.GetDependencies(path))
        {
            if (dependency.StartsWith(LevelImporter.LEVEL_ROOT) && !dependency.StartsWith(LevelImporter.LEVEL_ROOT + name + "/")) errors.Add(name + ": tro sang " + dependency);
        }
        AddressableAssetEntry entry = AddressableAssetSettingsDefaultObject.Settings.FindAssetEntry(AssetDatabase.AssetPathToGUID(path));
        if (entry == null || entry.address != name) errors.Add(name + ": sai dia chi Addressables");
    }
}
