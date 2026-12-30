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
}
