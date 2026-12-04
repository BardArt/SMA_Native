using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;

internal static class SmaPlayMode
{
    [InitializeOnLoadMethod]
    private static void Initialize()
    {
        EditorApplication.delayCall += SetStartScene;
    }

    private static void SetStartScene()
    {
        var firstScene = EditorBuildSettings.scenes.FirstOrDefault(scene => scene.enabled);
        EditorSceneManager.playModeStartScene = firstScene == null
            ? null
            : AssetDatabase.LoadAssetAtPath<SceneAsset>(firstScene.path);
    }

    public static void Play()
    {
        SetStartScene();
        EditorApplication.EnterPlaymode();
    }
}
