using UnityEditor;
using UnityEditor.Build.Reporting;
using System.IO;

public static class CiBuildScripts
{
    static string[] Scenes => new[]
    {
        "Assets/Scenes/SampleScene.unity"
    };

    [MenuItem("Build/Windows 64")]
    public static void BuildWindows64()
    {
        var outDir = "Build/Windows";
        Directory.CreateDirectory(outDir);
        var outputPath = Path.Combine(outDir, "Game.exe");

        var report = BuildPipeline.BuildPlayer(
            Scenes,
            outputPath,
            BuildTarget.StandaloneWindows64,
            BuildOptions.None
        );

        if (report.summary.result != BuildResult.Succeeded)
        {
            throw new System.Exception($"Windows build failed: {report.summary.result}");
        }
    }
}
