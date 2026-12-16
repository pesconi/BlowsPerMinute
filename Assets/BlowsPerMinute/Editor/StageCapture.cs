using System;
using System.IO;
using JungleDegree.StudioKit.Toon;
using JungleDegree.StudioKit.UI;
using UnityEngine.UI;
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

        /// <summary>
        /// Stills of the menu (open and locked), the pause and its confirmation, the settings, the shop and the result page on the four formats of <see cref="ScreenFit"/>
        /// (the canvas laid flat in front of an orthographic camera), for checking the screens against the art standard:
        ///   -executeMethod JungleDegree.BlowsPerMinute.Editor.StageCapture.CapturePagesAndQuit [-bpmCaptureDir C:\temp\lutador\telas]
        /// </summary>
        public static void CapturePagesAndQuit()
        {
            ProjectSetup.BatchRun("page capture", () => CapturePages(OutputDir(Environment.GetCommandLineArgs())));
        }

        public static void CapturePages(string dir)
        {
            Directory.CreateDirectory(dir);
            EditorSceneManager.OpenScene(ProjectSetup.ScenePath, OpenSceneMode.Single);
            var menu = UnityEngine.Object.FindAnyObjectByType<MenuScreen>(FindObjectsInactive.Include);
            Canvas canvas = menu.GetComponentInParent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            var scaler = canvas.GetComponent<CanvasScaler>();
            if (scaler != null)
            {
                scaler.enabled = false;
            }

            var pause = UnityEngine.Object.FindAnyObjectByType<PauseScreen>(FindObjectsInactive.Include);
            var pages = new (string name, Component owner, Action before)[]
            {
                ("menu", menu, () => menu.ShowOpponent("CAPANGA 2", true)),
                ("menu_trancado", menu, () => menu.ShowOpponent("REBITE 5", false)),
                ("pausa", pause, () => pause.Show(false)),
                ("pausa_sair", pause, () => pause.Show(true)),
                ("ajustes", UnityEngine.Object.FindAnyObjectByType<SettingsScreen>(FindObjectsInactive.Include), null),
                ("loja", UnityEngine.Object.FindAnyObjectByType<ShopScreen>(FindObjectsInactive.Include), null),
                ("resultado", UnityEngine.Object.FindAnyObjectByType<ResultScreen>(FindObjectsInactive.Include), null),
            };
            // The screens fill themselves when shown in play; here Awake and Show are called by hand, as the director does.
            foreach ((string _, Component owner, Action _) in pages)
            {
                owner.GetType().GetMethod("Awake", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                    ?.Invoke(owner, null);
            }

            var profile = new PlayerProfile();
            menu.Show(profile.Coins, UnityEngine.Object.FindAnyObjectByType<ShopScreen>(FindObjectsInactive.Include).HatPortrait(0));
            UnityEngine.Object.FindAnyObjectByType<SettingsScreen>(FindObjectsInactive.Include).Show(true, false, true, true);
            UnityEngine.Object.FindAnyObjectByType<ShopScreen>(FindObjectsInactive.Include).Show(profile);
            foreach ((string _, Component owner, Action _) in pages)
            {
                ((GameObject)new SerializedObject(owner).FindProperty("page").objectReferenceValue).SetActive(false);
            }

            var cameraObject = new GameObject("Page Camera");
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.16f, 0.13f, 0.12f);
            camera.cullingMask = ~0;
            var rect = (RectTransform)canvas.transform;
            rect.position = new Vector3(0f, 5000f, 0f);
            rect.localScale = Vector3.one * 0.001f;
            canvas.worldCamera = camera;
            foreach ((string name, Component owner, Action before) in pages)
            {
                before?.Invoke();
                var page = (GameObject)new SerializedObject(owner).FindProperty("page").objectReferenceValue;
                for (int shape = 0; shape < ScreenFit.Heights.Length; shape++)
                {
                    int height = ScreenFit.Heights[shape];
                    rect.sizeDelta = new Vector2(ScreenFit.Width, height);
                    camera.orthographicSize = height * 0.0005f;
                    camera.transform.SetPositionAndRotation(new Vector3(0f, 5000f, -2f), Quaternion.identity);
                    page.SetActive(true);
                    RenderSized(camera, Path.Combine(dir, name + "_" + ScreenFit.ShapeNames[shape].Replace(':', 'x') + ".png"),
                        ScreenFit.Width, height);
                    page.SetActive(false);
                }
            }
        }

        private static void RenderSized(Camera camera, string path, int width, int height)
        {
            var target = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
            camera.targetTexture = target;
            camera.aspect = (float)width / height;
            Canvas.ForceUpdateCanvases();
            camera.Render();
            RenderTexture.active = target;
            var image = new Texture2D(width, height, TextureFormat.RGB24, false);
            image.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            image.Apply();
            File.WriteAllBytes(path, image.EncodeToPNG());
            RenderTexture.active = null;
            camera.targetTexture = null;
            UnityEngine.Object.DestroyImmediate(image);
            UnityEngine.Object.DestroyImmediate(target);
            Debug.Log(ProjectSetup.LogPrefix + "capture " + path);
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
