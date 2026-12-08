using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace JungleDegree.BlowsPerMinute.Editor
{
    /// <summary>
    /// What an Android build of the game needs, and the development APK. The kit depends on the Google Mobile Ads SDK,
    /// whose build step refuses an empty App ID: the settings hold Google's public sample App ID (no account, no real
    /// id; the production ids are the user's, at the ads delivery L.7). The Editor's Gradle templates are copied once
    /// into the project and the External Dependency Manager writes the SDK's libraries into them.
    /// Development APK, batchmode (Editor closed), after the configuration:
    ///   -buildTarget Android -executeMethod JungleDegree.BlowsPerMinute.Editor.AndroidSetup.BuildDevelopmentApkAndQuit
    ///   [-bpmApk C:\temp\lutador\BlowsPerMinuteDev.apk]
    /// </summary>
    public static class AndroidSetup
    {
        /// <summary>Google's public sample AdMob App ID for Android (developers.google.com/admob/android/test-ads).</summary>
        public const string SampleAndroidAppId = "ca-app-pub-3940256099942544~3347511713";

        public const string AdsSettingsPath = "Assets/GoogleMobileAds/Resources/GoogleMobileAdsSettings.asset";
        public const string TemplatesFolder = "Assets/Plugins/Android";
        public static readonly string[] Templates = { "mainTemplate.gradle", "settingsTemplate.gradle", "gradleTemplate.properties" };

        public const string ApkArgument = "-bpmApk";
        public const string DefaultApkPath = @"C:\temp\lutador\BlowsPerMinuteDev.apk";

        /// <summary>Ads settings, Gradle templates and the dependency resolution; running it again changes nothing.</summary>
        public static void Configure()
        {
            EnsureAdsSettings();
            EnsureGradleTemplates();
            ResolveDependencies();
        }

        public static void BuildDevelopmentApkAndQuit()
        {
            ProjectSetup.BatchRun("android build", () => BuildDevelopmentApk(Environment.GetCommandLineArgs()));
        }

        /// <summary>The development APK of the entry scene, written outside the project.</summary>
        public static string BuildDevelopmentApk(string[] arguments)
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            {
                throw new InvalidOperationException("run with -buildTarget Android");
            }

            if (!PlayerSettings.enableFrameTimingStats)
            {
                throw new InvalidOperationException("frame timing stats are off: run the configuration first");
            }

            string output = ReadApkPath(arguments);
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ProjectSetup.ScenePath },
                locationPathName = output,
                target = BuildTarget.Android,
                options = BuildOptions.Development,
            });
            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new InvalidOperationException("Android build " + report.summary.result);
            }

            Debug.Log($"{ProjectSetup.LogPrefix}Android development build: {output} ({report.summary.totalSize} bytes)");
            return output;
        }

        /// <summary>The APK path after <see cref="ApkArgument"/>: absolute, ending in .apk, outside the project.</summary>
        public static string ReadApkPath(string[] arguments)
        {
            string path = DefaultApkPath;
            for (int i = 0; i < arguments.Length - 1; i++)
            {
                if (arguments[i] == ApkArgument)
                {
                    path = arguments[i + 1];
                }
            }

            if (!Path.IsPathRooted(path))
            {
                throw new ArgumentException(ApkArgument + " must be an absolute path: " + path);
            }

            string full = Path.GetFullPath(path);
            string project = Path.GetFullPath(Directory.GetCurrentDirectory()).TrimEnd(Path.DirectorySeparatorChar)
                + Path.DirectorySeparatorChar;
            if (!full.EndsWith(".apk", StringComparison.OrdinalIgnoreCase)
                || full.StartsWith(project, StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(ApkArgument + " must be an .apk path outside the project: " + path);
            }

            return full;
        }

        /// <summary>The ads SDK's settings asset (its type is internal to the SDK), holding the sample App ID.</summary>
        private static void EnsureAdsSettings()
        {
            Type type = Type.GetType("GoogleMobileAds.Editor.GoogleMobileAdsSettings, GoogleMobileAds.Editor")
                ?? throw new InvalidOperationException("the Google Mobile Ads SDK (com.google.ads.mobile) is missing");
            var settings = AssetDatabase.LoadAssetAtPath<ScriptableObject>(AdsSettingsPath);
            if (settings == null)
            {
                ProjectSetup.EnsureFolder(Path.GetDirectoryName(AdsSettingsPath).Replace('\\', '/'));
                settings = ScriptableObject.CreateInstance(type);
                AssetDatabase.CreateAsset(settings, AdsSettingsPath);
            }

            var serialized = new SerializedObject(settings);
            SerializedProperty appId = serialized.FindProperty("adMobAndroidAppId")
                ?? throw new InvalidOperationException("the ads settings have no Android App ID field");
            if (appId.stringValue != SampleAndroidAppId)
            {
                appId.stringValue = SampleAndroidAppId;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(settings);
            }
        }

        private static void EnsureGradleTemplates()
        {
            string source = Path.Combine(EditorApplication.applicationContentsPath, "PlaybackEngines", "AndroidPlayer", "Tools",
                "GradleTemplates");
            ProjectSetup.EnsureFolder(TemplatesFolder);
            foreach (string template in Templates)
            {
                string target = TemplatesFolder + "/" + template;
                if (!File.Exists(target))
                {
                    File.Copy(Path.Combine(source, template), target);
                    AssetDatabase.ImportAsset(target);
                }
            }
        }

        private static void ResolveDependencies()
        {
            Type resolver = Type.GetType("GooglePlayServices.PlayServicesResolver, Google.JarResolver")
                ?? throw new InvalidOperationException("the External Dependency Manager is missing");
            MethodInfo resolve = resolver.GetMethod("ResolveSync", BindingFlags.Public | BindingFlags.Static, null,
                new[] { typeof(bool) }, null)
                ?? throw new InvalidOperationException("the resolver has no ResolveSync(bool)");
            if (!(bool)resolve.Invoke(null, new object[] { true }))
            {
                throw new InvalidOperationException("the Android dependency resolution failed");
            }
        }
    }
}
