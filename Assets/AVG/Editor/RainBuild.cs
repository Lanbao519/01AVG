using UnityEditor;
using UnityEditor.Build.Reporting;
using System.IO;

public static class RainBuild
{
    [MenuItem("AVG/Build Rain Station (Windows)")]
    public static void Build()
    {
        // Unity packages every Resources folder, including the unused UTAGE demo fonts.
        const string sample = "Assets/Utage/Sample/Resources";
        const string parked = "Assets/Utage/Sample/RainBuildExcluded";
        if (AssetDatabase.IsValidFolder(parked))
            throw new IOException("Restore " + parked + " to " + sample + " before building.");
        bool exclude = AssetDatabase.IsValidFolder(sample);
        if (exclude) MoveFolder(sample, parked);
        try
        {
            BuildPlayer();
        }
        finally
        {
            if (exclude) MoveFolder(parked, sample);
        }
    }

    static void MoveFolder(string from, string to)
    {
        string error = AssetDatabase.MoveAsset(from, to);
        if (!string.IsNullOrEmpty(error)) throw new IOException(error);
    }

    static void BuildPlayer()
    {
        const string folder = "Builds/RainStation";
        Directory.CreateDirectory(folder);
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { "Assets/AVG/RainStation.unity" },
            locationPathName = folder + "/RainStation.exe",
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        });
        if (report.summary.result != BuildResult.Succeeded)
            throw new System.Exception("Rain Station build failed: " + report.summary.result);
        UnityEngine.Debug.Log("Rain Station build: " + report.summary.totalSize + " bytes");
    }
}
