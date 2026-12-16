using System.IO;
using JungleDegree.StudioCast;
using JungleDegree.StudioCast.Editor;
using JungleDegree.StudioKit.Editor;
using JungleDegree.StudioKit.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.BlowsPerMinute.Editor
{
    /// <summary>
    /// The menu, the shop and the settings (L.8): three pages in the HUD canvas, in the same clay look as the result page
    /// (a card, pill buttons with a step and an ink line, the coin capsule). Each button holds at most two words, sits at least
    /// 60 from the sides and 24 from its neighbour (<c>ScreenFit</c>); Bibopzi's hat portraits are composed here from the
    /// studio cast's figurines (the hat on a mint-chip body) and saved as sprites, so the shop and the menu show what he wears.
    /// </summary>
    public static partial class StageHud
    {
        public const string ShopFolder = "Assets/BlowsPerMinute/Shop";
        private const int PortraitHeight = 512;

        private static readonly Vector2 Middle = new Vector2(0.5f, 0.5f);

        /// <summary>Bibopzi's portrait in each hat of the shop, in the order of <see cref="ShopCatalog.Hats"/>.</summary>
        private static Sprite[] HatPortraits()
        {
            ProjectSetup.EnsureFolder(ShopFolder);
            BibopziPaints.Paint paint = BibopziPaints.All[0];
            RectInt crop = BibopziPortraits.CommonCrop();
            var sprites = new Sprite[ShopCatalog.Hats.Length];
            for (int i = 0; i < sprites.Length; i++)
            {
                string id = ShopCatalog.Hats[i].Id;
                string path = ShopFolder + "/Hat_" + id + ".png";
                if (!File.Exists(path))
                {
                    Texture2D texture = BibopziPortraits.Paint(id, paint.Body, paint.Parts, crop, PortraitHeight);
                    File.WriteAllBytes(path, texture.EncodeToPNG());
                    Object.DestroyImmediate(texture);
                    AssetDatabase.ImportAsset(path);
                }

                sprites[i] = GeneratedSprite(path, 0, null);
            }

            return sprites;
        }

        private static Image HatPicture(RectTransform parent, Sprite sprite, Vector2 position, Vector2 size)
        {
            Image picture = UiBuilder.Image("Bibopzi", parent, sprite, Middle, position, size, Color.white);
            picture.preserveAspect = true;
            picture.raycastTarget = false;
            return picture;
        }

        // ---- the menu -----------------------------------------------------------------------------------------------------
        private static MenuScreen MenuPage(UiBuilder builder, RectTransform root, Sprite[] hats)
        {
            UiRoleColors colors = builder.Colors;
            RectTransform content = builder.MenuPage("Menu", root, 0.72f, out RectTransform page);
            TMP_Text coins = builder.ResourceCapsule("Coins", "Amount", content, new Vector2(0.5f, 1f), new Vector2(0f, -120f),
                new Vector2(380f, 100f), 52f);
            Image card = builder.Card("Card", content, Middle, new Vector2(0f, 0f), new Vector2(940f, 1240f));
            RectTransform c = card.rectTransform;
            Image portrait = HatPicture(c, hats[0], new Vector2(0f, 250f), new Vector2(480f, 600f));
            (Button fight, _) = builder.PillButton("Fight", c, Middle, new Vector2(0f, -120f), new Vector2(720f, 140f), colors.Primary, "LUTAR", 64);
            // The ladder's selector (L.7d): an arrow each side of the fight shown (its name and tier; locked ones are dimmed).
            (Button previous, _) = builder.PillButton("Previous", c, Middle, new Vector2(-304f, -280f), new Vector2(120f, 110f), colors.Ink, "<", 56);
            (Button foe, _) = builder.PillButton("Opponent", c, Middle, new Vector2(0f, -280f), new Vector2(440f, 110f), colors.Ink, "-", 44);
            (Button next, _) = builder.PillButton("Next", c, Middle, new Vector2(304f, -280f), new Vector2(120f, 110f), colors.Ink, ">", 56);
            (Button shop, _) = builder.PillButton("Shop", c, Middle, new Vector2(-190f, -440f), new Vector2(340f, 120f), colors.Reward, "LOJA", 48);
            (Button settings, _) = builder.PillButton("Settings", c, Middle, new Vector2(190f, -440f), new Vector2(340f, 120f), HeroPaint, "AJUSTES", 48);

            var screen = root.gameObject.AddComponent<MenuScreen>();
            var serialized = new SerializedObject(screen);
            serialized.FindProperty("page").objectReferenceValue = page.gameObject;
            serialized.FindProperty("coins").objectReferenceValue = coins;
            serialized.FindProperty("portrait").objectReferenceValue = portrait;
            serialized.FindProperty("fightButton").objectReferenceValue = fight;
            serialized.FindProperty("previousButton").objectReferenceValue = previous;
            serialized.FindProperty("opponentButton").objectReferenceValue = foe;
            serialized.FindProperty("nextButton").objectReferenceValue = next;
            serialized.FindProperty("openColor").colorValue = colors.Ink;
            serialized.FindProperty("lockedColor").colorValue = colors.Unavailable;
            serialized.FindProperty("shopButton").objectReferenceValue = shop;
            serialized.FindProperty("settingsButton").objectReferenceValue = settings;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            page.gameObject.SetActive(false);
            return screen;
        }

        // ---- the pause (L.7d): over the fight, then its "leave?" confirmation -----------------------------------------------
        private static PauseScreen PausePage(UiBuilder builder, RectTransform root)
        {
            UiRoleColors colors = builder.Colors;
            RectTransform content = builder.MenuPage("Pause", root, 0.72f, out RectTransform page);
            Image card = builder.Card("Card", content, Middle, new Vector2(0f, 0f), new Vector2(940f, 800f));
            RectTransform c = card.rectTransform;
            TextMeshProUGUI title = builder.Caption("Title", c, Middle, new Vector2(0f, 260f), new Vector2(860f, 120f), 92f, colors.Primary, false);
            TextMeshProUGUI line = builder.Caption("Line", c, Middle, new Vector2(0f, 90f), new Vector2(800f, 180f), 48f, Color.white, false);
            line.textWrappingMode = TextWrappingModes.Normal;
            (Button keep, TMP_Text keepLabel) = builder.PillButton("Keep", c, Middle, new Vector2(0f, -110f), new Vector2(720f, 140f), colors.Primary, "CONTINUAR", 56);
            (Button leave, TMP_Text leaveLabel) = builder.PillButton("Leave", c, Middle, new Vector2(0f, -290f), new Vector2(520f, 110f), colors.Ink, "SAIR", 44);

            var screen = root.gameObject.AddComponent<PauseScreen>();
            var serialized = new SerializedObject(screen);
            serialized.FindProperty("page").objectReferenceValue = page.gameObject;
            serialized.FindProperty("title").objectReferenceValue = title;
            serialized.FindProperty("line").objectReferenceValue = line;
            serialized.FindProperty("keepButton").objectReferenceValue = keep;
            serialized.FindProperty("keepLabel").objectReferenceValue = keepLabel;
            serialized.FindProperty("leaveButton").objectReferenceValue = leave;
            serialized.FindProperty("leaveLabel").objectReferenceValue = leaveLabel;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            page.gameObject.SetActive(false);
            return screen;
        }

        // ---- the settings -------------------------------------------------------------------------------------------------
        private static SettingsScreen SettingsPage(UiBuilder builder, RectTransform root)
        {
            UiRoleColors colors = builder.Colors;
            RectTransform content = builder.MenuPage("Settings", root, 0.72f, out RectTransform page);
            Image card = builder.Card("Card", content, Middle, new Vector2(0f, 0f), new Vector2(940f, 1300f));
            RectTransform c = card.rectTransform;
            TextMeshProUGUI title = builder.Caption("Title", c, Middle, new Vector2(0f, 520f), new Vector2(860f, 120f), 92f, colors.Primary, false);
            title.text = "AJUSTES";
            Vector2 size = new Vector2(720f, 130f);
            (Button music, _) = builder.PillButton("Music", c, Middle, new Vector2(0f, 270f), size, colors.Primary, "MÚSICA", 48);
            (Button sound, _) = builder.PillButton("Sound", c, Middle, new Vector2(0f, 100f), size, colors.Primary, "SOM", 48);
            (Button vibration, _) = builder.PillButton("Vibration", c, Middle, new Vector2(0f, -70f), size, colors.Primary, "VIBRAÇÃO", 48);
            (Button calibrate, _) = builder.PillButton("Calibrate", c, Middle, new Vector2(0f, -240f), size, HeroPaint, "CALIBRAR", 48);
            (Button privacy, _) = builder.PillButton("Privacy", c, Middle, new Vector2(0f, -390f), new Vector2(520f, 90f), colors.Ink, "PRIVACIDADE", 36);
            (Button back, _) = builder.PillButton("Back", c, Middle, new Vector2(0f, -540f), new Vector2(520f, 110f), colors.Ink, "VOLTAR", 44);

            var screen = root.gameObject.AddComponent<SettingsScreen>();
            var serialized = new SerializedObject(screen);
            serialized.FindProperty("page").objectReferenceValue = page.gameObject;
            serialized.FindProperty("musicButton").objectReferenceValue = music;
            serialized.FindProperty("soundButton").objectReferenceValue = sound;
            serialized.FindProperty("vibrationButton").objectReferenceValue = vibration;
            serialized.FindProperty("calibrateButton").objectReferenceValue = calibrate;
            serialized.FindProperty("privacyButton").objectReferenceValue = privacy;
            serialized.FindProperty("backButton").objectReferenceValue = back;
            serialized.FindProperty("onColor").colorValue = colors.Primary;
            serialized.FindProperty("offColor").colorValue = colors.Unavailable;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            page.gameObject.SetActive(false);
            return screen;
        }

        // ---- the shop -----------------------------------------------------------------------------------------------------
        private static ShopScreen ShopPage(UiBuilder builder, UiBuilder.Skin skin, RectTransform root, Sprite[] hats)
        {
            UiRoleColors colors = builder.Colors;
            RectTransform content = builder.MenuPage("Shop", root, 0.72f, out RectTransform page);
            Image card = builder.Card("Card", content, Middle, new Vector2(0f, 0f), new Vector2(940f, 1560f));
            RectTransform c = card.rectTransform;
            TMP_Text coins = builder.ResourceCapsule("Coins", "Amount", c, Middle, new Vector2(-250f, 705f), new Vector2(380f, 100f), 52f);
            Image portrait = HatPicture(c, hats[0], new Vector2(0f, 455f), new Vector2(300f, 380f));
            (Button wraps, _) = builder.PillButton("Wraps", c, Middle, new Vector2(-190f, 215f), new Vector2(340f, 110f), colors.Primary, "FAIXAS", 44);
            (Button hatsTab, _) = builder.PillButton("Hats", c, Middle, new Vector2(190f, 215f), new Vector2(340f, 110f), colors.Primary, "CHAPÉUS", 44);

            var slots = new Button[ShopScreen.Slots];
            var names = new TMP_Text[ShopScreen.Slots];
            var states = new TMP_Text[ShopScreen.Slots];
            var swatches = new Image[ShopScreen.Slots];
            Sprite circle = Circle();
            for (int i = 0; i < slots.Length; i++)
            {
                var at = new Vector2(i % 2 == 0 ? -215f : 215f, 50f - 180f * (i / 2));
                (slots[i], names[i]) = builder.PillButton("Slot " + (i + 1), c, Middle, at, new Vector2(400f, 150f), HeroPaint, "-", 40);
                RectTransform label = names[i].rectTransform;
                label.anchoredPosition += new Vector2(30f, 28f);
                TextMeshProUGUI state = builder.Caption("State", slots[i].transform, Middle, new Vector2(30f, -36f), new Vector2(300f, 50f),
                    34f, colors.Ink, false);
                state.raycastTarget = false;
                states[i] = state;
                swatches[i] = UiBuilder.Image("Swatch", slots[i].transform, circle, Middle, new Vector2(-150f, 0f), new Vector2(64f, 64f), Color.white);
                swatches[i].raycastTarget = false;
                ClayUi.AddInkLine(swatches[i], StageArt.Ink, 4f);
            }

            TextMeshProUGUI message = builder.Caption("Message", c, Middle, new Vector2(0f, -625f), new Vector2(860f, 70f), 40f, colors.Ink, true);
            (Button back, _) = builder.PillButton("Back", c, Middle, new Vector2(0f, -700f), new Vector2(520f, 110f), colors.Ink, "VOLTAR", 44);

            var screen = root.gameObject.AddComponent<ShopScreen>();
            var serialized = new SerializedObject(screen);
            serialized.FindProperty("page").objectReferenceValue = page.gameObject;
            serialized.FindProperty("coins").objectReferenceValue = coins;
            serialized.FindProperty("message").objectReferenceValue = message;
            serialized.FindProperty("portrait").objectReferenceValue = portrait;
            serialized.FindProperty("wrapsTab").objectReferenceValue = wraps;
            serialized.FindProperty("hatsTab").objectReferenceValue = hatsTab;
            Fill(serialized.FindProperty("slots"), slots);
            Fill(serialized.FindProperty("slotNames"), names);
            Fill(serialized.FindProperty("slotStates"), states);
            Fill(serialized.FindProperty("swatches"), swatches);
            Fill(serialized.FindProperty("hatPortraits"), hats);
            serialized.FindProperty("backButton").objectReferenceValue = back;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            page.gameObject.SetActive(false);
            return screen;
        }
    }
}
