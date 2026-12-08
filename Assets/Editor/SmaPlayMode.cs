using System;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

internal static class SmaPlayMode
{
    private static readonly Type HierarchyWindowType =
        Type.GetType("Unity.Hierarchy.Editor.HierarchyWindow, UnityEditor.HierarchyModule");

    [InitializeOnLoadMethod]
    private static void Initialize()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            ClearHierarchyViewModelState();
        }
        EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        EditorApplication.delayCall += SetStartScene;
    }

    private static void OnPlayModeStateChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.ExitingEditMode || state == PlayModeStateChange.EnteredPlayMode)
        {
            ClearHierarchyViewModelState();
        }
    }

    // Unity 6000.6 HierarchyWindow throws "Assertion failed on expression: 'manager != NULL'"
    // in HierarchyViewModel.SetState when restoring multi-scene ViewModelState across playModeStartScene transitions.
    private static void ClearHierarchyViewModelState()
    {
        if (HierarchyWindowType == null)
        {
            return;
        }
        try
        {
            var viewStateField = HierarchyWindowType.GetField("m_ViewState", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            if (viewStateField == null)
            {
                return;
            }
            var windows = Resources.FindObjectsOfTypeAll(HierarchyWindowType);
            for (int i = 0; i < windows.Length; i++)
            {
                var win = windows[i];
                if (win == null) continue;
                var viewState = viewStateField.GetValue(win);
                if (viewState == null) continue;
                var vsType = viewState.GetType();
                var vmField = vsType.GetField("ViewModelState", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
                var validField = vsType.GetField("ValidContent", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
                if (vmField != null)
                {
                    vmField.SetValue(viewState, Array.Empty<byte>());
                }
                if (validField != null)
                {
                    object zero = validField.FieldType.IsEnum ? Enum.ToObject(validField.FieldType, 0) : 0;
                    validField.SetValue(viewState, zero);
                }
                viewStateField.SetValue(win, viewState);
            }
        }
        catch
        {
            // Ignore internal Unity Editor API changes.
        }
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
