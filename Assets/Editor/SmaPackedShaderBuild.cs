using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using Debug = UnityEngine.Debug;

internal sealed class SmaPackedShaderBuild : IPostprocessBuildWithReport
{
    public int callbackOrder => int.MaxValue;

    public void OnPostprocessBuild(BuildReport Report)
    {
        if (Report.summary.platform != BuildTarget.StandaloneWindows64)
        {
            return;
        }

        var sources = Report.packedAssets.SelectMany(file => file.contents
            .Where(item => item.id != 0 && (item.type == typeof(Shader) || item.type == typeof(ComputeShader)) &&
                item.sourceAssetPath.StartsWith("Assets/", StringComparison.Ordinal) &&
                item.sourceAssetPath.EndsWith(".asset", StringComparison.OrdinalIgnoreCase))
            .Select(item => $"{file.shortPath}\t{item.id}\t{item.type.Name}\t{item.sourceAssetPath}"))
            .Distinct().ToArray();
        if (sources.Length == 0)
        {
            return;
        }

        var project = Path.GetDirectoryName(Application.dataPath);
        var cache = Path.Combine(project, "Library", "SmaShaderBuild");
        Directory.CreateDirectory(cache);
        var manifest = Path.Combine(cache, "packed-shaders.tsv");
        File.WriteAllLines(manifest, sources);

        var executable = Path.GetFullPath(Report.summary.outputPath);
        var data = Path.Combine(Path.GetDirectoryName(executable), Path.GetFileNameWithoutExtension(executable) + "_Data");
        var script = Path.Combine(project, "Tools", "RestorePlayerShaders.py");
        var arguments = $"-I -u \"{script}\" \"{data}\" \"{manifest}\"";
        var startInfo = new ProcessStartInfo("py", "-3 " + arguments)
        {
            WorkingDirectory = project,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };

        using var process = new Process { StartInfo = startInfo };
        try
        {
            try
            {
                process.Start();
            }
            catch (Win32Exception error) when (error.NativeErrorCode == 2)
            {
                startInfo.FileName = "python";
                startInfo.Arguments = arguments;
                process.Start();
            }
        }
        catch (Win32Exception error)
        {
            throw new BuildFailedException($"SMA shader restoration requires Python 3 with pip. {error.Message}");
        }

        var output = process.StandardOutput.ReadToEndAsync();
        var errors = process.StandardError.ReadToEndAsync();
        process.WaitForExit();
        var log = output.GetAwaiter().GetResult() + errors.GetAwaiter().GetResult();
        File.WriteAllText(Path.Combine(cache, "restore.log"), log);
        if (process.ExitCode != 0)
        {
            throw new BuildFailedException($"SMA shader restoration failed.\n{log}");
        }
        Debug.Log(log.TrimEnd());
    }
}
