using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace DungeonAdventure.EditorTools
{
    /// <summary>Xuất bản Windows và Android vào thư mục Builds (không đưa lên Git).</summary>
    internal static class GameBuildTool
    {
        [MenuItem("Dungeon Adventure/Build Windows")]
        private static void BuildWindows()
        {
            Build("build-windows", BuildTarget.StandaloneWindows64, BuildTargetGroup.Standalone, "Builds/Windows/DungeonAdventure.exe");
        }

        [MenuItem("Dungeon Adventure/Build Android APK")]
        private static void BuildAndroid()
        {
            EditorUserBuildSettings.buildAppBundle = false;
            Build("build-android", BuildTarget.Android, BuildTargetGroup.Android, "Builds/Android/DungeonAdventure.apk");
        }

        private static void Build(string report, BuildTarget target, BuildTargetGroup group, string path)
        {
            EditorReport.Begin(report);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            BuildReport result = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray(),
                locationPathName = path,
                target = target,
                targetGroup = group,
                options = BuildOptions.None
            });

            BuildSummary summary = result.summary;
            EditorReport.Line(report, $"{summary.result} errors={summary.totalErrors} warnings={summary.totalWarnings} " +
                                      $"size={summary.totalSize / 1048576f:0.0}MB time={summary.totalTime}");
            foreach (BuildStepMessage message in result.steps.SelectMany(step => step.messages).Where(m => m.type == LogType.Error).Take(20))
            {
                EditorReport.Line(report, "ERROR " + message.content);
            }
        }
    }
}
