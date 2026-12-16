using UnityEngine;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// The opponent on the stage: rigid pieces moved by code (no skeleton). <see cref="Show"/> blends the definition's
    /// poses in a fixed order (guard, the wind-up of the kind being wound up, the strike of the kind being thrown, the hurt
    /// recoil of a counter or a fury blow), over a body that is never still (<see cref="OpponentBody"/>, L.7f: it sways on
    /// the beat, breathes, lowers its guard as it tires, staggers into its exhaustion and out of it), lights the eyes from
    /// cold to hot with the halo behind them (dim when dazed), puffs the steam and squashes the figure a little on every beat
    /// (volume kept). Since
    /// L.4a it also shows the definition's damage stages for the life left (<see cref="ShowDamage"/>: extra rigid pieces,
    /// sparks crackling on the beats, angry eyes and a steady smoke). Since L.4b (D9) it rehearses
    /// (<see cref="ShowRehearsal"/>): the fist that will throw a kind lights in the rehearsal's colour and swells a little,
    /// and the arm sketches a third of its wind-up, with the eyes left cold. Allocates nothing per call; the eyes and each
    /// fist's glow get their own material once.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class OpponentRig : MonoBehaviour
    {
        [SerializeField] private OpponentDefinition definition;
        [Tooltip("The figure's root (its feet), moved along +Z of the stage to where the pose stands.")]
        [SerializeField] private Transform root;
        [Tooltip("The moving pieces, in the order of the definition's.")]
        [SerializeField] private Transform[] movingPieces = System.Array.Empty<Transform>();
        [SerializeField] private Transform head;
        [SerializeField] private Renderer eyes;
        [SerializeField] private Renderer halo;
        [SerializeField] private Renderer steam;
        [Tooltip("The damage pieces, hidden until their stage.")]
        [SerializeField] private Renderer[] damagePieces = System.Array.Empty<Renderer>();
        [Tooltip("The boss's armor (T40): extra rigid pieces shown until the pause, when they fall away. Empty for the others.")]
        [SerializeField] private Renderer[] armorPieces = System.Array.Empty<Renderer>();
        [Tooltip("The stage (0 the first) each damage piece comes with, in the order of the pieces.")]
        [SerializeField] private int[] damageStageOf = System.Array.Empty<int>();
        [Tooltip("Among the damage pieces, the sparks: they crackle on the beats instead of staying on.")]
        [SerializeField] private Renderer sparks;
        [Tooltip("The rehearsal's glow over each fist, by SideOf (0 the figure's right, 1 its left); hidden until lit.")]
        [SerializeField] private Renderer[] fistGlows = System.Array.Empty<Renderer>();
        [Tooltip("How far the rehearsal sketches the wind-up (0..1 of it).")]
        [SerializeField, Range(0f, 1f)] private float rehearsalSketch = 0.3f;
        [Tooltip("How much a lit fist's glow swells (scale at full light).")]
        [SerializeField, Range(1f, 1.5f)] private float rehearsalSwell = 1.12f;
        [Tooltip("How much the figure squashes on a beat (fraction of its height).")]
        [SerializeField, Range(0f, 0.1f)] private float beatSquash = 0.025f;
        [Tooltip("How far the head nods on a beat (degrees).")]
        [SerializeField, Range(0f, 10f)] private float beatNod = 3f;
        [Tooltip("Degrees the head is kicked to the side by a fury blow, alternating left and right.")]
        [SerializeField, Range(0f, 40f)] private float blowKick = 14f;
        [Tooltip("How far the dazed head rolls side to side (degrees).")]
        [SerializeField, Range(0f, 20f)] private float dazedRoll = 8f;
        [Tooltip("How far the armor drops before it is gone (metres).")]
        [SerializeField, Range(0f, 3f)] private float armorFall = 1.8f;

        private static readonly int TintColor = Shader.PropertyToID("_TintColor");
        private Material eyeMaterial;
        private readonly Material[] fistMaterials = new Material[2];
        private readonly FightKind[] litKind = new FightKind[2];
        // Kept from load: the first read of a component's transform creates its managed wrapper (24 bytes), which would
        // otherwise happen mid-fight, at the first rehearsal of the fist not yet touched.
        private readonly Transform[] fistTransforms = new Transform[2];
        private Vector3 fistScale;
        private Transform[] armorTransforms;
        private Vector3[] armorHomes;
        private float armorFallen = -1f;
        private Quaternion rootTurn;
        private float rehearsal;
        private FightKind rehearsalKind;
        private Vector3 haloScale;
        private Vector3 steamScale;
        private Vector3 sparksScale;
        private bool sparksFromDamage;
        private int damage;
        private bool angry;
        private bool ready;

        public OpponentDefinition Definition => definition;

        /// <summary>The wind-up pose of a strike kind (the hooks come from the side of the arm that throws them).</summary>
        public static OpponentPose WindUpOf(FightKind kind)
        {
            switch (kind)
            {
                case FightKind.FromLeft:
                    return OpponentPose.HookWindUp;
                case FightKind.FromRight:
                    return OpponentPose.HookWindUpMirror;
                case FightKind.Overhead:
                    return OpponentPose.OverheadWindUp;
                case FightKind.Low:
                    return OpponentPose.LowWindUp;
                default:
                    return OpponentPose.WindUp;
            }
        }

        /// <summary>The strike pose of a strike kind.</summary>
        public static OpponentPose StrikeOf(FightKind kind)
        {
            switch (kind)
            {
                case FightKind.FromLeft:
                    return OpponentPose.Hook;
                case FightKind.FromRight:
                    return OpponentPose.HookMirror;
                case FightKind.Overhead:
                    return OpponentPose.Overhead;
                case FightKind.Low:
                    return OpponentPose.Low;
                case FightKind.Feint:
                    // The feint never lands: the arm goes back to the guard where a strike would snap out.
                    return OpponentPose.Guard;
                default:
                    return OpponentPose.Strike;
            }
        }

        private void Awake()
        {
            string problem = definition == null ? "no definition" : definition.Validate();
            if (problem == null && (root == null || head == null || eyes == null || halo == null || steam == null
                || movingPieces.Length != definition.MovingPieces.Length || damagePieces.Length != damageStageOf.Length
                || System.Array.IndexOf(damagePieces, null) >= 0 || System.Array.IndexOf(armorPieces, null) >= 0
                || fistGlows.Length != 2
                || System.Array.IndexOf(fistGlows, null) >= 0))
            {
                problem = "the rig's pieces do not match the definition";
            }

            if (problem != null)
            {
                Debug.LogError("[Stage] opponent: " + problem, this);
                enabled = false;
                return;
            }

            eyeMaterial = eyes.material;
            for (int i = 0; i < fistGlows.Length; i++)
            {
                fistMaterials[i] = fistGlows[i].material;
                fistMaterials[i].SetColor(TintColor, AnswerLook.ColorOf(FightKind.Straight));
                litKind[i] = FightKind.Straight;
                fistGlows[i].enabled = false;
                fistTransforms[i] = fistGlows[i].transform;
            }

            armorTransforms = new Transform[armorPieces.Length];
            armorHomes = new Vector3[armorPieces.Length];
            for (int i = 0; i < armorPieces.Length; i++)
            {
                armorTransforms[i] = armorPieces[i].transform;
                armorHomes[i] = armorTransforms[i].localPosition;
            }

            rootTurn = root.localRotation;
            fistScale = fistTransforms[0].localScale;
            haloScale = halo.transform.localScale;
            steamScale = steam.transform.localScale;
            sparksScale = sparks != null ? sparks.transform.localScale : Vector3.one;
            ready = true;
            damage = -1;
            ShowDamage(0);
            ShowArmor(0f);
            Show(default, 0f, 0f, 0f, 0f, 0d);
        }

        private void OnDestroy()
        {
            if (eyeMaterial != null)
            {
                Destroy(eyeMaterial);
            }

            for (int i = 0; i < fistMaterials.Length; i++)
            {
                if (fistMaterials[i] != null)
                {
                    Destroy(fistMaterials[i]);
                }
            }
        }

        /// <summary>The fist a kind strikes with (0 the figure's right: straight, overhead, hook from the left; 1 its left).</summary>
        public static int SideOf(FightKind kind) => kind == FightKind.FromRight ? 1 : 0;

        /// <summary>
        /// The rehearsal for the next <see cref="Show"/> (D9): how lit (0..1) the fist that throws <paramref name="kind"/>
        /// is; 0 is no rehearsal.
        /// </summary>
        public void ShowRehearsal(float glow, FightKind kind)
        {
            rehearsal = Mathf.Clamp01(glow);
            rehearsalKind = kind;
            if (!ready)
            {
                return;
            }

            int lit = SideOf(kind);
            for (int i = 0; i < fistGlows.Length; i++)
            {
                float amount = i == lit ? rehearsal : 0f;
                bool visible = amount > 0.01f;
                if (fistGlows[i].enabled != visible)
                {
                    fistGlows[i].enabled = visible;
                }

                if (visible)
                {
                    if (litKind[i] != kind)
                    {
                        litKind[i] = kind;
                        fistMaterials[i].SetColor(TintColor, AnswerLook.ColorOf(kind));
                    }

                    fistTransforms[i].localScale = fistScale * Mathf.Lerp(1f, rehearsalSwell, amount);
                }
            }
        }

        /// <summary>Whether this opponent wears armor that falls away (the boss, T40).</summary>
        public bool HasArmor => armorPieces.Length > 0;

        /// <summary>The armor on (0), falling off piece by piece (in between) or gone (1); only a change touches the pieces.</summary>
        public void ShowArmor(float fallen)
        {
            fallen = Mathf.Clamp01(fallen);
            if (!ready || armorPieces.Length == 0 || fallen == armorFallen)
            {
                return;
            }

            armorFallen = fallen;
            int count = armorPieces.Length;
            for (int i = 0; i < count; i++)
            {
                // Each piece lets go a little after the one before it and they all take half of the time to drop.
                float start = 0.5f * i / count;
                float drop = Mathf.Clamp01((fallen - start) / 0.5f);
                bool visible = drop < 1f;
                if (armorPieces[i].enabled != visible)
                {
                    armorPieces[i].enabled = visible;
                }

                Vector3 down = armorTransforms[i].parent.InverseTransformVector(new Vector3(0f, -armorFall * drop * drop, 0f));
                armorTransforms[i].localPosition = armorHomes[i] + down;
            }
        }

        /// <summary>Shows the damage stages reached (0: none); only a change touches the renderers.</summary>
        public void ShowDamage(int reached)
        {
            if (!ready || reached == damage)
            {
                return;
            }

            damage = reached;
            angry = definition.AngryAt(reached);
            for (int i = 0; i < damagePieces.Length; i++)
            {
                bool visible = damageStageOf[i] < reached;
                if (damagePieces[i].enabled != visible)
                {
                    damagePieces[i].enabled = visible;
                }
            }

            sparksFromDamage = sparks != null && sparks.enabled;
        }

        /// <summary>
        /// The figure at a strike motion, a hurt recoil, a dazed slump and its fatigue (0..1 each), the beat's pulse (0..1) and
        /// the song beat (for its sway and its breath). <paramref name="blowSide"/> (−1 / +1, 0 none) is the side a fury blow
        /// kicks the head to and makes the sparks fly while it lasts.
        /// </summary>
        public void Show(StrikeMotion motion, float hurt, float dazed, float fatigue, float pulse, double beat, int blowSide = 0)
        {
            if (!ready)
            {
                return;
            }

            float windUp = Mathf.Clamp01(motion.WindUp);
            float strike = Mathf.Clamp01(motion.Strike);
            hurt = Mathf.Clamp01(hurt);
            dazed = Mathf.Clamp01(dazed);
            OpponentBody body = OpponentBody.At(beat, fatigue, dazed, Mathf.Max(Mathf.Max(windUp, strike), hurt));
            OpponentDefinition.Pose guard = definition.PoseOf(OpponentPose.Guard);
            OpponentDefinition.Pose wind = definition.PoseOf(WindUpOf(motion.WindKind));
            OpponentDefinition.Pose hit = definition.PoseOf(StrikeOf(motion.StrikeKind));
            OpponentDefinition.Pose recoil = definition.PoseOf(OpponentPose.Hurt);
            OpponentDefinition.Pose slump = definition.PoseOf(OpponentPose.Dazed);
            OpponentDefinition.Pose sketch = definition.PoseOf(WindUpOf(rehearsalKind));
            float sketched = rehearsalSketch * rehearsal * (1f - windUp) * (1f - strike);
            for (int i = 0; i < movingPieces.Length; i++)
            {
                Quaternion q = Quaternion.Slerp(guard.rotations[i], slump.rotations[i], body.Droop);
                q = Quaternion.Slerp(q, sketch.rotations[i], sketched);
                q = Quaternion.Slerp(q, wind.rotations[i], windUp);
                q = Quaternion.Slerp(q, hit.rotations[i], strike);
                movingPieces[i].localRotation = Quaternion.Slerp(q, recoil.rotations[i], hurt);
            }

            float standAt = Mathf.Lerp(guard.standAt, slump.standAt, body.Droop);
            standAt = Mathf.Lerp(standAt, sketch.standAt, sketched);
            standAt = Mathf.Lerp(standAt, wind.standAt, windUp);
            standAt = Mathf.Lerp(standAt, hit.standAt, strike);
            standAt = Mathf.Lerp(standAt, recoil.standAt, hurt);
            float sink = Mathf.Lerp(guard.sink, slump.sink, body.Droop);
            sink = Mathf.Lerp(sink, sketch.sink, sketched);
            sink = Mathf.Lerp(sink, wind.sink, windUp);
            sink = Mathf.Lerp(sink, hit.sink, strike);
            sink = Mathf.Lerp(sink, recoil.sink, hurt);
            root.localPosition = new Vector3(body.ShiftX, -sink, standAt);
            root.localRotation = rootTurn * Quaternion.Euler(body.Lean, blowSide * 6f * hurt, body.Roll);
            float squashY = (1f - beatSquash * Mathf.Clamp01(pulse) * (1f - dazed)) * (1f + body.Swell);
            float squashXZ = 1f / Mathf.Sqrt(squashY);
            root.localScale = new Vector3(squashXZ, squashY, squashXZ);
            float sway = dazed * dazedRoll * Mathf.Sin((float)(beat * System.Math.PI * 0.5d));
            head.localRotation = Quaternion.Euler(beatNod * pulse * (1f - dazed), blowSide * blowKick * hurt, sway);

            float heat = Mathf.Max(windUp, strike) * (1f - dazed);
            Color idle = angry ? definition.EyeAngry : definition.EyeIdle;
            Color cold = Color.Lerp(idle, idle * 0.35f, Mathf.Max(dazed, 0.4f * Mathf.Clamp01(fatigue)));
            eyeMaterial.SetColor(TintColor, Color.Lerp(cold, definition.EyeHot, heat));
            ShowScaled(halo, haloScale, angry ? Mathf.Max(heat, 0.55f * (1f - dazed)) : heat);
            // Angry, it fumes: a low puff that swells on every beat.
            float fume = angry ? 0.35f + 0.25f * Mathf.Clamp01(pulse) : 0f;
            ShowScaled(steam, steamScale, Mathf.Max(Mathf.Max(Mathf.Clamp01(motion.Puff), 0.6f * hurt), Mathf.Max(fume, body.Pant)));
            if (sparks != null)
            {
                if (sparksFromDamage)
                {
                    ShowSparks(beat);
                }
                else
                {
                    ShowBlowSparks(hurt, blowSide);
                }
            }
        }

        // The sparks crackle: a burst on each beat and a smaller one on the half beat, turning a little every time.
        private void ShowSparks(double beat)
        {
            double phase = beat * 2d - System.Math.Floor(beat * 2d);
            bool onBeat = ((long)System.Math.Floor(beat * 2d) & 1L) == 0L;
            float burst = (float)(1d - phase / 0.35d);
            float amount = burst > 0f ? burst * (onBeat ? 1f : 0.6f) : 0f;
            Transform t = sparks.transform;
            t.localScale = sparksScale * amount;
            t.localRotation = Quaternion.Euler(0f, 0f, (float)(System.Math.Floor(beat * 2d) * 47d % 360d));
        }

        // A fury blow throws a burst of sparks even where the damage stages have none on show.
        private void ShowBlowSparks(float hurt, int blowSide)
        {
            bool visible = blowSide != 0 && hurt > 0.2f;
            if (sparks.enabled != visible)
            {
                sparks.enabled = visible;
            }

            if (visible)
            {
                Transform t = sparks.transform;
                t.localScale = sparksScale * hurt;
                t.localRotation = Quaternion.Euler(0f, 0f, blowSide * 40f + hurt * 90f);
            }
        }

        private static void ShowScaled(Renderer renderer, Vector3 full, float amount)
        {
            bool visible = amount > 0.01f;
            if (renderer.enabled != visible)
            {
                renderer.enabled = visible;
            }

            if (visible)
            {
                renderer.transform.localScale = full * amount;
            }
        }
    }
}
