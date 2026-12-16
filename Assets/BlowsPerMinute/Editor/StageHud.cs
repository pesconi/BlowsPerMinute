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
    /// UI's event system. Since L.4a also the new strike's card and the fury's look (an orange edge, "FÚRIA!", a beating tap ring and its line). The fight drives them (<see cref="FightHud"/>, <see cref="GuideScreen"/>, <see cref="ResultScreen"/>).
    /// </summary>
    public static partial class StageHud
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
        public const string CrossPath = "Assets/BlowsPerMinute/UI/Cross.png";
        public const string RingPath = "Assets/BlowsPerMinute/UI/Ring.png";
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
            public BeatTrailView Trail;
            public ResultScreen Result;
            public GuideScreen Guide;
            public MenuScreen Menu;
            public PauseScreen Pause;
            public SettingsScreen Settings;
            public ShopScreen Shop;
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

            // The beat trail (D10) under the part of the song, above the opponent's head: it replaces the strike's sign and the
            // badges over the fists of L.4g.
            BeatTrailView trail = Trail(skin, safe, -(top + plateHeight + 46f + 32f + 10f + TrailHeight / 2f));

            // The new strike's card (L.4a), under the part of the song.
            Image card = builder.Plate("New Strike", safe, new Vector2(0.5f, 1f),
                new Vector2(0f, -(top + plateHeight + 46f + 32f + 10f + TrailHeight + 8f + 105f)), new Vector2(960f, 210f), 0.72f);
            ClayUi.AddInkLine(card, StageArt.Ink, 3f);
            SignalBadge cardBadge = Badge(skin, card.rectTransform, new Vector2(-355f, 0f), 150f, StrikeSign.SwipeRight);
            TextMeshProUGUI cardTitle = builder.Caption("Title", card.transform, new Vector2(0.5f, 0.5f), new Vector2(95f, 52f),
                new Vector2(700f, 70f), 52f, Color.white, false);
            cardTitle.text = "GOLPE NOVO: GANCHO";
            cardTitle.alignment = TextAlignmentOptions.Left;
            TextMeshProUGUI cardLine = builder.Caption("Line", card.transform, new Vector2(0.5f, 0.5f), new Vector2(95f, -32f),
                new Vector2(700f, 110f), 40f, Color.white, false);
            cardLine.text = "DESLIZE para o lado da seta\nquando o gancho chegar.";
            cardLine.alignment = TextAlignmentOptions.Left;
            cardLine.textWrappingMode = TextWrappingModes.Normal;
            card.gameObject.SetActive(false);

            // The fury (L.4a): its title, the ring that beats where to tap and the line under it.
            TextMeshProUGUI furyTitle = builder.Caption("Fury Title", safe, new Vector2(0.5f, 1f), new Vector2(0f, -(top + plateHeight + 46f + 32f + 10f + TrailHeight + 80f)),
                new Vector2(960f, 160f), 130f, colors.Primary, false);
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
            furyLine.text = "TOQUE! NA BATIDA, DOBRO!";
            furyHint.gameObject.SetActive(false);

            // The pause button (L.7d), low on the left, clear of the plates, the trail and the fury's ring: the director finds it by
            // the touch's screen point (the UI's input is off in a fight), so it is only drawn here.
            (Button pause, _) = builder.PillButton("Pause", safe, new Vector2(0f, 0f), new Vector2(ScreenFit.SideMargin + 80f, 170f),
                new Vector2(130f, 130f), colors.Ink, "II", 56);
            ClayUi.AddGloss(pause.GetComponent<RectTransform>(), skin.Pill, 130f);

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
            serialized.FindProperty("foeName").objectReferenceValue = foeName;
            serialized.FindProperty("hurtEdge").objectReferenceValue = edge;
            Fill(serialized.FindProperty("popups"), popups);
            serialized.FindProperty("card").objectReferenceValue = card.gameObject;
            serialized.FindProperty("cardTitle").objectReferenceValue = cardTitle;
            serialized.FindProperty("cardLine").objectReferenceValue = cardLine;
            serialized.FindProperty("cardBadge").objectReferenceValue = cardBadge;
            serialized.FindProperty("furyEdge").objectReferenceValue = furyEdge;
            serialized.FindProperty("furyTitle").objectReferenceValue = furyTitle.gameObject;
            serialized.FindProperty("furyHint").objectReferenceValue = furyHint.gameObject;
            serialized.FindProperty("furyRing").objectReferenceValue = furyRing.rectTransform;
            serialized.FindProperty("pauseButton").objectReferenceValue = pause.GetComponent<RectTransform>();
            Fill(serialized.FindProperty("plates"), new UnityEngine.Object[] { heroPlate.gameObject, foePlate.gameObject, roundPlate.gameObject, pause.gameObject });
            serialized.ApplyModifiedPropertiesWithoutUndo();

            Sprite[] hats = HatPortraits();
            return new Screens
            {
                Trail = trail,
                Hud = hud,
                Guide = GuidePages(builder, skin, root),
                Menu = MenuPage(builder, root, hats),
                Pause = PausePage(builder, root),
                Settings = SettingsPage(builder, root),
                Shop = ShopPage(builder, skin, root, hats),
                Result = ResultPage(builder, skin, root),
                UiInput = UiInput(),
            };
        }

        // ---- the guide (L.4d): the warm-up's page, the bag, the rules ------------------------------------------------------
        // The words are the GuideScreen's data: the pages are built with empty texts it fills on waking.
        private static GuideScreen GuidePages(UiBuilder builder, UiBuilder.Skin skin, RectTransform root)
        {
            UiRoleColors colors = builder.Colors;

            // What the warm-up is for: a tap badge, the lines, the start button.
            RectTransform introContent = builder.MenuPage("Guide Intro", root, 0.72f, out RectTransform introPage);
            RectTransform intro = builder.Card("Card", introContent, new Vector2(0.5f, 0.5f), new Vector2(0f, 60f), new Vector2(940f, 1240f)).rectTransform;
            TextMeshProUGUI introTitle = builder.Caption("Title", intro, new Vector2(0.5f, 0.5f), new Vector2(0f, 520f), new Vector2(860f, 120f),
                92f, colors.Primary, false);
            Badge(skin, intro, new Vector2(0f, 290f), 260f, StrikeSign.Tap);
            TextMeshProUGUI introBody = Body(builder, intro, new Vector2(0f, -10f), new Vector2(840f, 300f), 50f, colors.Ink);
            TextMeshProUGUI introTip = Body(builder, intro, new Vector2(0f, -250f), new Vector2(840f, 120f), 42f, colors.Ink);
            (Button start, _) = builder.PillButton("Start", intro, new Vector2(0.5f, 0.5f), new Vector2(0f, -460f),
                new Vector2(720f, 140f), colors.Primary, "-", 64);

            // On the bag: what to do on top, the count and the off-beat warning under the bag, the retry button.
            RectTransform bagPage = UiBuilder.Stretch("Guide Bag", root);
            RectTransform safe = UiBuilder.Stretch("Safe", bagPage);
            safe.gameObject.AddComponent<SafeAreaFitter>();
            Image plate = builder.Plate("Instruction", safe, new Vector2(0.5f, 1f), new Vector2(0f, -150f), new Vector2(960f, 230f), 0.62f);
            ClayUi.AddInkLine(plate, StageArt.Ink, 3f);
            TextMeshProUGUI instruction = builder.Caption("Text", plate.transform, new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(900f, 220f), 60f, Color.white, false);
            Image countPlate = builder.Plate("Count", safe, new Vector2(0.5f, 0f), new Vector2(0f, 470f), new Vector2(560f, 250f), 0.62f);
            ClayUi.AddInkLine(countPlate, StageArt.Ink, 3f);
            TextMeshProUGUI counter = builder.Caption("Number", countPlate.transform, new Vector2(0.5f, 0.5f), new Vector2(0f, 30f),
                new Vector2(400f, 150f), 130f, colors.Reward, false);
            counter.text = "0";
            TextMeshProUGUI counterLabel = builder.Caption("Label", countPlate.transform, new Vector2(0.5f, 0.5f), new Vector2(0f, -78f),
                new Vector2(520f, 60f), 44f, Color.white, false);
            Image hint = builder.Plate("Off Beat", safe, new Vector2(0.5f, 0f), new Vector2(0f, 230f), new Vector2(960f, 120f), 0.72f);
            ClayUi.AddInkLine(hint, StageArt.Ink, 3f);
            TextMeshProUGUI hintText = builder.Caption("Text", hint.transform, new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(920f, 100f), 52f, colors.Danger, false);
            (Button retry, _) = builder.PillButton("Retry", safe, new Vector2(0.5f, 0f), new Vector2(0f, 470f), new Vector2(720f, 140f),
                colors.Primary, "-", 60);

            // The rules: one row a rule, each drawn with the fight's own sign.
            RectTransform rulesContent = builder.MenuPage("Guide Rules", root, 0.72f, out RectTransform rulesPage);
            RectTransform rules = builder.Card("Card", rulesContent, new Vector2(0.5f, 0.5f), new Vector2(0f, 70f), new Vector2(960f, 1520f)).rectTransform;
            TextMeshProUGUI rulesTitle = builder.Caption("Title", rules, new Vector2(0.5f, 0.5f), new Vector2(0f, 680f), new Vector2(860f, 110f),
                84f, colors.Primary, false);
            TextMeshProUGUI rulesLead = Body(builder, rules, new Vector2(0f, 590f), new Vector2(880f, 70f), 42f, colors.Ink);
            const float rowTop = 450f;
            const float rowStep = 172f;
            const float pictureX = -350f;
            var ruleTexts = new TMP_Text[5];
            for (int i = 0; i < ruleTexts.Length; i++)
            {
                TextMeshProUGUI line = Body(builder, rules, new Vector2(95f, rowTop - i * rowStep), new Vector2(680f, 150f), 42f, colors.Ink);
                line.alignment = TextAlignmentOptions.Left;
                ruleTexts[i] = line;
            }

            Badge(skin, rules, new Vector2(pictureX, rowTop), 140f, StrikeSign.Tap);
            // The three dodges, each with its colour and arrow.
            Badge(skin, rules, new Vector2(pictureX - 62f, rowTop - rowStep), 60f, StrikeSign.SwipeRight);
            Badge(skin, rules, new Vector2(pictureX, rowTop - rowStep), 60f, StrikeSign.SwipeDown);
            Badge(skin, rules, new Vector2(pictureX + 62f, rowTop - rowStep), 60f, StrikeSign.SwipeUp);

            // The rehearsal: a combination of three, a pair (thick bar) and a sequence (thin wire).
            float comboY = rowTop - 2f * rowStep;
            Link(skin, rules, new Vector2(pictureX - 31f, comboY), 62f, StrikeLink.Pair, 52f);
            Link(skin, rules, new Vector2(pictureX + 31f, comboY), 62f, StrikeLink.Sequence, 52f);
            Badge(skin, rules, new Vector2(pictureX - 62f, comboY), 52f, StrikeSign.Tap);
            Badge(skin, rules, new Vector2(pictureX, comboY), 52f, StrikeSign.Tap);
            Badge(skin, rules, new Vector2(pictureX + 62f, comboY), 52f, StrikeSign.SwipeRight);

            // The counter: the parry's flash (a white star with ink), as the fight shows it.
            Image star = UiBuilder.Image("Counter", rules, Star(), new Vector2(0.5f, 0.5f), new Vector2(pictureX, rowTop - 3f * rowStep),
                new Vector2(140f, 140f), Color.white);
            ClayUi.AddInkLine(star, StageArt.Ink, 4f);
            star.raycastTarget = false;

            // The fury: its beating tap ring, orange.
            Image fury = UiBuilder.Image("Fury", rules, Tap(), new Vector2(0.5f, 0.5f), new Vector2(pictureX, rowTop - 4f * rowStep),
                new Vector2(140f, 140f), colors.Primary);
            ClayUi.AddInkLine(fury, StageArt.Ink, 4f);
            fury.raycastTarget = false;

            (Button fight, _) = builder.PillButton("Fight", rules, new Vector2(0.5f, 0.5f), new Vector2(0f, -620f),
                new Vector2(720f, 140f), colors.Primary, "-", 70);
            (Button redo, _) = builder.PillButton("Redo", rulesContent, new Vector2(0.5f, 0f), new Vector2(0f, 90f),
                new Vector2(720f, 110f), colors.Ink, "-", 44);
            (Button foe, _) = builder.PillButton("Opponent", rulesContent, new Vector2(0.5f, 0f), new Vector2(0f, 232f),
                new Vector2(720f, 95f), HeroPaint, "-", 44);

            // On the canvas, not the pages: they are saved hidden and a hidden object's components do not wake.
            var screen = root.gameObject.AddComponent<GuideScreen>();
            var serialized = new SerializedObject(screen);
            serialized.FindProperty("introPage").objectReferenceValue = introPage.gameObject;
            serialized.FindProperty("introTitle").objectReferenceValue = introTitle;
            serialized.FindProperty("introBody").objectReferenceValue = introBody;
            serialized.FindProperty("introTip").objectReferenceValue = introTip;
            serialized.FindProperty("startButton").objectReferenceValue = start;
            serialized.FindProperty("bagPage").objectReferenceValue = bagPage.gameObject;
            serialized.FindProperty("instruction").objectReferenceValue = instruction;
            serialized.FindProperty("countPlate").objectReferenceValue = countPlate.gameObject;
            serialized.FindProperty("counter").objectReferenceValue = counter;
            serialized.FindProperty("counterLabel").objectReferenceValue = counterLabel;
            serialized.FindProperty("hint").objectReferenceValue = hint.gameObject;
            serialized.FindProperty("hintText").objectReferenceValue = hintText;
            serialized.FindProperty("retryButton").objectReferenceValue = retry;
            serialized.FindProperty("rulesPage").objectReferenceValue = rulesPage.gameObject;
            serialized.FindProperty("rulesTitle").objectReferenceValue = rulesTitle;
            serialized.FindProperty("rulesLead").objectReferenceValue = rulesLead;
            Fill(serialized.FindProperty("ruleTexts"), ruleTexts);
            serialized.FindProperty("fightButton").objectReferenceValue = fight;
            serialized.FindProperty("redoButton").objectReferenceValue = redo;
            serialized.FindProperty("opponentButton").objectReferenceValue = foe;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            introPage.gameObject.SetActive(false);
            bagPage.gameObject.SetActive(false);
            rulesPage.gameObject.SetActive(false);
            return screen;
        }

        private static TextMeshProUGUI Body(UiBuilder builder, RectTransform parent, Vector2 position, Vector2 size, float fontSize, Color color)
        {
            TextMeshProUGUI text = builder.Caption("Text", parent, new Vector2(0.5f, 0.5f), position, size, fontSize, color, true);
            text.textWrappingMode = TextWrappingModes.Normal;
            return text;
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
            (Button warmUp, _) = builder.PillButton("Menu", content, new Vector2(0.5f, 0f), new Vector2(0f, 120f),
                new Vector2(720f, 120f), HeroPaint, "MENU", 48);
            (Button foe, _) = builder.PillButton("Opponent", content, new Vector2(0.5f, 0f), new Vector2(0f, 275f),
                new Vector2(720f, 110f), colors.Ink, "-", 44);

            // The ad buttons (L.7) hide until the director offers them: a rewarded ad loaded for the
            // doubling (a paid win), and the privacy options where the player's region asks for them.
            (Button doubleAd, _) = builder.PillButton("Double", content, new Vector2(0.5f, 0f), new Vector2(0f, 395f),
                new Vector2(720f, 120f), colors.Reward, "DOBRAR MOEDAS (ANÚNCIO)", 48);
            (Button privacy, _) = builder.PillButton("Privacy", content, new Vector2(0.5f, 0f), new Vector2(0f, 32f),
                new Vector2(520f, 56f), colors.Ink, "OPÇÕES DE PRIVACIDADE", 28);
            doubleAd.gameObject.SetActive(false);
            privacy.gameObject.SetActive(false);

            var screen = root.gameObject.AddComponent<ResultScreen>();
            var serialized = new SerializedObject(screen);
            serialized.FindProperty("page").objectReferenceValue = page.gameObject;
            serialized.FindProperty("title").objectReferenceValue = title;
            Fill(serialized.FindProperty("stars"), stars);
            serialized.FindProperty("counts").objectReferenceValue = counts;
            Fill(serialized.FindProperty("bars"), bars);
            serialized.FindProperty("timing").objectReferenceValue = timing;
            serialized.FindProperty("fightButton").objectReferenceValue = fight;
            serialized.FindProperty("menuButton").objectReferenceValue = warmUp;
            serialized.FindProperty("opponentButton").objectReferenceValue = foe;
            serialized.FindProperty("doubleButton").objectReferenceValue = doubleAd;
            serialized.FindProperty("privacyButton").objectReferenceValue = privacy;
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
        /// A clay badge (a disc on its slab, with gloss and ink) holding the tap's circle and the arrow, painted for
        /// <paramref name="sign"/> (<see cref="SignalBadge"/>, the one look of an answer).
        /// </summary>
        private static SignalBadge Badge(UiBuilder.Skin skin, RectTransform parent, Vector2 position, float size, StrikeSign sign)
        {
            Image disc = UiBuilder.Image("Badge", parent, skin.Pill, new Vector2(0.5f, 0.5f), position, new Vector2(size, size), Color.white);
            ClayUi.AddSlab(disc, size * 0.05f);
            ClayUi.AddInkLine(disc, StageArt.Ink, Mathf.Max(3f, size / 48f));
            ClayUi.AddGloss(disc.rectTransform, skin.Pill, size);
            disc.raycastTarget = false;
            Image tap = UiBuilder.Image("Tap", disc.transform, Tap(), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(size, size) * 0.72f,
                Color.white);
            ClayUi.AddInkLine(tap, StageArt.Ink, Mathf.Max(3f, size / 60f));
            tap.raycastTarget = false;
            Image arrow = UiBuilder.Image("Arrow", disc.transform, Arrow(), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(size, size) * 0.78f,
                Color.white);
            ClayUi.AddInkLine(arrow, StageArt.Ink, Mathf.Max(3f, size / 60f));
            arrow.raycastTarget = false;
            Image cross = UiBuilder.Image("Cross", disc.transform, Cross(), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(size, size) * 0.7f,
                Color.white);
            ClayUi.AddInkLine(cross, StageArt.Ink, Mathf.Max(3f, size / 60f));
            cross.raycastTarget = false;
            var badge = disc.gameObject.AddComponent<SignalBadge>();
            var serialized = new SerializedObject(badge);
            serialized.FindProperty("disc").objectReferenceValue = disc;
            serialized.FindProperty("tap").objectReferenceValue = tap;
            serialized.FindProperty("arrow").objectReferenceValue = arrow;
            serialized.FindProperty("cross").objectReferenceValue = cross;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            badge.Show(sign);
            return badge;
        }

        // A tie between two badges (D11): a neutral inked bar, thick for a pair and thin for a sequence.
        private static Image Link(UiBuilder.Skin skin, RectTransform parent, Vector2 position, float length, StrikeLink link, float badgeSize)
        {
            Image bar = UiBuilder.Image("Link", parent, skin.Pill, new Vector2(0.5f, 0.5f), position,
                new Vector2(length, StrikeLinks.Thickness(link) * badgeSize), StageArt.Canvas);
            bar.type = Image.Type.Simple;
            bar.sprite = null;
            ClayUi.AddInkLine(bar, StageArt.Ink, 3f);
            bar.raycastTarget = false;
            return bar;
        }

        private const float TrailHeight = 150f;
        private const float TrailWidth = 960f;
        private const float TrailTargetX = -380f;
        private const float TrailNoteY = 8f;
        private const float TrailNoteSize = 84f;

        // The beat trail (D10): a plate with the target, its window and four lights, and under them the pool of notes and ties
        // (BeatTrail.Capacity each), all transparent until the fight shows them. Its own canvas: the notes move every frame.
        private static BeatTrailView Trail(UiBuilder.Skin skin, RectTransform safe, float y)
        {
            var areaObject = new GameObject("Beat Trail", typeof(RectTransform), typeof(Canvas));
            var area = (RectTransform)areaObject.transform;
            area.SetParent(safe, false);
            area.anchorMin = area.anchorMax = new Vector2(0.5f, 1f);
            area.pivot = new Vector2(0.5f, 0.5f);
            area.anchoredPosition = new Vector2(0f, y);
            area.sizeDelta = new Vector2(TrailWidth, TrailHeight);

            Image plate = UiBuilder.Image("Plate", area, skin.Pill, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(TrailWidth, TrailHeight),
                UiRoleColors.WithAlpha(StageArt.Ink, 0.62f));
            ClayUi.MakePill(plate, skin.Pill, TrailHeight);
            ClayUi.AddInkLine(plate, StageArt.Ink, 3f);
            plate.raycastTarget = false;
            var chrome = plate.gameObject.AddComponent<CanvasGroup>();

            // The good window and, inside it, the perfect one: sized by the fight from the opponent's windows and the tempo.
            // Rounded and as tall as the hole of the target's ring, so neither shows outside it.
            Image good = Window(skin, "Window Good", plate.transform, new Vector2(96f, 90f), 90f, new Color(1f, 1f, 1f, 0.16f));
            Image perfect = Window(skin, "Window Perfect", plate.transform, new Vector2(40f, 76f), 36f, new Color(1f, 0.85f, 0.3f, 0.55f));
            Image target = UiBuilder.Image("Target", plate.transform, Ring(), new Vector2(0.5f, 0.5f), new Vector2(TrailTargetX, TrailNoteY),
                new Vector2(118f, 118f), Color.white);
            target.raycastTarget = false;

            var lights = new Image[BeatTrailView.Lights];
            for (int i = 0; i < lights.Length; i++)
            {
                lights[i] = UiBuilder.Image("Light " + (i + 1), plate.transform, skin.Pill, new Vector2(0.5f, 0.5f),
                    new Vector2(TrailTargetX + (i - 1.5f) * 40f, -62f), new Vector2(28f, 28f), Color.white);
                ClayUi.AddInkLine(lights[i], StageArt.Ink, 2f);
                lights[i].raycastTarget = false;
            }

            var ties = new Image[BeatTrail.Capacity];
            var groups = new CanvasGroup[BeatTrail.Capacity];
            var badges = new SignalBadge[BeatTrail.Capacity];
            for (int i = 0; i < ties.Length; i++)
            {
                ties[i] = Link(skin, area, Vector2.zero, TrailNoteSize, StrikeLink.Pair, TrailNoteSize);
            }

            for (int i = 0; i < badges.Length; i++)
            {
                badges[i] = Badge(skin, area, Vector2.zero, TrailNoteSize, StrikeSign.Tap);
                groups[i] = badges[i].gameObject.AddComponent<CanvasGroup>();
                groups[i].alpha = 0f;
            }

            var view = areaObject.AddComponent<BeatTrailView>();
            var serialized = new SerializedObject(view);
            serialized.FindProperty("chrome").objectReferenceValue = chrome;
            serialized.FindProperty("target").objectReferenceValue = target.rectTransform;
            serialized.FindProperty("windowGood").objectReferenceValue = good.rectTransform;
            serialized.FindProperty("windowPerfect").objectReferenceValue = perfect.rectTransform;
            Fill(serialized.FindProperty("lights"), lights);
            Fill(serialized.FindProperty("notes"), groups);
            Fill(serialized.FindProperty("badges"), badges);
            Fill(serialized.FindProperty("ties"), ties);
            serialized.FindProperty("targetX").floatValue = TrailTargetX;
            serialized.FindProperty("noteY").floatValue = TrailNoteY;
            serialized.FindProperty("noteSize").floatValue = TrailNoteSize;
            serialized.FindProperty("pixelsPerBeat").floatValue = (TrailWidth / 2f - 40f - TrailTargetX) / (float)BeatTrail.AheadBeats;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return view;
        }

        private static Image Window(UiBuilder.Skin skin, string name, Transform plate, Vector2 size, float roundness, Color color)
        {
            Image window = UiBuilder.Image(name, plate, skin.Pill, new Vector2(0.5f, 0.5f), new Vector2(TrailTargetX, TrailNoteY), size, color);
            ClayUi.MakePill(window, skin.Pill, roundness);
            window.raycastTarget = false;
            return window;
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

        /// <summary>The feint's cross: two thick rounded bars (written once).</summary>
        private static Sprite Cross()
        {
            return GeneratedSprite(CrossPath, 256, (u, v) => Supersampled(u, v, 256, (x, y) =>
            {
                float a = Mathf.Abs(x - y) * 0.7071f;
                float b = Mathf.Abs(x + y - 1f) * 0.7071f;
                bool inside = x >= 0.12f && x <= 0.88f && y >= 0.12f && y <= 0.88f;
                return inside && (a <= 0.085f || b <= 0.085f);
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

        /// <summary>The trail's target ring: a thick band with four teeth pointing in (written once).</summary>
        private static Sprite Ring()
        {
            return GeneratedSprite(RingPath, 256, (u, v) => Supersampled(u, v, 256, (x, y) =>
            {
                float dx = x - 0.5f;
                float dy = y - 0.5f;
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                bool band = r >= 0.38f && r <= 0.47f;
                bool tooth = r >= 0.3f && r < 0.38f && Mathf.Min(Mathf.Abs(dx), Mathf.Abs(dy)) <= 0.035f;
                return band || tooth;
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
                float d = Mathf.Pow(Mathf.Pow(dx, 4f) + Mathf.Pow(dy, 4f), 0.25f); // a rounded frame, with no corner showing inside
                return Mathf.SmoothStep(0f, 0.8f, (d - 0.66f) / 0.34f);
            }, smooth: true);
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

        private static Sprite GeneratedSprite(string path, int size, Func<float, float, float> alphaAt, bool smooth = false)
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
            // Stretched over the whole screen, the blocks of a compressed texture show as steps.
            TextureImporterCompression compression = smooth ? TextureImporterCompression.Uncompressed : TextureImporterCompression.Compressed;
            if (importer.textureType != TextureImporterType.Sprite || importer.textureCompression != compression)
            {
                importer.textureCompression = compression;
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
