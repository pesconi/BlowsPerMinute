using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using JungleDegree.StudioKit.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.BlowsPerMinute.Editor
{
    /// <summary>
    /// Pictures of a fight as it runs (play mode, the real director and its autoplay), one every half beat (or <see cref="EveryArgument"/>), so
    /// the movement and the turns between the phases can be looked at frame by frame; and, a beat into every phase, the same
    /// instant on the four formats of <see cref="ScreenFit"/>. With -bpmMoment (<see cref="StageMoment"/>) the fight freezes there
    /// and only that instant is taken, on the four formats. Batchmode (no -nographics, no -quit):
    ///   -executeMethod JungleDegree.BlowsPerMinute.Editor.FightCapture.CaptureAndQuit -bpmAutoplay [-bpmOpponent Rei]
    ///   [-bpmCaptureFrom 50] [-bpmCaptureTo 120] [-bpmCaptureEvery 0.5] [-bpmCaptureDir C:\temp\lutador\telas]
    /// </summary>
    [InitializeOnLoad]
    public static class FightCapture
    {
        public const string FromArgument = "-bpmCaptureFrom";
        public const string ToArgument = "-bpmCaptureTo";

        public const string EveryArgument = "-bpmCaptureEvery";

        private const double PhaseShotAfter = 1.2d;
        private const double LongestRunSeconds = 420d;
        private const int StripWidth = 360;
        private const int StripHeight = 780;
        private const float HudScale = 0.001f;
        private const string RunningKey = "BlowsPerMinute.FightCapture";

        private static readonly List<(string name, int width, int height, byte[] pixels)> shots = new List<(string, int, int, byte[])>();

        private static readonly Vector3 HudPlace = new Vector3(0f, 5000f, 0f);

        private static FightDirector director;
        private static StageBeat stage;
        private static Camera eye;
        private static Camera hudEye;
        private static RectTransform hud;
        private static RawImage fightPicture;
        private static ConstantWidthCamera eyeFrame;
        private static double started;
        private static double every;
        private static double next;
        private static double last;
        private static FightPhase phase;
        private static double phaseShotAt;

        // Entering play mode reloads the scripts: the capture is taken up again from here.
        static FightCapture()
        {
            if (SessionState.GetBool(RunningKey, false))
            {
                EditorApplication.update += Tick;
            }
        }

        public static void CaptureAndQuit()
        {
            EditorSceneManager.OpenScene(ProjectSetup.ScenePath, OpenSceneMode.Single);
            SessionState.SetBool(RunningKey, true);
            EditorApplication.EnterPlaymode();
        }

        private static void Tick()
        {
            if (!EditorApplication.isPlaying)
            {
                return;
            }

            try
            {
                if (director == null)
                {
                    Begin();
                }

                if (Follow())
                {
                    return;
                }

                Save(StageCapture.OutputDir(Environment.GetCommandLineArgs()));
                Finish(0, "PASS fight capture");
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                Finish(1, "FAIL fight capture");
            }
        }

        private static void Begin()
        {
            director = UnityEngine.Object.FindAnyObjectByType<FightDirector>();
            stage = UnityEngine.Object.FindAnyObjectByType<StageBeat>();
            eye = (Camera)new SerializedObject(director).FindProperty("eyeCamera").objectReferenceValue;
            eyeFrame = eye.GetComponent<ConstantWidthCamera>();
            SetUpHud(UnityEngine.Object.FindAnyObjectByType<FightHud>().GetComponentInParent<Canvas>().rootCanvas);
            every = Math.Max(0.05d, BeatArgument(EveryArgument, 0.5d));
            started = EditorApplication.timeSinceStartup;
            next = BeatArgument(FromArgument, 0d);
            last = BeatArgument(ToArgument, 1000d);
            phaseShotAt = double.PositiveInfinity;
        }

        // The HUD stands far above the ring, flat before a camera of its own, with the fight's picture as its backdrop: drawn
        // right before the fight's eye it would be so small that its texts come out empty.
        private static void SetUpHud(Canvas canvas)
        {
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.GetComponent<CanvasScaler>().enabled = false;
            hud = (RectTransform)canvas.transform;
            hud.SetPositionAndRotation(HudPlace, Quaternion.identity);
            hud.localScale = Vector3.one * HudScale;

            fightPicture = new GameObject("Fight Picture").AddComponent<RawImage>();
            fightPicture.raycastTarget = false;
            RectTransform backdrop = fightPicture.rectTransform;
            backdrop.SetParent(hud, false);
            backdrop.SetAsFirstSibling();
            backdrop.anchorMin = Vector2.zero;
            backdrop.anchorMax = Vector2.one;
            backdrop.offsetMin = backdrop.offsetMax = Vector2.zero;

            hudEye = new GameObject("HUD Camera").AddComponent<Camera>();
            hudEye.enabled = false;
            hudEye.orthographic = true;
            hudEye.clearFlags = CameraClearFlags.SolidColor;
            hudEye.farClipPlane = 5f;
            hudEye.transform.position = HudPlace + Vector3.back * 2f;
            canvas.worldCamera = hudEye;
        }

        // False once the last beat asked, or the end of the fight, has been taken.
        private static bool Follow()
        {
            if (EditorApplication.timeSinceStartup - started > LongestRunSeconds)
            {
                throw new TimeoutException("the fight did not get to beat " + last + ": it stands on " + stage.Beat);
            }

            FightReferee referee = director.Referee;
            if (referee == null || stage.Beat < 0d)
            {
                return true;
            }

            SongDefinition song = stage.Song;
            double at = stage.Beat + stage.PicturePass * (double)(song.PassBeats - song.LoopStartBeat);
            if (referee.Flow.Phase != phase)
            {
                phase = referee.Flow.Phase;
                phaseShotAt = at + PhaseShotAfter;
            }

            if (stage.IsFrozen)
            {
                TakeFormats(at);
                return false;
            }

            if (at >= phaseShotAt && at >= next - every)
            {
                phaseShotAt = double.PositiveInfinity;
                TakeFormats(at);
            }

            if (at >= next)
            {
                next = Math.Floor(at / every) * every + every;
                Take("seq_" + Name(at), StripWidth, StripHeight);
            }

            return at < last && !referee.Score.IsOver;
        }

        private static void TakeFormats(double at)
        {
            for (int shape = 0; shape < ScreenFit.Heights.Length; shape++)
            {
                Take($"{Name(at)}_{ScreenFit.ShapeNames[shape].Replace(':', 'x')}", ScreenFit.Width, ScreenFit.Heights[shape]);
            }
        }

        private static string Name(double at) => "luta_" + at.ToString("000.00", CultureInfo.InvariantCulture) + "_" + phase;

        // The picture is only read here; the files are written when the fight is over, so the song is not held up.
        private static void Take(string name, int width, int height)
        {
            RenderTexture fight = RenderTexture.GetTemporary(width, height, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default, 4);
            RenderTexture target = RenderTexture.GetTemporary(width, height, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default, 4);
            float field = eye.fieldOfView;
            Quaternion turn = eye.transform.localRotation;
            eye.targetTexture = fight;
            eye.aspect = hudEye.aspect = (float)width / height;
            eyeFrame.Frame(eye, Quaternion.identity, eye.aspect);
            eye.Render();

            hud.sizeDelta = new Vector2(ScreenFit.Width, ScreenFit.Width / eye.aspect);
            hudEye.orthographicSize = hud.sizeDelta.y * HudScale * 0.5f;
            hudEye.targetTexture = target;
            fightPicture.texture = fight;
            Canvas.ForceUpdateCanvases();
            hudEye.Render();
            RenderTexture.active = target;
            var image = new Texture2D(width, height, TextureFormat.RGB24, false);
            image.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            shots.Add((name, width, height, image.GetRawTextureData()));
            RenderTexture.active = null;
            eye.targetTexture = hudEye.targetTexture = null;
            eye.ResetAspect();
            eye.fieldOfView = field;
            eye.transform.localRotation = turn;
            UnityEngine.Object.DestroyImmediate(image);
            fightPicture.texture = null;
            RenderTexture.ReleaseTemporary(fight);
            RenderTexture.ReleaseTemporary(target);
        }

        private static void Save(string dir)
        {
            Directory.CreateDirectory(dir);
            foreach ((string name, int width, int height, byte[] pixels) in shots)
            {
                var image = new Texture2D(width, height, TextureFormat.RGB24, false);
                image.LoadRawTextureData(pixels);
                File.WriteAllBytes(Path.Combine(dir, name + ".png"), image.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(image);
            }

            Debug.Log(ProjectSetup.LogPrefix + shots.Count + " pictures in " + dir);
        }

        private static void Finish(int code, string outcome)
        {
            SessionState.EraseBool(RunningKey);
            EditorApplication.update -= Tick;
            Debug.Log(ProjectSetup.LogPrefix + outcome);
            EditorApplication.Exit(code);
        }

        private static double BeatArgument(string name, double otherwise)
        {
            string[] arguments = Environment.GetCommandLineArgs();
            int at = Array.IndexOf(arguments, name);
            return at >= 0 && at + 1 < arguments.Length
                && double.TryParse(arguments[at + 1], NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out double beat) ? beat : otherwise;
        }
    }
}
