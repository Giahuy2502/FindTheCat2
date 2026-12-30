using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

// Bam Play o scene nao cung chay tu Loading.unity nhu tren may that. Dang mo LevelX thi vao thang tranh do
[InitializeOnLoad]
public static class PlayFromGame
{
    private const string START_SCENE = "Assets/_Game/Scenes/Loading.unity";

    static PlayFromGame() => EditorApplication.playModeStateChanged += OnStateChanged;

    // truoc khi vao Play thi ghi lai tranh dang mo
    private static void OnStateChanged(PlayModeStateChange state)
    {
        if (state != PlayModeStateChange.ExitingEditMode) return;
        EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(START_SCENE);
        string name = SceneManager.GetActiveScene().name;
        bool isLevel = name.StartsWith("Level") && int.TryParse(name.Substring(5), out _);
        SessionState.SetInt("Game.TestMap", isLevel ? int.Parse(name.Substring(5)) : 0);
    }
}
