using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace JungleDegree.BlowsPerMinute.Editor
{
    /// <summary>
    /// Project settings and the empty entry scene, the same platform setup as the studio's other games on the kit:
    /// URP with one renderer, Android ARM64 with IL2CPP, portrait, Input System only, frame timing stats on (the gate
    /// reads them) and the provisional development identity; then the Android pieces the ads SDK of the kit needs to
    /// build (<see cref="AndroidSetup.Configure"/>). The entry scene is the stage (<see cref="StageBuilder"/>, L.2), rebuilt
    /// from the game's data on every run.
    /// Batchmode (Editor closed), from the repository root:
    ///   -buildTarget Android -executeMethod JungleDegree.BlowsPerMinute.Editor.ProjectSetup.ConfigureAndQuit
    /// Exit code 0 on PASS, 1 on FAIL. Running it again changes nothing.
    /// </summary>
    public static class ProjectSetup
    {
        public const string ScenePath = "Assets/BlowsPerMinute/Scenes/Main.unity";
        public const string SettingsFolder = "Assets/BlowsPerMinute/Settings";
        public const string PipelinePath = SettingsFolder + "/BlowsPerMinuteURP.asset";
        public const string RendererPath = SettingsFolder + "/BlowsPerMinuteURP_Renderer.asset";
        public const int MinAndroidSdk = 26;
        public const int InputSystemOnly = 1;

        internal const string LogPrefix = "[BlowsPerMinute] ";

        [MenuItem("Tools/BlowsPerMinute/Configure Project")]
        public static void ConfigureMenu()
        {
            StageHud.WithTextMeshPro(Configure, problem => Debug.LogError(LogPrefix + problem));
        }

        /// <summary>Everything; TextMesh Pro's essential resources must already be in the project.</summary>
        public static void Configure()
        {
            ConfigurePipeline();
            ConfigurePlayer();
            EnsureEntryScene();
            AssetDatabase.SaveAssets();
            StageBuilder.Build();
            AssetDatabase.SaveAssets();
            AndroidSetup.Configure();
            AssetDatabase.SaveAssets();
        }

        public static void ConfigureAndQuit()
        {
            StageHud.WithTextMeshPro(() => BatchRun("configure", Configure), problem =>
            {
                Debug.LogError(LogPrefix + problem);
                Debug.LogError(LogPrefix + "FAIL configure");
                EditorApplication.Exit(1);
            });
        }

        /// <summary>Runs one batchmode step: PASS and exit code 0, or the exception, FAIL and exit code 1.</summary>
        internal static void BatchRun(string step, Action action)
        {
            try
            {
                action();
                Debug.Log(LogPrefix + "PASS " + step);
                EditorApplication.Exit(0);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                Debug.LogError(LogPrefix + "FAIL " + step);
                EditorApplication.Exit(1);
            }
        }

        // URP like the kit's other consumers: one renderer, used by every quality level.
        private static void ConfigurePipeline()
        {
            EnsureFolder(SettingsFolder);
            var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelinePath);
            if (pipeline == null)
            {
                var rendererData = ScriptableObject.CreateInstance<UniversalRendererData>();
                AssetDatabase.CreateAsset(rendererData, RendererPath);
                pipeline = UniversalRenderPipelineAsset.Create(rendererData);
                AssetDatabase.CreateAsset(pipeline, PipelinePath);
            }

            // The stage (L.2): no MSAA (on the gate phone it cost ~6.5 ms of GPU and ~95 MB; the thick ink outlines hide
            // the steps at native resolution), no HDR, no shadows (the vinyl look draws its own). Decision T9.
            pipeline.msaaSampleCount = 1;
            pipeline.supportsHDR = false;
            pipeline.renderScale = 1f;
            pipeline.shadowDistance = 0f;
            EditorUtility.SetDirty(pipeline);
            GraphicsSettings.defaultRenderPipeline = pipeline;
            int currentQuality = QualitySettings.GetQualityLevel();
            for (int i = 0; i < QualitySettings.names.Length; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                QualitySettings.renderPipeline = pipeline;
            }

            QualitySettings.SetQualityLevel(currentQuality, false);
        }

        private static void ConfigurePlayer()
        {
            PlayerSettings.companyName = GameIdentity.CompanyName;
            PlayerSettings.productName = GameIdentity.ProductName;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, GameIdentity.ApplicationId);
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = (AndroidSdkVersions)MinAndroidSdk;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.enableFrameTimingStats = true;
            // Linear: the kit's vinyl turns its sRGB vertex colours to linear and URP encodes the result once (in Gamma the
            // colours came out washed, decision T7).
            PlayerSettings.colorSpace = ColorSpace.Linear;
            SetPlayerSetting("activeInputHandler", InputSystemOnly);
        }

        // The entry scene's file and the build list; StageBuilder (L.2) fills it.
        private static void EnsureEntryScene()
        {
            if (!File.Exists(ScenePath))
            {
                EnsureFolder(Path.GetDirectoryName(ScenePath).Replace('\\', '/'));
                var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
                EditorSceneManager.SaveScene(scene, ScenePath);
            }

            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        }

        private static void SetPlayerSetting(string property, int value)
        {
            UnityEngine.Object[] playerSettings = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
            var serialized = new SerializedObject(playerSettings[0]);
            SerializedProperty found = serialized.FindProperty(property)
                ?? throw new InvalidOperationException("Player setting not found: " + property);
            found.intValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        internal static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }
    }
}
