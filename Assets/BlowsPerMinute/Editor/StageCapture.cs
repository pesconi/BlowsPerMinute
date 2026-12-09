using System;
using System.IO;
using JungleDegree.StudioKit.Toon;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace JungleDegree.BlowsPerMinute.Editor
{
    /// <summary>
    /// Editor stills of the stage as saved (the guard, lights full, HUD on), from the hero's eyes and from the ring camera,
    /// for checking the art between device runs. Not the acceptance: the captures of the fixed moments come from the phone
    /// (<c>-bpmMoment</c>). Batchmode (no -nographics):
    ///   -executeMethod JungleDegree.BlowsPerMinute.Editor.StageCapture.CaptureAndQuit [-bpmCaptureDir C:\temp\lutador\editor]
    /// </summary>
    public static class StageCapture
    {
        public const string DirArgument = "-bpmCaptureDir";
        public const string DefaultDir = @"C:\temp\lutador\editor";
        public const int Width = 1080;
        public const int Height = 2340;

        public static void CaptureAndQuit()
        {
            ProjectSetup.BatchRun("stage capture", () => Capture(OutputDir(Environment.GetCommandLineArgs())));
        }

        /// <summary>The folder after <see cref="DirArgument"/> (an absolute path outside the project), or the default.</summary>
        public static string OutputDir(string[] arguments)
        {
            int at = Array.IndexOf(arguments, DirArgument);
            if (at < 0 || at + 1 >= arguments.Length)
            {
                return DefaultDir;
            }

            string dir = Path.GetFullPath(arguments[at + 1]);
            if (!Path.IsPathRooted(arguments[at + 1]) || dir.StartsWith(SimpleRoot(), StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(DirArgument + " wants an absolute folder outside the project");
            }

            return dir;
        }

        private static string SimpleRoot() => Path.GetFullPath(Path.Combine(Application.dataPath, ".."));

        public static void Capture(string dir)
        {
            Directory.CreateDirectory(dir);
            EditorSceneManager.OpenScene(ProjectSetup.ScenePath, OpenSceneMode.Single);
            var applier = UnityEngine.Object.FindAnyObjectByType<ToonVinylLookApplier>();
            var serialized = new SerializedObject(applier);
            ToonVinylLookApplier.ApplyGlobally((ToonVinylLook)serialized.FindProperty("look").objectReferenceValue,
                (Light)serialized.FindProperty("keyLight").objectReferenceValue);
            var hud = UnityEngine.Object.FindAnyObjectByType<Canvas>();
            foreach (Camera camera in UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                var width = camera.GetComponent<ConstantWidthCamera>();
                camera.fieldOfView = ConstantWidthCamera.VerticalFor(new SerializedObject(width).FindProperty("horizontalFieldOfView").floatValue,
                    (float)Width / Height);
                hud.renderMode = RenderMode.ScreenSpaceCamera;
                hud.worldCamera = camera;
                hud.planeDistance = 0.1f;
                Render(camera, Path.Combine(dir, camera.name.Replace(' ', '_') + ".png"));
            }
        }

        private static void Render(Camera camera, string path)
        {
            var target = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
            camera.targetTexture = target;
            camera.aspect = (float)Width / Height;
            Canvas.ForceUpdateCanvases();
            camera.Render();
            RenderTexture.active = target;
            var image = new Texture2D(Width, Height, TextureFormat.RGB24, false);
            image.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
            image.Apply();
            File.WriteAllBytes(path, image.EncodeToPNG());
            RenderTexture.active = null;
            camera.targetTexture = null;
            UnityEngine.Object.DestroyImmediate(image);
            UnityEngine.Object.DestroyImmediate(target);
            Debug.Log(ProjectSetup.LogPrefix + "capture " + path);
        }
    }
}
