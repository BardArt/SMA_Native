
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

public static class CityAlleyBakeVerification
{
    private const string ScenePath = "Packages/tvalle.sma.escenas/Alleys/CityAlleyAfternoon.unity";
    private const string BakePath = "Packages/tvalle.sma.escenas/Alleys/CityAlleyAfternoon/LightingData.asset";

    // Loads the saved scene and checks its mesh renderers and baked lighting.
    public static void Run()
    {
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var renderers = scene.GetRootGameObjects()
            .SelectMany(root => root.GetComponentsInChildren<MeshRenderer>(true))
            .Where(renderer => renderer.enabled && renderer.gameObject.activeInHierarchy)
            .ToArray();
        var maps = LightmapSettings.lightmaps;
        var activeAsset = AssetDatabase.GetAssetPath(Lightmapping.lightingDataAsset);
        var colorMaps = maps.Count(map => map.lightmapColor);
        var bakedRenderers = renderers.Count(renderer => renderer.lightmapIndex >= 0 && renderer.lightmapIndex < maps.Length);
        var hiddenRenderers = renderers.Count(renderer => SceneVisibilityManager.instance.IsHidden(renderer.gameObject));
        var meshes = renderers.Count(renderer => renderer.TryGetComponent<MeshFilter>(out var filter) && filter.sharedMesh);
        var shaderGroups = renderers.SelectMany(renderer => renderer.sharedMaterials)
            .Where(material => material)
            .GroupBy(material => material.shader ? $"{material.shader.name} (supported={material.shader.isSupported})" : "missing shader")
            .OrderByDescending(group => group.Count())
            .Take(10);
        Debug.Log($"CITY_ALLEY_CHECK: bake={activeAsset}; color maps={colorMaps}; active renderers={renderers.Length}; renderers with meshes={meshes}; lightmapped renderers={bakedRenderers}; hidden renderers={hiddenRenderers}; device={SystemInfo.graphicsDeviceType}");
        Debug.Log($"CITY_ALLEY_CHECK: shaders {string.Join(", ", shaderGroups.Select(group => $"{group.Key}: {group.Count()}"))}");
        if (activeAsset != BakePath || colorMaps != 36 || bakedRenderers == 0 || meshes != renderers.Length)
        {
            throw new InvalidOperationException("The saved CityAlleyAfternoon bake did not load correctly.");
        }

        var logIndex = Array.IndexOf(Environment.GetCommandLineArgs(), "-logFile");
        var output = Path.GetDirectoryName(Environment.GetCommandLineArgs()[logIndex + 1]);
        var cameraObject = new GameObject("City Alley verification camera");
        try
        {
            var camera = cameraObject.AddComponent<Camera>();
            camera.enabled = false;
            camera.useOcclusionCulling = false;
            camera.fieldOfView = 65;
            camera.nearClipPlane = 0.025f;
            camera.farClipPlane = 140;
            cameraObject.AddComponent<HDAdditionalCameraData>().volumeLayerMask = -1;
            var rotation = new Quaternion(-0.12754439f, 0.14583164f, -0.018989345f, -0.98086953f);
            var position = new Vector3(-4.7134824f, 6.065935f, -13.923612f) - rotation * Vector3.forward;
            camera.transform.SetPositionAndRotation(position, rotation);
            Capture(camera, Path.Combine(output, "city-alley-with-lightmaps.png"));

            LightmapSettings.lightmaps = Array.Empty<LightmapData>();
            Capture(camera, Path.Combine(output, "city-alley-without-lightmaps.png"));
            LightmapSettings.lightmaps = maps;
            Debug.Log("CITY_ALLEY_CHECK: camera renders captured");
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(cameraObject);
        }
    }

    // Renders an editor-only camera to a temporary PNG.
    private static void Capture(Camera Camera, string Path)
    {
        var target = RenderTexture.GetTemporary(800, 450, 24, RenderTextureFormat.ARGB32);
        var image = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
        var previous = RenderTexture.active;
        try
        {
            var request = new RenderPipeline.StandardRequest { destination = target };
            RenderPipeline.SubmitRenderRequest(Camera, request);
            RenderTexture.active = target;
            image.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
            File.WriteAllBytes(Path, image.EncodeToPNG());
        }
        finally
        {
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(target);
            UnityEngine.Object.DestroyImmediate(image);
        }
    }
}
