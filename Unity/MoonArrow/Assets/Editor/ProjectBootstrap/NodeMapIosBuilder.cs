using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace MoonArrow.EditorBootstrap
{
    public static class NodeMapIosBuilder
    {
        private const string ScenePath = "Assets/Scenes/World_Rift_W1.unity";
        private const string IosBuildOutputPath = "/tmp/moonarrow-node-map-ios";

        public static void BuildIosSimulator()
        {
            PlayerSettings.iOS.sdkVersion = iOSSdkVersion.SimulatorSDK;
            PlayerSettings.iOS.appleEnableAutomaticSigning = false;
            if (Directory.Exists(IosBuildOutputPath))
            {
                Directory.Delete(IosBuildOutputPath, true);
            }

            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = IosBuildOutputPath,
                target = BuildTarget.iOS,
                options = BuildOptions.Development
            };

            var report = BuildPipeline.BuildPlayer(options);
            Debug.Log($"[NodeMapIosBuilder] iOS build {report.summary.result}, errors {report.summary.totalErrors}");
            EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 1);
        }
    }
}
