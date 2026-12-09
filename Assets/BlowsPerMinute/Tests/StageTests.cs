using System.IO;
using System.Linq;
using JungleDegree.BlowsPerMinute.Editor;
using JungleDegree.StudioCast;
using JungleDegree.StudioKit.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace JungleDegree.BlowsPerMinute.Tests
{
    /// <summary>The stage scene (L.2): its data, its arithmetic and how the built scene is wired.</summary>
    public sealed class StageTests
    {
        private static string ProjectFile(string relative) => Path.Combine(SimpleMeshData.ProjectRoot, relative);

        // ---- the launch argument of the captures --------------------------------------------------------------------
        [Test]
        public void MomentArgumentPicksAKnownMoment()
        {
            Assert.AreEqual(StageMoment.Parry, StageMoments.FromArguments(new[] { "app", "-bpmMoment", "aparada" }, out string error));
            Assert.IsNull(error);
            Assert.AreEqual(StageMoment.Ring, StageMoments.FromArguments(new[] { "-bpmMoment", "ringue" }, out _));
        }

        [TestCase("socos")]
        [TestCase("GUARDA")]
        [TestCase("guarda-guarda-guarda")]
        public void MomentArgumentRefusesAnythingElse(string value)
        {
            Assert.AreEqual(StageMoment.Live, StageMoments.FromArguments(new[] { "-bpmMoment", value }, out string error));
            Assert.IsNotNull(error);
        }

        [Test]
        public void MomentArgumentMissingOrAbsentIsLive()
        {
            Assert.AreEqual(StageMoment.Live, StageMoments.FromArguments(new[] { "-bpmMoment" }, out string error));
            Assert.IsNotNull(error);
            Assert.AreEqual(StageMoment.Live, StageMoments.FromArguments(new[] { "-other" }, out error));
            Assert.IsNull(error);
            Assert.AreEqual(StageMoment.Live, StageMoments.FromArguments(null, out error));
        }

        [Test]
        public void EveryMomentHasAName()
        {
            foreach (StageMoment moment in System.Enum.GetValues(typeof(StageMoment)))
            {
                Assert.IsTrue(StageMoments.TryParse(StageMoments.NameOf(moment), out StageMoment back));
                Assert.AreEqual(moment, back);
            }
        }

        // ---- the rehearsal's arithmetic -------------------------------------------------------------------------------
        [Test]
        public void TheStrikeLandsOnTheBarsLastBeat()
        {
            var timeline = new RehearsalTimeline(4, 1f);
            Assert.AreEqual(3f, timeline.HitBeat);
            Assert.AreEqual(1f, timeline.Strike(timeline.HitBeat), 1e-4f);
            Assert.AreEqual(0f, timeline.Strike(1f), 1e-4f);
            Assert.AreEqual(0f, timeline.WindUp(timeline.HitBeat), 1e-4f);
            Assert.Greater(timeline.WindUp(timeline.HitBeat - 0.5f), 0.5f);
            Assert.AreEqual(1f, timeline.Reaction(timeline.HitBeat), 1e-4f);
            Assert.AreEqual(0f, timeline.Flash(timeline.HitBeat - 0.01f));
            Assert.AreEqual(1f, timeline.Flash(timeline.HitBeat), 1e-4f);
            Assert.AreEqual(0f, timeline.Flash(timeline.HitBeat + RehearsalTimeline.FlashBeats));
        }

        [Test]
        public void TheMomentsStopWhereTheyShow()
        {
            var timeline = new RehearsalTimeline(4, 1f);
            (int bar, float beat) windUp = StageMoments.Instant(StageMoment.WindUp, timeline);
            Assert.Greater(timeline.WindUp(windUp.beat), 0.5f);
            (int bar, float beat) dodge = StageMoments.Instant(StageMoment.Dodge, timeline);
            Assert.AreEqual(0, dodge.bar % 2, "dodges in even bars");
            Assert.Greater(timeline.Reaction(dodge.beat), 0.9f);
            (int bar, float beat) parry = StageMoments.Instant(StageMoment.Parry, timeline);
            Assert.AreEqual(1, parry.bar % 2, "parries in odd bars");
            Assert.Greater(timeline.Flash(parry.beat), 0.5f);
            (int bar, float beat) guard = StageMoments.Instant(StageMoment.Guard, timeline);
            Assert.AreEqual(0f, timeline.WindUp(guard.beat) + timeline.Strike(guard.beat) + timeline.Reaction(guard.beat), 1e-4f);
        }

        [Test]
        public void ThePulseIsFullOnTheBeatAndFallsBeforeTheNext()
        {
            Assert.AreEqual(1f, StageBeat.PulseAt(2.0), 1e-5f);
            Assert.Less(StageBeat.PulseAt(2.95), 0.01f);
            Assert.AreEqual(0.125f, StageBeat.PulseAt(2.5), 1e-4f);
            Assert.AreEqual(0f, StageBeat.PulseAt(-0.5));
        }

        // ---- the models and the rig --------------------------------------------------------------------------------------
        [Test]
        public void EveryModelFileIsTheScriptsOwn()
        {
            string[] files = Directory.GetFiles(ProjectFile(StageArt.ModelData), "*.json")
                .Where(f => Path.GetFileName(f) != StageArt.RigFile).ToArray();
            Assert.That(files.Length, Is.EqualTo(17), "7 stage pieces and 10 opponent pieces");
            foreach (string file in files)
            {
                SimpleMeshData data = SimpleMeshData.Read(StageArt.ModelData + "/" + Path.GetFileName(file));
                CollectionAssert.IsEmpty(data.Problems(StageArt.ScriptFolders), Path.GetFileName(file));
            }
        }

        [Test]
        public void TheRigIsTheScriptsOwnAndComplete()
        {
            StageArt.Rig rig = StageArt.ReadRig();
            CollectionAssert.IsEmpty(StageArt.RigProblems(rig));
            foreach (StageArt.Piece piece in rig.pieces)
            {
                Assert.IsTrue(File.Exists(ProjectFile(StageArt.ModelData + "/" + piece.file + ".json")), piece.file);
            }
        }

        [Test]
        public void TheOpponentIsValidData()
        {
            var definition = AssetDatabase.LoadAssetAtPath<OpponentDefinition>(StageArt.OpponentPath);
            Assert.IsNotNull(definition);
            Assert.IsNull(definition.Validate());
            Assert.AreEqual(StageArt.OpponentName, definition.DisplayName);
            Assert.Greater(definition.Strike.standAt, 0f);
            Assert.Less(definition.Strike.standAt, definition.Guard.standAt, "the strike lunges toward the hero");
        }

        // ---- the scene --------------------------------------------------------------------------------------------------
        [Test]
        public void TheSceneIsWired()
        {
            EditorSceneManager.OpenScene(ProjectSetup.ScenePath, OpenSceneMode.Single);
            MonoBehaviour[] ours =
            {
                Single<StageBoot>(), Single<StageBeat>(), Single<OpponentRig>(), Single<HeroHands>(), Single<RingLights>(),
                Single<CrowdBeat>(), Single<StageRehearsal>(),
            };
            foreach (MonoBehaviour component in ours)
            {
                var serialized = new SerializedObject(component);
                SerializedProperty property = serialized.GetIterator();
                while (property.NextVisible(true))
                {
                    if (property.propertyType == SerializedPropertyType.ObjectReference && property.name != "m_Script")
                    {
                        Assert.IsNotNull(property.objectReferenceValue, component.GetType().Name + "." + property.propertyPath);
                    }
                }
            }

            Assert.AreEqual(1, Object.FindObjectsByType<AudioListener>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length);
            Assert.AreEqual(1, Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length);
            Camera[] cameras = Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            Assert.AreEqual(1, cameras.Count(c => c.enabled), "the eye camera only");
            BibopziStage crowd = Single<BibopziStage>();
            Assert.AreEqual(StageBuilder.CrowdRows.Sum(r => r.count), crowd.FigureCount);
            Assert.IsNull(crowd.Validate());
        }

        [Test]
        public void TheSceneDrawsNothingWithoutInkOrLightData()
        {
            EditorSceneManager.OpenScene(ProjectSetup.ScenePath, OpenSceneMode.Single);
            foreach (MeshRenderer renderer in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                Assert.IsNotNull(renderer.GetComponent<MeshFilter>().sharedMesh, renderer.name);
                foreach (Material material in renderer.sharedMaterials)
                {
                    Assert.IsNotNull(material, renderer.name);
                    Assert.IsTrue(material.shader.isSupported, renderer.name + ": " + material.shader.name);
                }

                Assert.AreEqual(UnityEngine.Rendering.ShadowCastingMode.Off, renderer.shadowCastingMode, renderer.name);
            }
        }

        // ---- sounds, font and the kit's isolation ---------------------------------------------------------------------
        [Test]
        public void TheMusicAndTheFontAreRegistered()
        {
            string register = File.ReadAllText(ProjectFile("docs/licencas.md"));
            foreach (string layer in StageBuilder.MusicLayers)
            {
                StringAssert.Contains(layer + ".wav", register);
                var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(StageBuilder.AudioFolder + "/" + layer + ".wav");
                Assert.IsNotNull(clip, layer);
                Assert.AreEqual(AudioClipLoadType.DecompressOnLoad, clip.loadType, layer);
            }

            StringAssert.Contains("LilitaOne-Regular.ttf", register);
            Assert.IsTrue(File.Exists(ProjectFile(StageHud.FontFolder + "/OFL.txt")));
        }

        [Test]
        public void TheOpponentsNameIsAnIsolationTerm()
        {
            string terms = File.ReadAllText(ProjectFile("Assets/Editor/StudioKitIsolationTerms.txt"));
            StringAssert.Contains("term \\brebite\\b", terms);
        }

        private static T Single<T>() where T : Object
        {
            T[] found = Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            Assert.AreEqual(1, found.Length, typeof(T).Name);
            return found[0];
        }
    }
}
