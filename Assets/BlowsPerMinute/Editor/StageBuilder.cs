using System;
using System.Collections.Generic;
using JungleDegree.StudioCast;
using JungleDegree.StudioCast.Editor;
using JungleDegree.StudioKit.Ads;
using JungleDegree.StudioKit.DeviceRun;
using JungleDegree.StudioKit.Editor;
using JungleDegree.StudioKit.RhythmAudio;
using JungleDegree.StudioKit.RhythmInput;
using JungleDegree.StudioKit.Toon;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace JungleDegree.BlowsPerMinute.Editor
{
    /// <summary>
    /// The stage scene (L.2, the fight of L.3), rebuilt from data every time: the ring and its lights
    /// (Tools/blender/palco.py), the opponents and their rigs (Tools/blender/rebite.py, pistao.py), the warm-up's bag
    /// (Tools/blender/saco.py), the hero's hands (the studio cast, C.1) in the wraps, the crowd of the cast's stickers on the
    /// bleachers, the HUD and the result and warm-up pages, the songs and effects (Tools/audio/faixa_rebite.py) and the
    /// fight's director that runs it all on the audio clock. Layout and colours are the approved art sheet's
    /// (Tools/arte/ficha_arte.py, decision D2). Called by <see cref="ProjectSetup.Configure"/>; nothing here runs in the game.
    /// </summary>
    public static class StageBuilder
    {
        public const string CastFolder = "Assets/BlowsPerMinute/Cast";
        public const string AudioFolder = "Assets/BlowsPerMinute/Audio";
        public const int Voices = 6;

        public static readonly Color Arena = new Color32(0x17, 0x14, 0x2A, 0xFF);
        public static readonly Vector3 Eyes = new Vector3(0f, 0.45f, -0.95f);
        public static readonly Vector3 FlashCentre = new Vector3(0f, 0.47f, -0.36f);
        public static readonly Vector3 BagPivot = new Vector3(0f, 2.3f, 0.9f);
        public static readonly Vector3 KeyForward = new Vector3(3f, -6f, 4f);
        public static readonly Vector3 WidePosition = new Vector3(-2.2f, 2.2f, -3.6f);
        public static readonly Vector3 WideTarget = new Vector3(0f, 0.5f, 1.0f);
        public const float EyeFieldOfView = 62f;

        /// <summary>How far (degrees) the eye looks up on a 9:16 screen, so the tallest opponent's head clears the panels.</summary>
        public const float EyeShortLift = 4f;
        public const float WideFieldOfView = 40f;
        public const float SheetAspect = 9f / 16f;

        public const float OpponentOutline = 0.02f;

        /// <summary>How much of the rehearsing fist's colour ignores the light: bright enough to warn, shaded enough to have volume.</summary>
        private const float FistGlowEmission = 0.5f;
        public const float RingOutline = 0.01f;
        public const float HandOutline = 0.004f;

        // The bleachers (the art sheet's rows, its frame: x across, y away from the hero, z up): row depth, bench top,
        // figures, half width, light.
        public static readonly (float y, float z, int count, float half, float light)[] CrowdRows =
        {
            (2.75f, 0.15f, 13, 2.9f, 1.0f), (3.25f, 0.4f, 15, 3.4f, 1.0f), (3.75f, 0.65f, 17, 3.9f, 0.82f),
            (4.25f, 0.9f, 19, 4.4f, 0.62f), (4.75f, 1.15f, 21, 4.9f, 0.45f),
        };

        public static readonly string[] CrowdPaints = { "4fc46a", "ff46a0", "4c78f0", "ffb13d", "1e9e8c", "b06cf0", "f05a4c", "38b6d8" };

        public static CastOrder Order => new CastOrder
        {
            Hats = new[] { BibopziHats.All[0].Id },
            StickerFolder = CastFolder,
            HandsFolder = CastFolder + "/Hands",
        };

        public static void Build()
        {
            if (!StageHud.HasTextMeshPro)
            {
                throw new InvalidOperationException("TextMesh Pro's essential resources are missing (run Configure Project)");
            }

            // A new scene first: opening one unloads unused assets, which would leave the ones made before it stale.
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            // Then the font: baking its atlas refreshes the asset database, which would leave assets made before it stale.
            UiBuilder.Skin skin = StageHud.Skin();
            SongDefinition[] fightSongs = Array.ConvertAll(Opponents.All, spec => SongImport.Import(spec.Song));
            SongDefinition warmUpSong = SongImport.Import(SongImport.WarmUpSong);
            FightSounds sounds = Sounds();
            Cast cast = BibopziCast.Build(Order);
            List<string> castProblems = BibopziCast.Problems(Order);
            if (castProblems.Count > 0)
            {
                throw new InvalidOperationException("cast: " + string.Join("; ", castProblems));
            }

            ToonVinylLook look = StageArt.Look();
            for (int i = 0; i < Opponents.All.Length; i++)
            {
                Opponent(Opponents.All[i], fightSongs[i]);
            }

            AssetDatabase.SaveAssets();
            look = AssetDatabase.LoadAssetAtPath<ToonVinylLook>(StageArt.LookPath);

            RenderSettings.fog = false;
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = Color.black;

            var boot = new GameObject("Boot", typeof(StageBoot), typeof(DeviceQuality), typeof(AudioListener));
            Light key = KeyLight();
            var lookObject = new GameObject("Look", typeof(ToonVinylLookApplier));
            Set(lookObject.GetComponent<ToonVinylLookApplier>(), ("look", look), ("keyLight", key));
            ToonVinylLookApplier.ApplyGlobally(look, key);

            int layers = warmUpSong.Layers.Length;
            foreach (SongDefinition song in fightSongs)
            {
                layers = Math.Max(layers, song.Layers.Length);
            }

            StageBeat beat = Beat(layers);
            RingLights lights = Ring(key);
            var roster = new OpponentRig[Opponents.All.Length];
            for (int i = 0; i < roster.Length; i++)
            {
                roster[i] = OpponentRig(Opponents.All[i]);
                roster[i].gameObject.SetActive(i == 0);
            }
            (HeroHands hands, Camera eyeCamera) = Hero(cast);
            Camera wideCamera = Camera("Ring Camera", WideFieldOfView);
            wideCamera.transform.position = WidePosition;
            wideCamera.transform.LookAt(WideTarget);
            wideCamera.enabled = false;
            CrowdBeat crowd = Crowd(cast);
            MeshRenderer flash = Piece("Flash", null, "palco_clarao", StageArt.Vinyl("Flash", Color.white, true), null);
            flash.transform.position = FlashCentre;
            flash.enabled = false;
            BagRig bag = Bag();
            StageHud.Screens screens = StageHud.Build(skin);
            var input = new GameObject("Gestures", typeof(GestureInput));
            var deviceRun = new GameObject("Device Run", typeof(DeviceRunRecorder)); // the farm's measure; off on a normal launch

            AdsFlow adsFlow = Ads(beat);

            var director = new GameObject("Fight", typeof(FightDirector));
            var fight = director.GetComponent<FightDirector>();
            Set(fight, ("beat", beat), ("gestures", input.GetComponent<GestureInput>()), ("hands", hands),
                ("bag", bag), ("lights", lights), ("crowd", crowd), ("trailView", screens.Trail), ("flash", flash), ("eyeCamera", eyeCamera),
                ("wideCamera", wideCamera), ("hud", screens.Hud), ("result", screens.Result), ("guide", screens.Guide), ("menu", screens.Menu), ("pauseScreen", screens.Pause), ("settingsScreen", screens.Settings), ("shop", screens.Shop),
                ("uiInput", screens.UiInput), ("warmUpSong", warmUpSong),
                ("deviceRun", deviceRun.GetComponent<DeviceRunRecorder>()), ("ads", adsFlow));
            SetSounds(fight, sounds);
            var fighters = new SerializedObject(fight);
            Fill(fighters.FindProperty("roster"), roster);
            fighters.ApplyModifiedPropertiesWithoutUndo();
            Set(boot.GetComponent<StageBoot>(), ("deviceRun", deviceRun.GetComponent<DeviceRunRecorder>()));
            boot.transform.SetAsFirstSibling();

            EditorSceneManager.SaveScene(scene, ProjectSetup.ScenePath);
            AssetDatabase.SaveAssets();
        }

        // ---- ads (L.7) ----------------------------------------------------------------------------------------------------
        // The ad units asset stays empty on purpose: empty means Google's public test units, so no AdMob unit id of ours (real
        // or another game's) is ever in the build. The real ids come with the store release, from the user's own account.
        private const string AdUnitsPath = SongImport.DataFolder + "/AdUnits.asset";

        private static AdsFlow Ads(StageBeat beat)
        {
            ProjectSetup.EnsureFolder(SongImport.DataFolder);
            var units = AssetDatabase.LoadAssetAtPath<AdUnitSettings>(AdUnitsPath);
            if (units == null)
            {
                units = ScriptableObject.CreateInstance<AdUnitSettings>();
                AssetDatabase.CreateAsset(units, AdUnitsPath);
            }

            var go = new GameObject("Ads", typeof(RewardedAdService), typeof(InterstitialAdService), typeof(AdsFlow));
            var rewarded = go.GetComponent<RewardedAdService>();
            var interstitial = go.GetComponent<InterstitialAdService>();
            var flow = go.GetComponent<AdsFlow>();
            Set(rewarded, ("units", units));
            Set(interstitial, ("units", units));
            Set(flow, ("beat", beat), ("rewarded", rewarded), ("interstitial", interstitial));
            return flow;
        }

        // ---- sound --------------------------------------------------------------------------------------------------------
        private static FightSounds Sounds()
        {
            return new FightSounds
            {
                parry = SongImport.Effect("Aparada"),
                dodge = SongImport.Effect("Esquiva"),
                hit = SongImport.Effect("Golpe"),
                counter = SongImport.Effect("Contra"),
                fury = SongImport.Effect("Furia"),
                compasso = SongImport.Effect("Compasso"),
                gong = SongImport.Effect("Gongo"),
                knockOut = SongImport.Effect("Nocaute"),
                victory = SongImport.Effect("Vitoria"),
                defeat = SongImport.Effect("Derrota"),
                rehearsal = Array.ConvertAll(RehearsalSounds, SongImport.Effect),
            };
        }

        /// <summary>The rehearsal's effect of each kind, in the order of <see cref="FightKind"/> (D9).</summary>
        private static readonly string[] RehearsalSounds = { "EnsaioReto", "EnsaioCima", "EnsaioEsquerda", "EnsaioDireita", "EnsaioBaixo", "EnsaioFinta" };

        private static void SetSounds(FightDirector director, FightSounds sounds)
        {
            var serialized = new SerializedObject(director);
            SerializedProperty property = serialized.FindProperty("sounds");
            property.FindPropertyRelative("parry").objectReferenceValue = sounds.parry;
            property.FindPropertyRelative("dodge").objectReferenceValue = sounds.dodge;
            property.FindPropertyRelative("hit").objectReferenceValue = sounds.hit;
            property.FindPropertyRelative("counter").objectReferenceValue = sounds.counter;
            property.FindPropertyRelative("fury").objectReferenceValue = sounds.fury;
            property.FindPropertyRelative("compasso").objectReferenceValue = sounds.compasso;
            property.FindPropertyRelative("gong").objectReferenceValue = sounds.gong;
            property.FindPropertyRelative("knockOut").objectReferenceValue = sounds.knockOut;
            property.FindPropertyRelative("victory").objectReferenceValue = sounds.victory;
            property.FindPropertyRelative("defeat").objectReferenceValue = sounds.defeat;
            Fill(property.FindPropertyRelative("rehearsal"), sounds.rehearsal);
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static StageBeat Beat(int layerCount)
        {
            var go = new GameObject("Music", typeof(StageBeat));
            ScheduledAudio first = Deck(go.transform, "Deck 1", layerCount);
            ScheduledAudio second = Deck(go.transform, "Deck 2", layerCount); // the next pass of a looping song (T48)

            var beat = go.GetComponent<StageBeat>();
            var stage = new SerializedObject(beat);
            stage.FindProperty("scheduledAudio").objectReferenceValue = first;
            stage.FindProperty("loopAudio").objectReferenceValue = second;
            stage.ApplyModifiedPropertiesWithoutUndo();
            return beat;
        }

        private static ScheduledAudio Deck(Transform parent, string name, int layerCount)
        {
            var go = new GameObject(name, typeof(ScheduledAudio));
            go.transform.SetParent(parent, false);
            var layers = new UnityEngine.Object[layerCount];
            for (int i = 0; i < layerCount; i++)
            {
                layers[i] = Source(go.transform, "Layer " + (i + 1));
            }

            var voices = new UnityEngine.Object[Voices];
            for (int i = 0; i < voices.Length; i++)
            {
                voices[i] = Source(go.transform, "Voice " + (i + 1));
            }

            var scheduled = go.GetComponent<ScheduledAudio>();
            var serialized = new SerializedObject(scheduled);
            Fill(serialized.FindProperty("layers"), layers);
            Fill(serialized.FindProperty("voices"), voices);
            serialized.FindProperty("holdAfterBackground").boolValue = false;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return scheduled;
        }

        private static AudioSource Source(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(AudioSource));
            go.transform.SetParent(parent, false);
            var source = go.GetComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = false;
            source.spatialBlend = 0f;
            return source;
        }

        // ---- light and cameras --------------------------------------------------------------------------------------------
        private static Light KeyLight()
        {
            var go = new GameObject("Key Light", typeof(Light));
            go.transform.rotation = Quaternion.LookRotation(KeyForward.normalized, Vector3.up);
            var light = go.GetComponent<Light>();
            light.type = LightType.Directional;
            light.shadows = LightShadows.None;
            return light;
        }

        private static Camera Camera(string name, float fieldOfView, float shortLift = 0f)
        {
            var go = new GameObject(name, typeof(Camera));
            var camera = go.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Arena;
            camera.fieldOfView = fieldOfView;
            camera.nearClipPlane = 0.02f;
            camera.farClipPlane = 30f;
            camera.allowHDR = false;
            camera.allowMSAA = false;
            // The art sheet framed its shots at 9:16 with this vertical angle; phones keep its width (taller shows more).
            var width = go.AddComponent<ConstantWidthCamera>();
            width.Set(ConstantWidthCamera.HorizontalFor(fieldOfView, SheetAspect), shortLift);
            return camera;
        }

        // ---- the ring -----------------------------------------------------------------------------------------------------
        private static RingLights Ring(Light key)
        {
            var ring = new GameObject("Ring", typeof(RingLights));
            Material outline = StageArt.Outline("RingInk", RingOutline);
            Piece("Ringue", ring.transform, "palco_ringue", StageArt.Vinyl("Ring", Color.white, false, 0.1f), outline);
            Piece("Lona", ring.transform, "palco_lona", StageArt.Vinyl("Canvas", Color.white, false, 0.1f), null);
            Color poolFull = StageArt.Brighten(StageArt.Canvas, 1.1f, 0.06f);
            Color poolHalf = StageArt.Brighten(StageArt.Canvas, 1.04f, 0.02f);
            Color lampHalf = StageArt.Lamp * 0.72f;
            lampHalf.a = 1f;
            Color haloFull = StageArt.Desaturate(StageArt.Lamp, 0.8f, 0.55f);
            MeshRenderer pool = Piece("Poca", ring.transform, "palco_poca", StageArt.Vinyl("Pool", poolFull, false, 0.1f), null);
            MeshRenderer lamps = Piece("Lampadas", ring.transform, "palco_lampadas", StageArt.Vinyl("Lamps", StageArt.Lamp, true), null);
            MeshRenderer halos = Piece("Halos", ring.transform, "palco_halos", StageArt.Vinyl("Halos", haloFull, true), null);

            var lights = ring.GetComponent<RingLights>();
            var serialized = new SerializedObject(lights);
            SerializedProperty pulsing = serialized.FindProperty("pulsing");
            (Renderer renderer, Color half, Color full)[] entries =
            {
                (lamps, lampHalf, StageArt.Lamp), (pool, poolHalf, poolFull), (halos, StageArt.LampBody, haloFull),
            };
            pulsing.arraySize = entries.Length;
            for (int i = 0; i < entries.Length; i++)
            {
                SerializedProperty entry = pulsing.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("renderer").objectReferenceValue = entries[i].renderer;
                entry.FindPropertyRelative("half").colorValue = entries[i].half;
                entry.FindPropertyRelative("full").colorValue = entries[i].full;
            }

            serialized.FindProperty("keyLight").objectReferenceValue = key;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return lights;
        }

        /// <summary>A renderer of one model file, with the ink outline as a second material when given.</summary>
        private static MeshRenderer Piece(string name, Transform parent, string file, Material surface, Material outline)
        {
            var go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(parent, false);
            go.GetComponent<MeshFilter>().sharedMesh = StageArt.Mesh(file);
            return Dress(go.GetComponent<MeshRenderer>(), surface, outline);
        }

        private static MeshRenderer Dress(MeshRenderer renderer, Material surface, Material outline)
        {
            renderer.sharedMaterials = outline == null ? new[] { surface } : new[] { surface, outline };
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            return renderer;
        }

        // ---- the opponent -------------------------------------------------------------------------------------------------
        private static void Opponent(OpponentSpec spec, SongDefinition fightSong)
        {
            StageArt.Rig rig = StageArt.ReadRig(spec);
            ProjectSetup.EnsureFolder("Assets/BlowsPerMinute/Data");
            var definition = AssetDatabase.LoadAssetAtPath<OpponentDefinition>(spec.AssetPath);
            if (definition == null)
            {
                definition = ScriptableObject.CreateInstance<OpponentDefinition>();
                AssetDatabase.CreateAsset(definition, spec.AssetPath);
            }

            StageArt.Pose guard = rig.PoseNamed("guard");
            string[] pieces = Array.ConvertAll(guard.rotations, turn => turn.piece);
            var poses = new OpponentDefinition.Pose[OpponentDefinition.PoseCount];
            for (int i = 0; i < poses.Length; i++)
            {
                poses[i] = Pose(rig.PoseNamed(OpponentDefinition.PoseNames[i]), pieces);
            }

            StageArt.Damage[] damage = rig.damage ?? Array.Empty<StageArt.Damage>();
            var stages = new OpponentDefinition.DamageStage[damage.Length];
            for (int i = 0; i < stages.Length; i++)
            {
                stages[i] = new OpponentDefinition.DamageStage
                {
                    lifeBelow = damage[i].lifeBelow,
                    pieces = damage[i].pieces,
                    angry = damage[i].angry,
                };
            }

            definition.SetLook(spec.DisplayName, pieces, poses, stages);
            definition.SetFight(spec.Parry, spec.Dodge, spec.Life, spec.Stamina, spec.WindUpBeats, spec.StrikeDamage, spec.StaminaPerDodge);
            definition.SetSong(fightSong);
            string problem = definition.Validate();
            if (problem != null)
            {
                throw new InvalidOperationException("opponent: " + problem);
            }

            EditorUtility.SetDirty(definition);
        }

        private static OpponentDefinition.Pose Pose(StageArt.Pose pose, string[] pieces)
        {
            var rotations = new Quaternion[pieces.Length];
            for (int i = 0; i < pieces.Length; i++)
            {
                StageArt.Turn turn = Array.Find(pose.rotations, t => t.piece == pieces[i])
                    ?? throw new InvalidOperationException(pose.name + " does not turn " + pieces[i]);
                rotations[i] = new Quaternion(turn.rotation[0], turn.rotation[1], turn.rotation[2], turn.rotation[3]);
            }

            return new OpponentDefinition.Pose { standAt = pose.standAt, sink = pose.sink, rotations = rotations };
        }

        private static OpponentRig OpponentRig(OpponentSpec spec)
        {
            StageArt.Rig rig = StageArt.ReadRig(spec);
            OpponentDefinition definition = FightCharts.Load(spec);
            string id = spec.Id;
            string[] fistGlows = { id + "FistGlowRight", id + "FistGlowLeft" }; // by OpponentRig.SideOf
            var root = new GameObject(id, typeof(OpponentRig));
            root.transform.position = new Vector3(0f, 0f, definition.PoseOf(OpponentPose.Guard).standAt);
            root.transform.rotation = Quaternion.Euler(0f, 180f, 0f);

            Material body = StageArt.Vinyl(id, Color.white, false, 0.15f);
            Material glow = StageArt.Vinyl(id + "Glow", Color.white, true);
            Material eyes = StageArt.Vinyl(id + "Eyes", definition.EyeIdle, true);
            Material fistGlow = StageArt.Vinyl(id + "FistGlow", AnswerLook.ColorOf(Answer.Parry), false);
            fistGlow.SetFloat("_ToonEmission", FistGlowEmission); // bright, with the volume of a lit glove
            Material ink = StageArt.Outline(id + "Ink", OpponentOutline);
            var made = new Dictionary<string, Transform>();
            foreach (StageArt.Piece piece in rig.pieces)
            {
                bool glows = piece.name == id + "Halo" || piece.name == id + "Sparks";
                bool lit = piece.name == id + "Eyes";
                bool rehearses = Array.IndexOf(fistGlows, piece.name) >= 0;
                Transform parent = string.IsNullOrEmpty(piece.parent) ? root.transform : made[piece.parent];
                MeshRenderer renderer = Piece(piece.name, parent, piece.file,
                    lit ? eyes : rehearses ? fistGlow : glows ? glow : body, lit || glows ? null : ink);
                renderer.enabled = !rehearses;
                Vector3 parentPivot = string.IsNullOrEmpty(piece.parent) ? Vector3.zero : rig.PieceNamed(piece.parent).Pivot;
                renderer.transform.localPosition = piece.Pivot - parentPivot;
                made[piece.name] = renderer.transform;
            }

            Piece("Sombra", root.transform, "palco_sombra", StageArt.Vinyl("Shadow", Color.white, false, 0f), null);

            var movers = new UnityEngine.Object[definition.MovingPieces.Length];
            for (int i = 0; i < movers.Length; i++)
            {
                movers[i] = made[definition.MovingPieces[i]];
            }

            // The damage pieces, hidden until their stage (the rig shows them as the life falls).
            var damagePieces = new List<UnityEngine.Object>();
            var damageStageOf = new List<int>();
            for (int stage = 0; stage < definition.DamageStageCount; stage++)
            {
                foreach (string name in definition.DamageStageAt(stage).pieces)
                {
                    var renderer = made[name].GetComponent<Renderer>();
                    renderer.enabled = false;
                    damagePieces.Add(renderer);
                    damageStageOf.Add(stage);
                }
            }

            // The armor (the boss's scrap, T40): the rig lists it; worn from the start, it falls away in the pause.
            var armorPieces = new List<UnityEngine.Object>();
            foreach (string name in rig.armor ?? Array.Empty<string>())
            {
                armorPieces.Add(made[name].GetComponent<Renderer>());
            }

            var opponent = root.GetComponent<OpponentRig>();
            var serialized = new SerializedObject(opponent);
            Fill(serialized.FindProperty("armorPieces"), armorPieces.ToArray());
            Fill(serialized.FindProperty("damagePieces"), damagePieces.ToArray());
            SerializedProperty stageOf = serialized.FindProperty("damageStageOf");
            stageOf.arraySize = damageStageOf.Count;
            for (int i = 0; i < damageStageOf.Count; i++)
            {
                stageOf.GetArrayElementAtIndex(i).intValue = damageStageOf[i];
            }

            serialized.FindProperty("sparks").objectReferenceValue = made.TryGetValue(id + "Sparks", out Transform spark)
                ? spark.GetComponent<Renderer>() : null;
            serialized.FindProperty("definition").objectReferenceValue = definition;
            serialized.FindProperty("root").objectReferenceValue = root.transform;
            Fill(serialized.FindProperty("movingPieces"), movers);
            serialized.FindProperty("head").objectReferenceValue = made[id + "Head"];
            serialized.FindProperty("eyes").objectReferenceValue = made[id + "Eyes"].GetComponent<Renderer>();
            serialized.FindProperty("halo").objectReferenceValue = made[id + "Halo"].GetComponent<Renderer>();
            serialized.FindProperty("steam").objectReferenceValue = made[id + "Steam"].GetComponent<Renderer>();
            Fill(serialized.FindProperty("fistGlows"), Array.ConvertAll(fistGlows, name => (UnityEngine.Object)made[name].GetComponent<Renderer>()));
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return opponent;
        }

        // ---- the hero -----------------------------------------------------------------------------------------------------
        // The art sheet's poses (eye space: +Z ahead, +Y up; the right arm, the left one mirrored).
        private static readonly HeroHands.ArmPose Guard = Arm(new Vector3(0.075f, -0.165f, 0.42f), new Vector3(-0.12f, 0.9f, 0.3f),
            new Vector3(1.0f, 0.25f, -0.45f), 0f);

        private static readonly HeroHands.ArmPose ParryRight = Arm(new Vector3(0.01f, -0.07f, 0.44f), new Vector3(-0.85f, 0.42f, 0.32f),
            new Vector3(0.15f, 0.3f, -1.0f), 22f);

        // The jab reaches up and in toward the opponent's chin, the elbow low under the view.
        private static readonly HeroHands.ArmPose JabRight = Arm(new Vector3(0.05f, -0.05f, 0.5f), new Vector3(-0.1f, 0.55f, 0.85f),
            new Vector3(0.25f, 0.85f, -0.45f), 4f);

        private static HeroHands.ArmPose Arm(Vector3 wrist, Vector3 along, Vector3 back, float bend)
        {
            return new HeroHands.ArmPose { wrist = wrist, along = along.normalized, back = back.normalized, bend = bend };
        }

        private static HeroHands.ArmPose Shifted(HeroHands.ArmPose pose, Vector3 by)
        {
            pose.wrist += by;
            return pose;
        }

        private static (HeroHands hands, Camera camera) Hero(Cast cast)
        {
            var hero = new GameObject("Hero", typeof(HeroHands));
            hero.transform.position = Eyes;
            var head = new GameObject("Head");
            head.transform.SetParent(hero.transform, false);
            Camera camera = Camera("Eye Camera", EyeFieldOfView, EyeShortLift);
            camera.transform.SetParent(head.transform, false);
            camera.tag = "MainCamera";

            Material wraps = StageArt.Wraps();
            Material ink = StageArt.Outline("HeroInk", HandOutline);
            Transform forearmRight = HandPiece("Forearm Right", hero.transform, cast.Hands.ForearmRight, wraps, ink);
            Transform handRight = HandPiece("Hand Right", forearmRight, cast.Hands.HandRight, wraps, ink);
            Transform forearmLeft = HandPiece("Forearm Left", hero.transform, cast.Hands.ForearmLeft, wraps, ink);
            Transform handLeft = HandPiece("Hand Left", forearmLeft, cast.Hands.HandLeft, wraps, ink);

            var hands = hero.GetComponent<HeroHands>();
            var serialized = new SerializedObject(hands);
            serialized.FindProperty("cameraPivot").objectReferenceValue = head.transform;
            serialized.FindProperty("forearmRight").objectReferenceValue = forearmRight;
            serialized.FindProperty("handRight").objectReferenceValue = handRight;
            serialized.FindProperty("forearmLeft").objectReferenceValue = forearmLeft;
            serialized.FindProperty("handLeft").objectReferenceValue = handLeft;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            var guard = new HeroHands.Pose { right = Guard, left = Guard };
            // The dodge: the head leaves to the left and rolls; the arms follow it a little (the left one given unmirrored).
            var dodge = new HeroHands.Pose
            {
                headOffset = new Vector3(-0.16f, -0.03f, 0f),
                roll = -12f,
                right = Shifted(Guard, new Vector3(0.025f, 0f, 0f)),
                left = Shifted(Guard, new Vector3(0.02f, -0.012f, 0f)),
            };
            // The duck: the head drops under the strike and the guard comes up a little to cover it.
            var duck = new HeroHands.Pose
            {
                headOffset = new Vector3(0f, -0.15f, 0.02f),
                right = Shifted(Guard, new Vector3(-0.01f, 0.025f, 0f)),
                left = Shifted(Guard, new Vector3(-0.01f, 0.022f, 0f)),
            };
            // The hop: the eyes rise over the sweep and the guard stays a little below, at the chest.
            var hop = new HeroHands.Pose
            {
                headOffset = new Vector3(0f, 0.12f, -0.01f),
                right = Shifted(Guard, new Vector3(0f, -0.03f, 0f)),
                left = Shifted(Guard, new Vector3(0f, -0.028f, 0f)),
            };
            var parry = new HeroHands.Pose { right = ParryRight, left = Shifted(Guard, new Vector3(0f, -0.02f, -0.03f)) };
            // The jab: the right fist shoots out at the opponent's chin, the left one stays up.
            var jab = new HeroHands.Pose
            {
                headOffset = new Vector3(0.015f, 0f, 0.03f),
                right = JabRight,
                left = Shifted(Guard, new Vector3(0.01f, 0.01f, -0.02f)),
            };
            // The recoil: the head knocked back and rolled a little, the guard pulled in to the face.
            var recoil = new HeroHands.Pose
            {
                headOffset = new Vector3(0.02f, 0.025f, -0.06f),
                roll = 5f,
                right = Shifted(Guard, new Vector3(-0.015f, 0.03f, -0.07f)),
                left = Shifted(Guard, new Vector3(-0.01f, 0.035f, -0.07f)),
            };
            hands.SetPoses(new HeroHands.PoseSet { guard = guard, dodge = dodge, duck = duck, hop = hop, parry = parry, jab = jab, recoil = recoil });
            if (!hands.Prepare())
            {
                throw new InvalidOperationException("hero hands: missing pieces");
            }

            hands.Show(default, 0f); // saved in the guard
            EditorUtility.SetDirty(hands);
            return (hands, camera);
        }

        private static Transform HandPiece(string name, Transform parent, Mesh mesh, Material surface, Material outline)
        {
            var go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(parent, false);
            go.GetComponent<MeshFilter>().sharedMesh = mesh ?? throw new InvalidOperationException("the cast has no " + name);
            Dress(go.GetComponent<MeshRenderer>(), surface, outline);
            return go.transform;
        }

        // ---- the warm-up's bag ---------------------------------------------------------------------------------------------
        private static BagRig Bag()
        {
            MeshRenderer bag = Piece("Saco", null, "saco_pancada", StageArt.Vinyl("Bag", Color.white, false, 0.2f),
                StageArt.Outline("BagInk", OpponentOutline));
            bag.transform.position = BagPivot;
            var rig = bag.gameObject.AddComponent<BagRig>();
            bag.gameObject.SetActive(false);
            return rig;
        }

        // ---- the crowd ----------------------------------------------------------------------------------------------------
        private static CrowdBeat Crowd(Cast cast)
        {
            var go = new GameObject("Crowd", typeof(BibopziStage), typeof(CrowdBeat));
            var stage = new SerializedObject(go.GetComponent<BibopziStage>());
            stage.FindProperty("figureMesh").objectReferenceValue = cast.Shapes[0].Sticker;
            stage.FindProperty("figureMaterial").objectReferenceValue = cast.Sticker;
            SerializedProperty figures = stage.FindProperty("figures");
            int total = 0;
            foreach ((float y, float z, int count, float half, float light) row in CrowdRows)
            {
                total += row.count;
            }

            figures.arraySize = total;
            int k = 0;
            foreach ((float y, float z, int count, float half, float light) in CrowdRows)
            {
                for (int i = 0; i < count; i++, k++)
                {
                    float x = -half + 2f * half * i / (count - 1) + (i % 2 == 1 ? 0.06f : -0.04f);
                    Color paint = StageArt.Desaturate(StageArt.Hex(CrowdPaints[k % CrowdPaints.Length]), 0.55f, 0.85f * light);
                    SerializedProperty figure = figures.GetArrayElementAtIndex(k);
                    figure.FindPropertyRelative("position").vector3Value = new Vector3(x, z, y);
                    figure.FindPropertyRelative("yaw").floatValue = 180f + Mathf.Atan2(x, 6f) * 0.6f * Mathf.Rad2Deg;
                    figure.FindPropertyRelative("pose").enumValueIndex = (int)BibopziStage.Pose.Stand;
                    figure.FindPropertyRelative("size").floatValue = 1f;
                    figure.FindPropertyRelative("tint").colorValue = paint;
                }
            }

            stage.ApplyModifiedPropertiesWithoutUndo();
            var crowd = go.GetComponent<CrowdBeat>();
            Set(crowd, ("stage", go.GetComponent<BibopziStage>()));
            string problem = go.GetComponent<BibopziStage>().Validate();
            if (problem != null)
            {
                throw new InvalidOperationException("crowd: " + problem);
            }

            return crowd;
        }

        // ---- serialized wiring --------------------------------------------------------------------------------------------
        private static void Set(UnityEngine.Object target, params (string property, UnityEngine.Object value)[] references)
        {
            var serialized = new SerializedObject(target);
            foreach ((string property, UnityEngine.Object value) in references)
            {
                SerializedProperty found = serialized.FindProperty(property)
                    ?? throw new InvalidOperationException(target.GetType().Name + " has no " + property);
                found.objectReferenceValue = value;
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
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
