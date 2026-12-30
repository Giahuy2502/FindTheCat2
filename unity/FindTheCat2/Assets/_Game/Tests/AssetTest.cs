using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Kiem tra tranh, prefab va scene level
public class AssetTest
{
    // moi scene level phai dung quy tac, xem LevelValidator
    [Test]
    public void AllLevels_AreValid()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
        CollectionAssert.IsEmpty(LevelValidator.Run());
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
    }

    // ten prefab trong Resources/UI phai trung ten class
    [Test]
    public void CanvasPrefab_NameMatchesClass()
    {
        UICanvas[] canvases = Resources.LoadAll<UICanvas>("UI");
        Assert.IsNotEmpty(canvases);
        foreach (UICanvas canvas in canvases) Assert.AreEqual(canvas.GetType().Name, canvas.name);
    }

    // moi class canvas deu co prefab
    [Test]
    public void CanvasClass_HasPrefab()
    {
        foreach (System.Type type in TypeCache.GetTypesDerivedFrom<UICanvas>().Where(type => !type.IsAbstract && type.Name.StartsWith("Canvas")))
        {
            Assert.IsNotNull(Resources.Load("UI/" + type.Name), type.Name);
        }
    }

    // moi sprite cua game co pivot Center
    [Test]
    public void Sprites_PivotIsCenter()
    {
        foreach (string guid in AssetDatabase.FindAssets("t:Sprite", new[] { "Assets/_Game" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            Assert.Less((sprite.pivot - sprite.rect.size / 2f).magnitude, 0.6f, path);
        }
    }

    // prefab khong duoc mat script hay o trong bi gay
    [Test]
    public void Prefabs_HaveNoMissingScript()
    {
        foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/_Game" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            foreach (Transform child in AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponentsInChildren<Transform>(true))
            {
                Assert.AreEqual(0, GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(child.gameObject), path + "/" + child.name);
            }
        }
    }

    // mo app phai vao Loading truoc, va khong co scene level trong Build Settings
    [Test]
    public void BuildScenes_LoadingThenGame()
    {
        string[] names = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => System.IO.Path.GetFileNameWithoutExtension(scene.path)).ToArray();
        CollectionAssert.AreEqual(new[] { "Loading", "Game" }, names);
    }

    // moi canvas trong scene phai theo man chuan 1080 x 1920
    [Test]
    public void CanvasScaler_Is1080x1920()
    {
        foreach (string name in new[] { "Loading", "Game" })
        {
            EditorSceneManager.OpenScene("Assets/_Game/Scenes/" + name + ".unity");
            UnityEngine.UI.CanvasScaler[] scalers = Object.FindObjectsByType<UnityEngine.UI.CanvasScaler>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            Assert.IsNotEmpty(scalers);
            foreach (UnityEngine.UI.CanvasScaler scaler in scalers) Assert.AreEqual(new Vector2(1080f, 1920f), scaler.referenceResolution, name + "/" + scaler.name);
        }
    }

    // project 2D dung Built-in, them URP vao thi shader va vat lieu hien tai khong ve duoc
    [Test]
    public void RenderPipeline_IsBuiltIn()
    {
        Assert.IsNull(UnityEngine.Rendering.GraphicsSettings.defaultRenderPipeline);
        Assert.IsNull(QualitySettings.renderPipeline);
    }

    // level nao bat vat dac biet thi phai co ten, cau chu va anh nho cho album
    [Test]
    public void SpecialLevels_HaveData()
    {
        MapDataSO mapData = AssetDatabase.LoadAssetAtPath<MapDataSO>("Assets/_Game/ScriptableObject/MapDataSO.asset");
        SpecialDataSO specialData = AssetDatabase.LoadAssetAtPath<SpecialDataSO>("Assets/_Game/ScriptableObject/SpecialDataSO.asset");
        int count = 0;
        for (int level = 1; level <= 60; level++)
        {
            LevelConfig config = mapData.GetNormal(level);
            if (!config.isSpecial) continue;
            SpecialDataSO.Special special = specialData.Get(config.mapId);
            Assert.IsNotNull(special.thumb, "level " + level);
            Assert.IsNotEmpty(special.name);
            Assert.IsNotEmpty(special.topText);
            count++;
        }
        Assert.AreEqual(specialData.Specials.Length, count);
    }

    // moi nen Home co du ngay va dem, moi hinh giua Home co quang sang va cau noi
    [Test]
    public void HomeScene_HasDayNightAndTalk()
    {
        HomeSceneSO homeScene = AssetDatabase.LoadAssetAtPath<HomeSceneSO>("Assets/_Game/ScriptableObject/HomeSceneSO.asset");
        AlbumDataSO album = AssetDatabase.LoadAssetAtPath<AlbumDataSO>("Assets/_Game/ScriptableObject/AlbumDataSO.asset");
        Assert.IsNotEmpty(homeScene.Places);
        foreach (HomeSceneSO.Place place in homeScene.Places)
        {
            Assert.IsNotNull(place.day, place.name);
            Assert.IsNotNull(place.night, place.name);
            Assert.IsNotEmpty(homeScene.GetAir(place.air).sprites, place.name);
        }
        Assert.IsNotEmpty(homeScene.GetAir(MyNamespace.HomeAirType.Glow).sprites);
        for (int i = 0; i < album.CardCount; i++)
        {
            Assert.IsNotNull(album.GetCard(i).halo, album.GetCard(i).name);
            Assert.IsNotEmpty(album.GetCard(i).talks, album.GetCard(i).name);
        }
    }
}
