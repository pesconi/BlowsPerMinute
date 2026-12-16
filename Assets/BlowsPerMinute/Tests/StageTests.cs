using System.Collections.Generic;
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
    /// <summary>The stage scene (L.2, the fight of L.3): its data, its arithmetic and how the built scene is wired.</summary>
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

        [Test]
        public void TheMomentsStopInOrderAndTheResultWaits()
        {
            Assert.Less(StageMoments.BeatOf(StageMoment.Guard), StageMoments.BeatOf(StageMoment.WindUp));
            Assert.Less(StageMoments.BeatOf(StageMoment.WindUp), StageMoments.BeatOf(StageMoment.Parry));
            Assert.Less(StageMoments.BeatOf(StageMoment.Parry), StageMoments.BeatOf(StageMoment.Counter));
            Assert.Less(StageMoments.BeatOf(StageMoment.Counter), StageMoments.BeatOf(StageMoment.Dodge));
            Assert.Less(StageMoments.BeatOf(StageMoment.Dodge), StageMoments.BeatOf(StageMoment.Lethargy));
            Assert.Less(StageMoments.BeatOf(StageMoment.Result), 0d);
            Assert.Less(StageMoments.BeatOf(StageMoment.Live), 0d);
            Assert.IsTrue(StageMoments.InWarmUp(StageMoment.WarmUp));
            Assert.IsTrue(StageMoments.HasFlag(new[] { "app", FightDirector.AutoplayArgument }, FightDirector.AutoplayArgument));
            Assert.IsFalse(StageMoments.HasFlag(null, FightDirector.AutoplayArgument));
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
                .Where(f => !Opponents.All.Any(spec => spec.RigFile == Path.GetFileName(f))).ToArray();
            Assert.That(files.Length, Is.EqualTo(8 + 17 * Opponents.All.Length + 6),
                "7 stage pieces, the bag and per opponent 10 pieces, 5 damage pieces and 2 fist glows; the boss's 6 armor pieces");
            foreach (string file in files)
            {
                SimpleMeshData data = SimpleMeshData.Read(StageArt.ModelData + "/" + Path.GetFileName(file));
                CollectionAssert.IsEmpty(data.Problems(StageArt.ScriptFolders), Path.GetFileName(file));
            }
        }

        private static IEnumerable<string> Ids() => Opponents.All.Select(spec => spec.Id);

        [TestCaseSource(nameof(Ids))]
        public void TheRigIsTheScriptsOwnAndComplete(string id)
        {
            StageArt.Rig rig = StageArt.ReadRig(Opponents.Named(id));
            CollectionAssert.IsEmpty(StageArt.RigProblems(rig));
            Assert.AreEqual(id, rig.name);
            foreach (StageArt.Piece piece in rig.pieces)
            {
                Assert.IsTrue(File.Exists(ProjectFile(StageArt.ModelData + "/" + piece.file + ".json")), piece.file);
            }
        }

        [TestCaseSource(nameof(Ids))]
        public void TheOpponentIsValidData(string id)
        {
            OpponentSpec spec = Opponents.Named(id);
            OpponentDefinition definition = FightCharts.Load(spec);
            Assert.IsNull(definition.Validate());
            Assert.AreEqual(spec.DisplayName, definition.DisplayName);
            Assert.AreEqual(spec.Song, definition.Song.SongName);
            float guard = definition.PoseOf(OpponentPose.Guard).standAt;
            foreach (OpponentPose strike in new[] { OpponentPose.Strike, OpponentPose.Hook, OpponentPose.HookMirror, OpponentPose.Overhead })
            {
                Assert.Greater(definition.PoseOf(strike).standAt, 0f, strike.ToString());
                Assert.Less(definition.PoseOf(strike).standAt, guard, strike + " lunges toward the hero");
            }

            Assert.Greater(definition.PoseOf(OpponentPose.Hurt).standAt, guard, "the hurt recoil steps back");
            Assert.AreEqual(OpponentPose.Hook, OpponentRig.StrikeOf(FightKind.FromLeft));
            Assert.AreEqual(OpponentPose.HookWindUpMirror, OpponentRig.WindUpOf(FightKind.FromRight));
            Assert.AreEqual(OpponentPose.Overhead, OpponentRig.StrikeOf(FightKind.Overhead));
            Assert.AreEqual(OpponentPose.OverheadWindUp, OpponentRig.WindUpOf(FightKind.Overhead));
            foreach (FightKind kind in System.Enum.GetValues(typeof(FightKind)))
            {
                Assert.Less((int)OpponentRig.WindUpOf(kind), OpponentDefinition.PoseCount, kind.ToString());
                Assert.Less((int)OpponentRig.StrikeOf(kind), OpponentDefinition.PoseCount, kind.ToString());
            }

            Assert.AreEqual(System.Enum.GetValues(typeof(OpponentPose)).Length, OpponentDefinition.PoseCount);
            Assert.AreEqual(OpponentDefinition.PoseCount, OpponentDefinition.PoseNames.Length);
        }

        // ---- the scene --------------------------------------------------------------------------------------------------
        [Test]
        public void TheSceneIsWired()
        {
            EditorSceneManager.OpenScene(ProjectSetup.ScenePath, OpenSceneMode.Single);
            MonoBehaviour[] ours =
            {
                Single<StageBoot>(), Single<StageBeat>(), Single<HeroHands>(), Single<RingLights>(),
                Single<CrowdBeat>(), Single<BagRig>(), Single<FightDirector>(), Single<FightHud>(), Single<ResultScreen>(),
                Single<GuideScreen>(), Single<MenuScreen>(), Single<SettingsScreen>(), Single<ShopScreen>(),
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
            Assert.AreEqual(1, Object.FindObjectsByType<JungleDegree.StudioKit.RhythmInput.GestureInput>(FindObjectsInactive.Include,
                FindObjectsSortMode.None).Length);
            Assert.AreEqual(1, Object.FindObjectsByType<UnityEngine.EventSystems.EventSystem>(FindObjectsInactive.Include,
                FindObjectsSortMode.None).Length);
            Assert.AreEqual(1, Object.FindObjectsByType<JungleDegree.StudioKit.DeviceRun.DeviceRunRecorder>(FindObjectsInactive.Include,
                FindObjectsSortMode.None).Length, "the farm's recorder, wired to the director");
            OpponentRig[] roster = Object.FindObjectsByType<OpponentRig>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            Assert.AreEqual(Opponents.All.Length, roster.Length);
            Assert.AreEqual(1, roster.Count(rig => rig.gameObject.activeSelf), "the first of the roster stands in the ring");
            var chosen = new SerializedObject(Single<FightDirector>()).FindProperty("roster");
            CollectionAssert.AreEqual(Opponents.All.Select(spec => spec.Id),
                Enumerable.Range(0, chosen.arraySize).Select(i => ((OpponentRig)chosen.GetArrayElementAtIndex(i).objectReferenceValue).Definition.name));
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
        public void TheSoundsAndTheFontAreRegistered()
        {
            string register = File.ReadAllText(ProjectFile("docs/licencas.md"));
            foreach (string name in Opponents.All.Select(spec => spec.Song).Append(SongImport.WarmUpSong))
            {
                var song = AssetDatabase.LoadAssetAtPath<SongDefinition>(SongImport.AssetPath(name));
                foreach (AudioClip layer in song.Layers)
                {
                    StringAssert.Contains(layer.name + ".wav", register);
                    Assert.AreEqual(AudioClipLoadType.DecompressOnLoad, layer.loadType, layer.name);
                }
            }

            foreach (string file in Directory.GetFiles(ProjectFile(StageBuilder.AudioFolder), "Efeito_*.wav"))
            {
                StringAssert.Contains(Path.GetFileName(file), register);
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
