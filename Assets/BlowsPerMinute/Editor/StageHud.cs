using System;
using System.IO;
using JungleDegree.StudioCast;
using JungleDegree.StudioCast.Editor;
using JungleDegree.StudioKit.Editor;
using JungleDegree.StudioKit.UI;
using TMPro;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.BlowsPerMinute.Editor
{
    /// <summary>
    /// The fight's HUD, still (L.2): the hero's plate on the left (the cast's face in a round portrait, the name and four
    /// hearts), the opponent's on the right (name, life and stamina bars) and the round under them, in the approved font
    /// (Lilita One, decision D2) through the kit's UI builder. Nothing on it moves yet (the playable slice, L.3, drives it).
    /// </summary>
    public static class StageHud
    {
        public const string FontFolder = "Assets/BlowsPerMinute/Fonts";
        public const string FontPath = FontFolder + "/LilitaOne-Regular.ttf";
        public const string SdfPath = FontFolder + "/LilitaOne SDF.asset";
        public const string OnColorPath = FontFolder + "/LilitaOne OnColor.mat";
        public const string OnCardPath = FontFolder + "/LilitaOne OnCard.mat";
        public const string CirclePath = "Assets/BlowsPerMinute/UI/Circle.png";
        public const string HeroName = "BIBOPZI";
        public const int HeroHearts = 4;

        private const string TmpSettings = "Assets/TextMesh Pro/Resources/TMP Settings.asset";

        public static readonly Color HeroPaint = new Color32(0x1E, 0x9E, 0x8C, 0xFF);

        public static bool HasTextMeshPro => File.Exists(TmpSettings);

        /// <summary>
        /// Runs <paramref name="then"/> once TextMeshPro's essential resources (its settings and default shaders) are in the
        /// project: at once when they are, otherwise after importing them from the ugui package (the import finishes on a
        /// later editor update, so batchmode must not quit before <paramref name="then"/> runs).
        /// </summary>
        public static void WithTextMeshPro(Action then, Action<string> failed)
        {
            if (HasTextMeshPro)
            {
                then();
                return;
            }

            UnityEditor.PackageManager.PackageInfo ugui = UnityEditor.PackageManager.PackageInfo.FindForPackageName("com.unity.ugui");
            if (ugui == null)
            {
                failed("com.unity.ugui is not installed");
                return;
            }

            string package = Path.Combine(ugui.resolvedPath, "Package Resources", "TMP Essential Resources.unitypackage");
            AssetDatabase.ImportPackageCallback done = null;
            AssetDatabase.ImportPackageFailedCallback error = null;
            done = name =>
            {
                AssetDatabase.importPackageCompleted -= done;
                AssetDatabase.importPackageFailed -= error;
                AssetDatabase.Refresh();
                if (HasTextMeshPro)
                {
                    then();
                }
                else
                {
                    failed("TextMesh Pro's essential resources did not import");
                }
            };
            error = (name, message) =>
            {
                AssetDatabase.importPackageCompleted -= done;
                AssetDatabase.importPackageFailed -= error;
                failed("TextMesh Pro's essential resources: " + message);
            };
            AssetDatabase.importPackageCompleted += done;
            AssetDatabase.importPackageFailed += error;
            AssetDatabase.ImportPackage(package, false);
        }

        public static UiBuilder.Skin Skin()
        {
            var ttf = AssetDatabase.LoadAssetAtPath<Font>(FontPath) ?? throw new InvalidOperationException("missing " + FontPath);
            TMP_FontAsset sdf = SdfFontFactory.EnsureStatic(ttf, SdfPath, SdfFontFactory.Ascii + SdfFontFactory.PortugueseAccents);
            var colors = UiRoleColors.Studio;
            return new UiBuilder.Skin
            {
                Colors = colors,
                Pill = Circle(),
                Font = sdf,
                TextOnColor = SdfFontFactory.WritePreset(OnColorPath, sdf, Color.white, StageArt.Ink, 0.22f),
                TextOnCard = SdfFontFactory.WritePreset(OnCardPath, sdf, Color.white, StageArt.Ink, 0f),
            };
        }

        /// <summary>A 64 px antialiased disc, sliced by its 32 px half (the kit's pill sprite), written once.</summary>
        private static Sprite Circle()
        {
            if (!File.Exists(CirclePath))
            {
                ProjectSetup.EnsureFolder(Path.GetDirectoryName(CirclePath).Replace('\\', '/'));
                var texture = new Texture2D(64, 64, TextureFormat.RGBA32, false);
                var pixels = new Color32[64 * 64];
                for (int y = 0; y < 64; y++)
                {
                    for (int x = 0; x < 64; x++)
                    {
                        float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(32f, 32f));
                        pixels[y * 64 + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(255f * Mathf.Clamp01(32f - d)));
                    }
                }

                texture.SetPixels32(pixels);
                File.WriteAllBytes(CirclePath, texture.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(texture);
                AssetDatabase.ImportAsset(CirclePath);
            }

            var importer = (TextureImporter)AssetImporter.GetAtPath(CirclePath);
            if (importer.textureType != TextureImporterType.Sprite || importer.spriteBorder != Vector4.one * 32f)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spriteBorder = Vector4.one * 32f;
                importer.spritePixelsPerUnit = 100f;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                var settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                settings.spriteMeshType = SpriteMeshType.FullRect;
                importer.SetTextureSettings(settings);
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(CirclePath);
        }

        /// <summary>Builds the HUD canvas in the open scene.</summary>
        public static Canvas Build(UiBuilder.Skin skin)
        {
            var builder = new UiBuilder(skin);
            UiRoleColors colors = builder.Colors;
            var canvasObject = new GameObject("HUD", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.pixelPerfect = false;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(ScreenFit.Width, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0f;

            RectTransform safe = UiBuilder.Stretch("Safe", canvasObject.transform);
            safe.gameObject.AddComponent<SafeAreaFitter>();

            const float plateWidth = 440f;
            const float plateHeight = 150f;
            const float top = 28f;
            float side = ScreenFit.SideMargin + plateWidth / 2f;
            float plateY = -(top + plateHeight / 2f);

            // The hero: portrait, name, hearts.
            Image heroPlate = builder.Plate("Hero", safe, new Vector2(0f, 1f), new Vector2(side, plateY),
                new Vector2(plateWidth, plateHeight), 0.62f);
            ClayUi.AddInkLine(heroPlate, StageArt.Ink, 3f);
            Image portrait = UiBuilder.Image("Portrait", heroPlate.transform, skin.Pill, new Vector2(0f, 0.5f), new Vector2(78f, 0f),
                new Vector2(124f, 124f), HeroPaint);
            ClayUi.AddInkLine(portrait, StageArt.Ink, 4f);
            Face(portrait.rectTransform);
            TextMeshProUGUI heroName = builder.Caption("Name", heroPlate.transform, new Vector2(0f, 0.5f), new Vector2(276f, 30f),
                new Vector2(250f, 56f), 48f, Color.white, false);
            heroName.text = HeroName;
            heroName.alignment = TextAlignmentOptions.Left;
            for (int i = 0; i < HeroHearts; i++)
            {
                Image heart = UiBuilder.Image("Heart " + (i + 1), heroPlate.transform, skin.Pill, new Vector2(0f, 0.5f),
                    new Vector2(172f + i * 52f, -34f), new Vector2(40f, 40f), colors.Danger);
                ClayUi.AddInkLine(heart, StageArt.Ink, 3f);
            }

            // The opponent: name, life, stamina.
            Image foePlate = builder.Plate("Opponent", safe, new Vector2(1f, 1f), new Vector2(-side, plateY),
                new Vector2(plateWidth, plateHeight), 0.62f);
            ClayUi.AddInkLine(foePlate, StageArt.Ink, 3f);
            TextMeshProUGUI foeName = builder.Caption("Name", foePlate.transform, new Vector2(1f, 0.5f), new Vector2(-150f, 36f),
                new Vector2(260f, 56f), 48f, Color.white, false);
            foeName.text = StageArt.OpponentName;
            foeName.alignment = TextAlignmentOptions.Right;
            Bar(builder, skin, foePlate.transform, "Life", new Vector2(-206f, -16f), new Vector2(370f, 30f), colors.Danger);
            Bar(builder, skin, foePlate.transform, "Stamina", new Vector2(-206f, -54f), new Vector2(370f, 20f), colors.Reward);

            // The round.
            Image roundPlate = builder.Plate("Round", safe, new Vector2(0.5f, 1f), new Vector2(0f, -(top + plateHeight + 46f)),
                new Vector2(250f, 64f), 0.62f);
            ClayUi.AddInkLine(roundPlate, StageArt.Ink, 3f);
            TextMeshProUGUI round = builder.Caption("Text", roundPlate.transform, new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(230f, 56f), 40f, colors.Reward, false);
            round.text = "ROUND 1";
            return canvas;
        }

        // A bar: the ink track and a full fill inside it (the slice moves the fill).
        private static void Bar(UiBuilder builder, UiBuilder.Skin skin, Transform parent, string name, Vector2 position, Vector2 size,
            Color fill)
        {
            Image track = UiBuilder.Image(name, parent, skin.Pill, new Vector2(1f, 0.5f), position, size,
                UiRoleColors.WithAlpha(builder.Colors.Ink, 0.85f));
            ClayUi.MakePill(track, skin.Pill, size.y);
            ClayUi.AddInkLine(track, StageArt.Ink, 3f);
            Vector2 inner = size - new Vector2(8f, 8f);
            Image bar = UiBuilder.Image("Fill", track.transform, skin.Pill, new Vector2(0.5f, 0.5f), Vector2.zero, inner, fill);
            ClayUi.MakePill(bar, skin.Pill, inner.y);
        }

        // The cast's fighting face (the face atlas's "effort" cell) inside the portrait.
        private static void Face(RectTransform portrait)
        {
            Texture2D atlas = BibopziFaceAtlas.Load() ?? throw new InvalidOperationException("the cast's face atlas is missing");
            var go = new GameObject("Face", typeof(RectTransform), typeof(RawImage));
            var rect = go.GetComponent<RectTransform>();
            rect.SetParent(portrait, false);
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(62f, 124f);
            var image = go.GetComponent<RawImage>();
            image.texture = atlas;
            int cell = (int)BibopziFace.Effort;
            float width = 1f / BibopziFaces.Columns;
            float height = 1f / BibopziFaces.Rows;
            int column = cell % BibopziFaces.Columns;
            int row = cell / BibopziFaces.Columns;
            image.uvRect = new Rect(column * width, 1f - (row + 1) * height, width, height);
            image.raycastTarget = false;
        }
    }
}
