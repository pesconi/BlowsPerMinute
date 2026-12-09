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
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace JungleDegree.BlowsPerMinute.Editor
{
    /// <summary>
    /// The fight's screens in the approved font (Lilita One, decision D2) through the kit's UI builder: the HUD (the hero's
    /// plate on the left with the cast's face in a round portrait, the name and four hearts; the opponent's on the right
    /// with name, life and stamina bars; the part of the song under them; the popups and the red edge of a strike taken),
    /// the warm-up's words over the bag and the result page (stars, counts, the timing histogram, the buttons), with the
    /// UI's event system. Since L.4a also the strike's sign (a clay badge with a tap ring or an arrow, and its word on an ink
    /// pill), the new strike's card and the fury's look (an orange edge, "FÚRIA!", a beating tap ring and its line). The fight drives them (<see cref="FightHud"/>, <see cref="WarmUpScreen"/>, <see cref="ResultScreen"/>).
    /// </summary>
    public static class StageHud
    {
        public const string FontFolder = "Assets/BlowsPerMinute/Fonts";
        public const string FontPath = FontFolder + "/LilitaOne-Regular.ttf";
        public const string SdfPath = FontFolder + "/LilitaOne SDF.asset";
        public const string OnColorPath = FontFolder + "/LilitaOne OnColor.mat";
        public const string OnCardPath = FontFolder + "/LilitaOne OnCard.mat";
        public const string CirclePath = "Assets/BlowsPerMinute/UI/Circle.png";
        public const string EdgePath = "Assets/BlowsPerMinute/UI/Edge.png";
        public const string StarPath = "Assets/BlowsPerMinute/UI/Star.png";
        public const string ArrowPath = "Assets/BlowsPerMinute/UI/Arrow.png";
        public const string TapPath = "Assets/BlowsPerMinute/UI/Tap.png";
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

        /// <summary>What the scene's builder wires to the fight director.</summary>
        public sealed class Screens
        {
            public FightHud Hud;
            public ResultScreen Result;
            public WarmUpScreen WarmUp;
            public GameObject UiInput;
        }

        /// <summary>Builds the HUD canvas, the result and warm-up pages and the UI's event system in the open scene.</summary>
        public static Screens Build(UiBuilder.Skin skin)
        {
            var builder = new UiBuilder(skin);
            UiRoleColors colors = builder.Colors;
            var canvasObject = new GameObject("HUD", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.pixelPerfect = false;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(ScreenFit.Width, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0f;
            var root = (RectTransform)canvasObject.transform;

            // The red edge of a strike taken, over everything but the pages.
            Image edge = UiBuilder.Image("Hurt Edge", root, Edge(), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, colors.Danger);
            edge.rectTransform.anchorMin = Vector2.zero;
            edge.rectTransform.anchorMax = Vector2.one;
            edge.rectTransform.sizeDelta = Vector2.zero;
            edge.raycastTarget = false;
            edge.enabled = false;

            // The fury's edge, orange, under the hurt edge's red.
            Image furyEdge = UiBuilder.Image("Fury Edge", root, Edge(), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, colors.Primary);
            furyEdge.rectTransform.anchorMin = Vector2.zero;
            furyEdge.rectTransform.anchorMax = Vector2.one;
            furyEdge.rectTransform.sizeDelta = Vector2.zero;
            furyEdge.raycastTarget = false;
            furyEdge.enabled = false;
            furyEdge.transform.SetSiblingIndex(edge.transform.GetSiblingIndex());

            RectTransform safe = UiBuilder.Stretch("Safe", root);
            safe.gameObject.AddComponent<SafeAreaFitter>();

            const float plateWidth = 440f;
            const float plateHeight = 150f;
            const float top = 28f;
            float side = ScreenFit.SideMargin + plateWidth / 2f;
            float plateY = -(top + plateHeight / 2f);

            // The hero: portrait, name, hearts (a dark disc each, its red fill emptying by halves).
            Image heroPlate = builder.Plate("Hero", safe, new Vector2(0f, 1f), new Vector2(side, plateY),
                new Vector2(plateWidth, plateHeight), 0.62f);
            ClayUi.AddInkLine(heroPlate, StageArt.Ink, 3f);
            Image portrait = UiBuilder.Image("Portrait", heroPlate.transform, skin.Pill, new Vector2(0f, 0.5f), new Vector2(78f, 0f),
                new Vector2(124f, 124f), HeroPaint);
            ClayUi.AddInkLine(portrait, StageArt.Ink, 4f);
            RawImage face = Face(portrait.rectTransform);
            TextMeshProUGUI heroName = builder.Caption("Name", heroPlate.transform, new Vector2(0f, 0.5f), new Vector2(276f, 30f),
                new Vector2(250f, 56f), 48f, Color.white, false);
            heroName.text = HeroName;
            heroName.alignment = TextAlignmentOptions.Left;
            var heartFills = new Image[HeroHearts];
            for (int i = 0; i < HeroHearts; i++)
            {
                Image heart = UiBuilder.Image("Heart " + (i + 1), heroPlate.transform, skin.Pill, new Vector2(0f, 0.5f),
                    new Vector2(172f + i * 52f, -34f), new Vector2(40f, 40f), UiRoleColors.WithAlpha(colors.Ink, 0.85f));
                ClayUi.AddInkLine(heart, StageArt.Ink, 3f);
                Image fill = UiBuilder.Image("Fill", heart.transform, skin.Pill, new Vector2(0.5f, 0.5f), Vector2.zero,
                    new Vector2(40f, 40f), colors.Danger);
                fill.type = Image.Type.Filled;
                fill.fillMethod = Image.FillMethod.Horizontal;
                fill.fillOrigin = (int)Image.OriginHorizontal.Left;
                fill.fillAmount = 1f;
                fill.raycastTarget = false;
                heartFills[i] = fill;
            }

            // The opponent: name, life, stamina.
            Image foePlate = builder.Plate("Opponent", safe, new Vector2(1f, 1f), new Vector2(-side, plateY),
                new Vector2(plateWidth, plateHeight), 0.62f);
            ClayUi.AddInkLine(foePlate, StageArt.Ink, 3f);
            TextMeshProUGUI foeName = builder.Caption("Name", foePlate.transform, new Vector2(1f, 0.5f), new Vector2(-150f, 36f),
                new Vector2(260f, 56f), 48f, Color.white, false);
            foeName.text = StageArt.OpponentName;
            foeName.alignment = TextAlignmentOptions.Right;
            RectTransform life = Bar(builder, skin, foePlate.transform, "Life", new Vector2(-206f, -16f), new Vector2(370f, 30f), colors.Danger);
            RectTransform stamina = Bar(builder, skin, foePlate.transform, "Stamina", new Vector2(-206f, -54f), new Vector2(370f, 20f),
                colors.Reward);

            // The part of the song.
            Image roundPlate = builder.Plate("Round", safe, new Vector2(0.5f, 1f), new Vector2(0f, -(top + plateHeight + 46f)),
                new Vector2(250f, 64f), 0.62f);
            ClayUi.AddInkLine(roundPlate, StageArt.Ink, 3f);
            TextMeshProUGUI round = builder.Caption("Text", roundPlate.transform, new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(230f, 56f), 40f, colors.Reward, false);
            round.text = "ROUND 1";

            // The strike's sign over the opponent (L.4a): which answer, and which way for a swipe.
            var signRoot = (RectTransform)new GameObject("Strike Sign", typeof(RectTransform)).transform;
            signRoot.SetParent(safe, false);
            signRoot.anchorMin = signRoot.anchorMax = new Vector2(0.5f, 0.5f);
            signRoot.anchoredPosition = new Vector2(0f, 60f);
            signRoot.sizeDelta = new Vector2(320f, 380f);
            (Image signBadge, Image signTap, RectTransform signArrow) = Badge(skin, signRoot, new Vector2(0f, 50f), 240f, HeroPaint);
            Image wordPlate = builder.Plate("Word", signRoot, new Vector2(0.5f, 0.5f), new Vector2(0f, -132f), new Vector2(320f, 88f), 0.62f);
            TextMeshProUGUI signWord = builder.Caption("Text", wordPlate.transform, new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(300f, 80f), 60f, Color.white, false);
            signWord.text = "DESLIZE!";
            signRoot.gameObject.SetActive(false);

            // The new strike's card (L.4a), under the part of the song.
            Image card = builder.Plate("New Strike", safe, new Vector2(0.5f, 1f), new Vector2(0f, -(top + plateHeight + 46f + 32f + 24f + 125f)),
                new Vector2(960f, 250f), 0.72f);
            ClayUi.AddInkLine(card, StageArt.Ink, 3f);
            (Image cardBadge, Image cardTap, RectTransform cardArrow) = Badge(skin, card.rectTransform, new Vector2(-355f, 0f), 160f, HeroPaint);
            TextMeshProUGUI cardTitle = builder.Caption("Title", card.transform, new Vector2(0.5f, 0.5f), new Vector2(95f, 62f),
                new Vector2(700f, 70f), 52f, Color.white, false);
            cardTitle.text = "GOLPE NOVO: GANCHO";
            cardTitle.alignment = TextAlignmentOptions.Left;
            TextMeshProUGUI cardLine = builder.Caption("Line", card.transform, new Vector2(0.5f, 0.5f), new Vector2(95f, -38f),
                new Vector2(700f, 120f), 40f, Color.white, false);
            cardLine.text = "DESLIZE para o lado da seta\nquando o gancho chegar.";
            cardLine.alignment = TextAlignmentOptions.Left;
            cardLine.textWrappingMode = TextWrappingModes.Normal;
            card.gameObject.SetActive(false);

            // The fury (L.4a): its title, the ring that beats where to tap and the line under it.
            TextMeshProUGUI furyTitle = builder.Caption("Fury Title", safe, new Vector2(0.5f, 1f), new Vector2(0f, -(top + plateHeight + 46f + 32f + 24f + 110f)),
                new Vector2(960f, 200f), 150f, colors.Primary, false);
            furyTitle.text = "FÚRIA!";
            furyTitle.gameObject.SetActive(false);
            Image furyRing = UiBuilder.Image("Fury Ring", safe, Tap(), new Vector2(0.5f, 0f), new Vector2(0f, 560f), new Vector2(230f, 230f),
                colors.Primary);
            ClayUi.AddInkLine(furyRing, StageArt.Ink, 5f);
            furyRing.raycastTarget = false;
            furyRing.gameObject.SetActive(false);
            Image furyHint = builder.Plate("Fury Hint", safe, new Vector2(0.5f, 0f), new Vector2(0f, 330f), new Vector2(900f, 110f), 0.72f);
            ClayUi.AddInkLine(furyHint, StageArt.Ink, 3f);
            TextMeshProUGUI furyLine = builder.Caption("Text", furyHint.transform, new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(860f, 96f), 58f, Color.white, false);
            furyLine.text = "TOQUE EM TODA BATIDA!";
            furyHint.gameObject.SetActive(false);

            // The words that pop on a defence, a counter, a fury blow.
            var popups = new TMP_Text[6];
            for (int i = 0; i < popups.Length; i++)
            {
                TextMeshProUGUI popup = builder.Caption("Popup " + (i + 1), safe, new Vector2(0.5f, 0.5f), new Vector2(0f, 330f),
                    new Vector2(900f, 120f), 84f, Color.white, false);
                popup.enableAutoSizing = false;
                popup.text = "PERFEITO!";
                popups[i] = popup;
            }

            var hud = canvasObject.AddComponent<FightHud>();
            var serialized = new SerializedObject(hud);
            Fill(serialized.FindProperty("heartFills"), heartFills);
            serialized.FindProperty("lifeFill").objectReferenceValue = life;
            serialized.FindProperty("staminaFill").objectReferenceValue = stamina;
            serialized.FindProperty("partText").objectReferenceValue = round;
            serialized.FindProperty("face").objectReferenceValue = face;
            serialized.FindProperty("hurtEdge").objectReferenceValue = edge;
            Fill(serialized.FindProperty("popups"), popups);
            serialized.FindProperty("sign").objectReferenceValue = signRoot;
            serialized.FindProperty("signBadge").objectReferenceValue = signBadge;
            serialized.FindProperty("signTap").objectReferenceValue = signTap;
            serialized.FindProperty("signArrow").objectReferenceValue = signArrow;
            serialized.FindProperty("signWord").objectReferenceValue = signWord;
            serialized.FindProperty("parryColor").colorValue = HeroPaint;
            serialized.FindProperty("dodgeColor").colorValue = colors.Primary;
            serialized.FindProperty("card").objectReferenceValue = card.gameObject;
            serialized.FindProperty("cardTitle").objectReferenceValue = cardTitle;
            serialized.FindProperty("cardLine").objectReferenceValue = cardLine;
            serialized.FindProperty("cardBadge").objectReferenceValue = cardBadge;
            serialized.FindProperty("cardTap").objectReferenceValue = cardTap;
            serialized.FindProperty("cardArrow").objectReferenceValue = cardArrow;
            serialized.FindProperty("furyEdge").objectReferenceValue = furyEdge;
            serialized.FindProperty("furyTitle").objectReferenceValue = furyTitle.gameObject;
            serialized.FindProperty("furyHint").objectReferenceValue = furyHint.gameObject;
            serialized.FindProperty("furyRing").objectReferenceValue = furyRing.rectTransform;
            Fill(serialized.FindProperty("plates"), new UnityEngine.Object[] { heroPlate.gameObject, foePlate.gameObject, roundPlate.gameObject });
            serialized.ApplyModifiedPropertiesWithoutUndo();

            return new Screens
            {
                Hud = hud,
                WarmUp = WarmUpPage(builder, skin, root),
                Result = ResultPage(builder, skin, root),
                UiInput = UiInput(),
            };
        }

        // ---- the warm-up --------------------------------------------------------------------------------------------------
        private static WarmUpScreen WarmUpPage(UiBuilder builder, UiBuilder.Skin skin, RectTransform root)
        {
            UiRoleColors colors = builder.Colors;
            RectTransform page = UiBuilder.Stretch("WarmUp", root);
            RectTransform safe = UiBuilder.Stretch("Safe", page);
            safe.gameObject.AddComponent<SafeAreaFitter>();
            Image plate = builder.Plate("Instruction", safe, new Vector2(0.5f, 1f), new Vector2(0f, -170f), new Vector2(960f, 250f), 0.62f);
            ClayUi.AddInkLine(plate, StageArt.Ink, 3f);
            TextMeshProUGUI instruction = builder.Caption("Text", plate.transform, new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(900f, 220f), 60f, Color.white, false);
            instruction.text = "AQUECIMENTO";
            Image countPlate = builder.Plate("Count", safe, new Vector2(0.5f, 0f), new Vector2(0f, 470f), new Vector2(560f, 250f), 0.62f);
            ClayUi.AddInkLine(countPlate, StageArt.Ink, 3f);
            TextMeshProUGUI counter = builder.Caption("Number", countPlate.transform, new Vector2(0.5f, 0.5f), new Vector2(0f, 30f),
                new Vector2(400f, 150f), 130f, colors.Reward, false);
            counter.text = "0";
            TextMeshProUGUI label = builder.Caption("Label", countPlate.transform, new Vector2(0.5f, 0.5f), new Vector2(0f, -78f),
                new Vector2(520f, 60f), 44f, Color.white, false);
            label.text = "TOQUES NO TEMPO";
            (Button skip, _) = builder.PillButton("Skip", safe, new Vector2(0.5f, 0f), new Vector2(0f, 230f), new Vector2(460f, 130f),
                colors.Primary, "PULAR", 56);

            // On the canvas, not the page: the page is saved hidden and a hidden object's components do not wake.
            var screen = root.gameObject.AddComponent<WarmUpScreen>();
            var serialized = new SerializedObject(screen);
            serialized.FindProperty("page").objectReferenceValue = page.gameObject;
            serialized.FindProperty("instruction").objectReferenceValue = instruction;
            serialized.FindProperty("counter").objectReferenceValue = counter;
            serialized.FindProperty("skipButton").objectReferenceValue = skip;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            page.gameObject.SetActive(false);
            return screen;
        }

        // ---- the result ---------------------------------------------------------------------------------------------------
        private static ResultScreen ResultPage(UiBuilder builder, UiBuilder.Skin skin, RectTransform root)
        {
            UiRoleColors colors = builder.Colors;
            RectTransform content = builder.MenuPage("Result", root, 0.72f, out RectTransform page);
            Image card = builder.Card("Card", content, new Vector2(0.5f, 0.5f), new Vector2(0f, 90f), new Vector2(940f, 1240f));
            RectTransform c = card.rectTransform;
            TextMeshProUGUI title = builder.Caption("Title", c, new Vector2(0.5f, 0.5f), new Vector2(0f, 520f), new Vector2(860f, 120f),
                92f, colors.Primary, false);
            title.text = "NOCAUTE!";

            Sprite starSprite = Star();
            var stars = new Image[3];
            for (int i = 0; i < stars.Length; i++)
            {
                stars[i] = UiBuilder.Image("Star " + (i + 1), c, starSprite, new Vector2(0.5f, 0.5f),
                    new Vector2((i - 1) * 170f, i == 1 ? 385f : 365f), new Vector2(150f, 150f), colors.Reward);
                ClayUi.AddInkLine(stars[i], StageArt.Ink, 4f);
            }

            TextMeshProUGUI counts = builder.Caption("Counts", c, new Vector2(0.5f, 0.5f), new Vector2(0f, 175f), new Vector2(840f, 190f),
                46f, colors.Ink, true);
            counts.text = "Defesas 0";
            counts.textWrappingMode = TextWrappingModes.Normal;

            // The timing: 21 bars of 10 ms, early on the left, on time in the middle.
            const int binCount = 21;
            const float barWidth = 30f;
            const float barStep = 38f;
            var bars = new RectTransform[binCount];
            for (int i = 0; i < binCount; i++)
            {
                Color paint = i == binCount / 2 ? colors.Reward : HeroPaint;
                Image bar = UiBuilder.Image("Bin " + (i + 1), c, skin.Pill, new Vector2(0.5f, 0.5f),
                    new Vector2((i - binCount / 2) * barStep, -200f), new Vector2(barWidth, 4f), paint);
                bar.rectTransform.pivot = new Vector2(0.5f, 0f);
                bar.rectTransform.anchoredPosition = new Vector2((i - binCount / 2) * barStep, -200f);
                ClayUi.MakePill(bar, skin.Pill, barWidth);
                bars[i] = bar.rectTransform;
            }

            Image axis = UiBuilder.Image("Axis", c, skin.Pill, new Vector2(0.5f, 0.5f), new Vector2(0f, -206f),
                new Vector2(binCount * barStep, 6f), colors.Ink);
            axis.raycastTarget = false;
            TextMeshProUGUI early = builder.Caption("Early", c, new Vector2(0.5f, 0.5f), new Vector2(-330f, -240f), new Vector2(200f, 50f),
                34f, colors.Ink, true);
            early.text = "cedo";
            TextMeshProUGUI late = builder.Caption("Late", c, new Vector2(0.5f, 0.5f), new Vector2(330f, -240f), new Vector2(200f, 50f),
                34f, colors.Ink, true);
            late.text = "tarde";
            TextMeshProUGUI timing = builder.Caption("Timing", c, new Vector2(0.5f, 0.5f), new Vector2(0f, -320f), new Vector2(860f, 110f),
                38f, colors.Ink, true);
            timing.text = "Erro médio 0 ms";

            (Button fight, _) = builder.PillButton("Fight", c, new Vector2(0.5f, 0.5f), new Vector2(0f, -460f),
                new Vector2(720f, 140f), colors.Primary, "LUTAR DE NOVO", 64);
            (Button warmUp, _) = builder.PillButton("WarmUp", content, new Vector2(0.5f, 0f), new Vector2(0f, 120f),
                new Vector2(720f, 120f), HeroPaint, "AQUECER E CALIBRAR", 48);

            var screen = root.gameObject.AddComponent<ResultScreen>();
            var serialized = new SerializedObject(screen);
            serialized.FindProperty("page").objectReferenceValue = page.gameObject;
            serialized.FindProperty("title").objectReferenceValue = title;
            Fill(serialized.FindProperty("stars"), stars);
            serialized.FindProperty("counts").objectReferenceValue = counts;
            Fill(serialized.FindProperty("bars"), bars);
            serialized.FindProperty("timing").objectReferenceValue = timing;
            serialized.FindProperty("fightButton").objectReferenceValue = fight;
            serialized.FindProperty("warmUpButton").objectReferenceValue = warmUp;
            serialized.FindProperty("starOn").colorValue = colors.Reward;
            serialized.FindProperty("starOff").colorValue = colors.Unavailable;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            page.gameObject.SetActive(false);
            return screen;
        }

        private static GameObject UiInput()
        {
            var go = new GameObject("UI Input", typeof(EventSystem), typeof(InputSystemUIInputModule));
            go.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
            return go;
        }

        // A bar: the ink track and a fill inside it growing from the left (the fight sets its width).
        private static RectTransform Bar(UiBuilder builder, UiBuilder.Skin skin, Transform parent, string name, Vector2 position, Vector2 size,
            Color fill)
        {
            Image track = UiBuilder.Image(name, parent, skin.Pill, new Vector2(1f, 0.5f), position, size,
                UiRoleColors.WithAlpha(builder.Colors.Ink, 0.85f));
            ClayUi.MakePill(track, skin.Pill, size.y);
            ClayUi.AddInkLine(track, StageArt.Ink, 3f);
            Vector2 inner = size - new Vector2(8f, 8f);
            Image bar = UiBuilder.Image("Fill", track.transform, skin.Pill, new Vector2(0f, 0.5f), new Vector2(4f, 0f), inner, fill);
            bar.rectTransform.pivot = new Vector2(0f, 0.5f);
            bar.rectTransform.anchoredPosition = new Vector2(4f, 0f);
            ClayUi.MakePill(bar, skin.Pill, inner.y);
            return bar.rectTransform;
        }

        // The cast's fighting face (the face atlas's "effort" cell) inside the portrait; the fight changes the cell.
        private static RawImage Face(RectTransform portrait)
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
            return image;
        }

        /// <summary>
        /// A clay badge (a disc on its slab, with gloss and ink) holding a tap ring and an arrow (the HUD shows one of them).
        /// </summary>
        private static (Image badge, Image tap, RectTransform arrow) Badge(UiBuilder.Skin skin, RectTransform parent, Vector2 position,
            float size, Color color)
        {
            Image badge = UiBuilder.Image("Badge", parent, skin.Pill, new Vector2(0.5f, 0.5f), position, new Vector2(size, size), color);
            ClayUi.AddSlab(badge, size * 0.05f);
            ClayUi.AddInkLine(badge, StageArt.Ink, Mathf.Max(3f, size / 48f));
            ClayUi.AddGloss(badge.rectTransform, skin.Pill, size);
            badge.raycastTarget = false;
            Image tap = UiBuilder.Image("Tap", badge.transform, Tap(), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(size, size) * 0.72f,
                Color.white);
            ClayUi.AddInkLine(tap, StageArt.Ink, Mathf.Max(3f, size / 60f));
            tap.raycastTarget = false;
            Image arrow = UiBuilder.Image("Arrow", badge.transform, Arrow(), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(size, size) * 0.78f,
                Color.white);
            ClayUi.AddInkLine(arrow, StageArt.Ink, Mathf.Max(3f, size / 60f));
            arrow.raycastTarget = false;
            return (badge, tap, arrow.rectTransform);
        }

        // ---- generated sprites --------------------------------------------------------------------------------------------
        /// <summary>A thick arrow pointing right: a rounded shaft and a wide head (written once, 4x4 samples a pixel).</summary>
        private static Sprite Arrow()
        {
            return GeneratedSprite(ArrowPath, 256, (u, v) => Supersampled(u, v, 256, (x, y) =>
            {
                float dy = Mathf.Abs(y - 0.5f);
                bool shaft = x >= 0.1f && x <= 0.56f && dy <= 0.12f;
                bool head = x >= 0.48f && x <= 0.92f && dy <= 0.34f * (0.92f - x) / 0.44f;
                bool cap = (new Vector2(x, y) - new Vector2(0.1f, 0.5f)).magnitude <= 0.12f;
                return shaft || head || cap;
            }));
        }

        /// <summary>The tap: a dot and the ring it makes on the glass, with a fainter ring around (written once).</summary>
        private static Sprite Tap()
        {
            return GeneratedSprite(TapPath, 256, (u, v) => Supersampled(u, v, 256, (x, y) =>
            {
                float r = (new Vector2(x, y) - new Vector2(0.5f, 0.5f)).magnitude;
                return r <= 0.17f || (r >= 0.27f && r <= 0.36f) || (r >= 0.42f && r <= 0.47f);
            }));
        }

        private static float Supersampled(float u, float v, int size, Func<float, float, bool> inside)
        {
            float pixel = 1f / size;
            int hits = 0;
            for (int j = 0; j < 4; j++)
            {
                for (int i = 0; i < 4; i++)
                {
                    if (inside(u + (i - 1.5f) * pixel / 4f, v + (j - 1.5f) * pixel / 4f))
                    {
                        hits++;
                    }
                }
            }

            return hits / 16f;
        }

        /// <summary>The red edge: clear in the middle, the colour coming in toward the borders (written once).</summary>
        private static Sprite Edge()
        {
            return GeneratedSprite(EdgePath, 128, (u, v) =>
            {
                float dx = Mathf.Abs(u - 0.5f) * 2f;
                float dy = Mathf.Abs(v - 0.5f) * 2f;
                float d = Mathf.Max(Mathf.Pow(dx, 3f), Mathf.Pow(dy, 3f));
                return Mathf.SmoothStep(0f, 0.8f, (d - 0.25f) / 0.75f);
            });
        }

        /// <summary>A five-pointed star, antialiased (written once).</summary>
        private static Sprite Star()
        {
            return GeneratedSprite(StarPath, 128, (u, v) =>
            {
                float x = (u - 0.5f) * 2f;
                float y = (v - 0.5f) * 2f + 0.05f;
                float r = Mathf.Sqrt(x * x + y * y);
                float a = Mathf.Atan2(x, y);
                float sector = Mathf.PI * 2f / 5f;
                float k = Mathf.Abs(Mathf.Repeat(a + sector / 2f, sector) - sector / 2f) / (sector / 2f);
                float edge = Mathf.Lerp(0.95f, 0.42f, k);
                return Mathf.Clamp01((edge - r) * 64f + 0.5f);
            });
        }

        private static Sprite GeneratedSprite(string path, int size, Func<float, float, float> alphaAt)
        {
            if (!File.Exists(path))
            {
                ProjectSetup.EnsureFolder(Path.GetDirectoryName(path).Replace('\\', '/'));
                var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
                var pixels = new Color32[size * size];
                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        float alpha = alphaAt((x + 0.5f) / size, (y + 0.5f) / size);
                        pixels[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(255f * Mathf.Clamp01(alpha)));
                    }
                }

                texture.SetPixels32(pixels);
                File.WriteAllBytes(path, texture.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(texture);
                AssetDatabase.ImportAsset(path);
            }

            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            if (importer.textureType != TextureImporterType.Sprite)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 100f;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static void Fill(SerializedProperty array, UnityEngine.Object[] values)
        {
            array.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
            {
                array.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            }
        }
    }
}
