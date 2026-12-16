using System.Collections.Generic;
using JungleDegree.BlowsPerMinute.Editor;
using JungleDegree.StudioKit.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.BlowsPerMinute.Tests
{
    /// <summary>The menu, the settings and the shop (L.8): the saved settings, the catalogue's looks and the grid on the four formats.</summary>
    public sealed class ScreensTests
    {
        [Test]
        public void TheSettingsRoundTripAndRefuseWhatIsNotTheirs()
        {
            var settings = new GameSettings { Music = false, Sound = true };
            Assert.AreEqual("BPS1|0|1", settings.Write());
            GameSettings back = GameSettings.TryRead(settings.Write());
            Assert.IsNotNull(back);
            Assert.IsFalse(back.Music);
            Assert.IsTrue(back.Sound);

            foreach (string bad in new[] { null, "", "BPS2|1|1", "BPS1|1", "BPS1|2|1", "BPS1|1|x", "BPS1|1|1|1", new string('7', 40) })
            {
                Assert.IsNull(GameSettings.TryRead(bad), "refused: " + bad);
            }
        }

        [Test]
        public void EveryWrapHasItsColourAndEveryHatItsPortrait()
        {
            Assert.AreEqual(ShopCatalog.Wraps.Length, ShopCatalog.WrapColors.Length);
            Assert.LessOrEqual(ShopCatalog.Wraps.Length, ShopScreen.Slots);
            Assert.LessOrEqual(ShopCatalog.Hats.Length, ShopScreen.Slots);
            foreach (ShopItem hat in ShopCatalog.Hats)
            {
                Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<Sprite>(StageHud.ShopFolder + "/Hat_" + hat.Id + ".png"), hat.Id);
                Assert.LessOrEqual(hat.Name.Split(' ').Length, 2, "a button holds two words: " + hat.Name);
            }
        }

        [Test]
        public void TheNewPagesKeepTheGridOnTheFourFormats()
        {
            EditorSceneManager.OpenScene(ProjectSetup.ScenePath, OpenSceneMode.Single);
            var problems = new List<string>();
            var canvases = new HashSet<Canvas>();
            Single<FightHud>().ShowPlates(false); // the HUD's plates (the pause button among them) belong to the fight alone
            foreach (Component screen in new Component[] { Single<MenuScreen>(), Single<SettingsScreen>(), Single<ShopScreen>(), Single<ResultScreen>(), Single<PauseScreen>() })
            {
                Canvas canvas = screen.GetComponentInParent<Canvas>();
                Assert.IsNotNull(canvas, screen.GetType().Name);
                canvases.Add(canvas);
                canvas.renderMode = RenderMode.WorldSpace;
                var scaler = canvas.GetComponent<CanvasScaler>();
                if (scaler != null)
                {
                    scaler.enabled = false;
                }

                var page = new SerializedObject(screen).FindProperty("page").objectReferenceValue as GameObject;
                Assert.IsNotNull(page, screen.GetType().Name);
                for (int shape = 0; shape < ScreenFit.Heights.Length; shape++)
                {
                    var rect = (RectTransform)canvas.transform;
                    rect.localScale = Vector3.one;
                    rect.sizeDelta = new Vector2(ScreenFit.Width, ScreenFit.Heights[shape]);
                    Canvas.ForceUpdateCanvases();
                    page.SetActive(true);
                    string where = screen.GetType().Name + " " + ScreenFit.ShapeNames[shape];
                    ScreenFit.CheckButtons(rect, where, problems);
                    ScreenFit.CheckGrid(rect, where, problems);
                    page.SetActive(false);
                }
            }

            Assert.IsEmpty(problems, string.Join("\n", problems));
        }

        private static T Single<T>() where T : Object
        {
            T[] found = Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            Assert.AreEqual(1, found.Length, typeof(T).Name);
            return found[0];
        }
    }
}
