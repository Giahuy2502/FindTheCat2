using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

// Bam Play o scene nao cung chay Game.unity. Dang mo LevelX thi vao thang tranh do
[InitializeOnLoad]
public static class PlayFromGame
{
    private const string GAME_SCENE = "Assets/_Game/Scenes/Game.unity";

    static PlayFromGame() => EditorApplication.playModeStateChanged += OnStateChanged;

    // truoc khi vao Play thi ghi lai tranh dang mo
    private static void OnStateChanged(PlayModeStateChange state)
    {
        if (state != PlayModeStateChange.ExitingEditMode) return;
        EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(GAME_SCENE);
        string name = SceneManager.GetActiveScene().name;
        bool isLevel = name.StartsWith("Level") && int.TryParse(name.Substring(5), out _);
        SessionState.SetInt("Game.TestMap", isLevel ? int.Parse(name.Substring(5)) : 0);
    }
}
