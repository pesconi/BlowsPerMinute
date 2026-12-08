using System.Text.RegularExpressions;
using JungleDegree.BlowsPerMinute.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine.Rendering;

namespace JungleDegree.BlowsPerMinute.Tests
{
    /// <summary>The project stays as <see cref="ProjectSetup"/> leaves it, and the identity stays a development one.</summary>
    public sealed class ProjectSettingsTests
    {
        [Test]
        public void IdentityIsTheProvisionalDevelopmentOne()
        {
            Assert.That(GameIdentity.ApplicationId, Does.Match(@"^com\.jungledegree\.[a-z]+\.dev$"),
                "the definitive application ID is the user's decision; until then it ends in .dev");
            Assert.That(PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android), Is.EqualTo(GameIdentity.ApplicationId));
            Assert.That(PlayerSettings.productName, Is.EqualTo(GameIdentity.ProductName));
        }

        [Test]
        public void AndroidPortraitArm64WithIl2Cpp()
        {
            Assert.That(PlayerSettings.defaultInterfaceOrientation, Is.EqualTo(UIOrientation.Portrait));
            Assert.That(PlayerSettings.GetScriptingBackend(NamedBuildTarget.Android), Is.EqualTo(ScriptingImplementation.IL2CPP));
            Assert.That(PlayerSettings.Android.targetArchitectures, Is.EqualTo(AndroidArchitecture.ARM64));
            Assert.That((int)PlayerSettings.Android.minSdkVersion, Is.EqualTo(ProjectSetup.MinAndroidSdk));
            Assert.That(PlayerSettings.enableFrameTimingStats, Is.True, "the device gate reads the frame timing stats");
        }

        [Test]
        public void UrpAndTheEntrySceneAreSet()
        {
            Assert.That(GraphicsSettings.defaultRenderPipeline, Is.Not.Null);
            Assert.That(AssetDatabase.GetAssetPath(GraphicsSettings.defaultRenderPipeline), Is.EqualTo(ProjectSetup.PipelinePath));
            Assert.That(EditorBuildSettings.scenes, Has.Length.EqualTo(1));
            Assert.That(EditorBuildSettings.scenes[0].path, Is.EqualTo(ProjectSetup.ScenePath));
        }

        [Test]
        public void ApkPathMustBeAbsoluteAndOutsideTheProject()
        {
            Assert.That(AndroidSetup.ReadApkPath(new string[0]), Is.EqualTo(AndroidSetup.DefaultApkPath));
            Assert.Throws<System.ArgumentException>(() => AndroidSetup.ReadApkPath(new[] { AndroidSetup.ApkArgument, "game.apk" }));
            Assert.Throws<System.ArgumentException>(() =>
                AndroidSetup.ReadApkPath(new[] { AndroidSetup.ApkArgument, System.IO.Path.GetFullPath("Build/game.apk") }));
            Assert.Throws<System.ArgumentException>(() =>
                AndroidSetup.ReadApkPath(new[] { AndroidSetup.ApkArgument, @"C:\temp\lutador\game.txt" }));
            Assert.That(Regex.IsMatch(AndroidSetup.SampleAndroidAppId, @"^ca-app-pub-3940256099942544~"), Is.True,
                "only Google's public sample App ID may be in the project");
        }
    }
}
