using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Build game ra PC (Windows) hoặc Android bằng dòng lệnh / menu.
/// Menu: Tools > Cube Runner > 2. Build Windows
/// CLI : Unity.exe -batchmode -quit -projectPath . -executeMethod BuildScript.BuildWindows
/// </summary>
public static class BuildScript
{
    private static readonly string[] Scenes =
    {
        "Assets/Scenes/Menu.unity",
        "Assets/Scenes/Level1.unity"
    };

    [MenuItem("Tools/Cube Runner/2. Build Windows (PC)")]
    public static void BuildWindows()
    {
        PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Standalone, "com.git.tuanbach");

        string outputDir = "Build/Windows";
        Directory.CreateDirectory(outputDir);

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = Scenes,
            locationPathName = outputDir + "/CubeRunner.exe",
            target = BuildTarget.StandaloneWindows64,
            targetGroup = BuildTargetGroup.Standalone,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;

        Debug.Log($"===== BUILD PC: {summary.result} | {summary.totalSize / (1024f * 1024f):F1} MB | " +
                  $"{summary.totalErrors} lỗi | {summary.totalTime} =====");

        if (summary.result != BuildResult.Succeeded)
        {
            Debug.LogError("Build PC thất bại!");
        }

        if (Application.isBatchMode)
        {
            EditorApplication.Exit(summary.result == BuildResult.Succeeded ? 0 : 1);
        }
    }

    [MenuItem("Tools/Cube Runner/3. Build Android (APK)")]
    public static void BuildAndroid()
    {
        PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android, "com.git.tuanbach");

        string outputDir = "Build/Android";
        Directory.CreateDirectory(outputDir);

        EditorUserBuildSettings.buildAppBundle = false;
        EditorUserBuildSettings.exportAsGoogleAndroidProject = false;

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = Scenes,
            locationPathName = outputDir + "/CubeRunner.apk",
            target = BuildTarget.Android,
            targetGroup = BuildTargetGroup.Android,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;

        Debug.Log($"===== BUILD ANDROID: {summary.result} | {summary.totalSize / (1024f * 1024f):F1} MB | " +
                  $"{summary.totalErrors} lỗi =====");

        if (summary.result != BuildResult.Succeeded)
        {
            Debug.LogError("Build Android thất bại! Kiểm tra đã cài Android Build Support chưa.");
        }

        if (Application.isBatchMode)
        {
            EditorApplication.Exit(summary.result == BuildResult.Succeeded ? 0 : 1);
        }
    }
}
