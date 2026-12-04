using System;
using System.IO;
using UnityEditor;
using UnityEditor.AddressableAssets.Build;
using UnityEditor.AddressableAssets.Build.DataBuilders;
using UnityEngine;
using UnityEngine.AddressableAssets;

internal sealed class SmaRecoveredAddressables : BuildScriptBase
{
    public override string Name => "Use Recovered Build (SMA)";

    private static string RecoveredPath => Path.Combine(Application.streamingAssetsPath, "aa").Replace('\\', '/');

    public override bool CanBuildData<T>()
    {
        return typeof(T).IsAssignableFrom(typeof(AddressablesPlayModeBuildResult));
    }

    protected override TResult BuildDataImplementation<TResult>(AddressablesDataBuilderInput BuilderInput)
    {
        var catalogPath = RecoveredPath + "/settings.json";
        if (!File.Exists(catalogPath) || !File.Exists(RecoveredPath + "/catalog.json"))
        {
            return AddressableAssetBuildResult.CreateResult<TResult>(null, 0, "The recovered Addressables catalog is missing from StreamingAssets/aa.");
        }

        PlayerPrefs.SetString(Addressables.kAddressablesRuntimeDataPath, catalogPath);
        PlayerPrefs.DeleteKey(Addressables.kAddressablesRuntimeBuildLogPath);
        return AddressableAssetBuildResult.CreateResult<TResult>(catalogPath, 0);
    }

    // The recovered catalog uses RuntimePath tokens from the built player.
    [InitializeOnLoadMethod]
    private static void Configure()
    {
        var editorPath = Addressables.BuildPath.TrimEnd('/', '\\').Replace('\\', '/') + "/";
        var recoveredPath = RecoveredPath + "/";
        var recoveredSettings = recoveredPath + "settings.json";
        var fallbackSettings = File.Exists(editorPath + "settings.json") ? string.Empty : recoveredSettings;
        var previousTransform = Addressables.InternalIdTransformFunc;
        Addressables.InternalIdTransformFunc = location =>
        {
            var id = previousTransform?.Invoke(location) ?? location.InternalId;
            var path = id.Replace('\\', '/');
            if (path.StartsWith(editorPath, StringComparison.OrdinalIgnoreCase) &&
                PlayerPrefs.GetString(Addressables.kAddressablesRuntimeDataPath, fallbackSettings) == recoveredSettings)
            {
                return recoveredPath + path.Substring(editorPath.Length);
            }

            return id;
        };
    }
}
