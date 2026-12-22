using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace StudentMaker.Editor
{
    public static class WindowsDelivery
    {
        public static void Build()
        {
            PixelFontBuilder.Build();
            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            var report = BuildPipeline.BuildPlayer(scenes, "Builds/Windows_Delivery_20261216/StudentMaker.exe",
                BuildTarget.StandaloneWindows64, BuildOptions.None);
            var summary = report.summary;
            Debug.Log($"[Delivery] {summary.result} errors={summary.totalErrors} warnings={summary.totalWarnings}");
            if (summary.result != BuildResult.Succeeded) throw new Exception("Windows build failed");
        }
    }
}
