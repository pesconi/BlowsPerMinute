using System;
using JungleDegree.StudioKit.Rhythm;
using UnityEngine;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>The opponent's poses, in the order of <see cref="OpponentDefinition.Poses"/> (the model script's names).</summary>
    public enum OpponentPose
    {
        Guard = 0,
        WindUp = 1,
        Strike = 2,
        HookWindUp = 3,
        Hook = 4,
        HookWindUpMirror = 5,
        HookMirror = 6,
        Hurt = 7,
        Dazed = 8,
        OverheadWindUp = 9,
        Overhead = 10,
        LowWindUp = 11,
        Low = 12,
    }

    /// <summary>
    /// One opponent as data (rule 11). Its look: the name on the HUD, the eye colours (cold in guard, hot in the wind-up)
    /// and its poses, each where the figure stands (metres from the ring's centre toward its corner, along +Z) and one local
    /// rotation per moving piece of its rig, in the order of <see cref="MovingPieces"/>; the Editor writes them from the
    /// model script's rig (Tools/blender/rebite.py). Its fight (GDD 2.4, 3.3, 3.5 and 4.2): how early the wind-up shows,
    /// the timing windows of a parry and of a dodge, how much a strike hurts the hero, its life and stamina, what each
    /// defence costs it, what the counter and the fury take from it, and its song (the chart is in the song).
    /// </summary>
    [CreateAssetMenu(menuName = "BlowsPerMinute/Opponent", fileName = "Opponent")]
    public sealed class OpponentDefinition : ScriptableObject
    {
        public const int PoseCount = 13;

        /// <summary>The model script's pose names, in the order of <see cref="OpponentPose"/>.</summary>
        public static readonly string[] PoseNames =
            {
            "guard", "wind", "punch", "hook_wind", "hook", "hook_wind_mirror", "hook_mirror", "hurt", "dazed", "over_wind", "over",
            "low_wind", "low",
        };

        [Serializable]
        public struct Pose
        {
            [Tooltip("Metres from the ring's centre to where the figure stands (the strike lunges toward the hero).")]
            public float standAt;
            [Tooltip("Metres the figure drops below its stance (the crouch of a low sweep).")]
            public float sink;
            [Tooltip("Local rotation of each moving piece, in the order of the moving pieces.")]
            public Quaternion[] rotations;
        }

        /// <summary>
        /// A look of damage (L.4a): below this fraction of its life the opponent shows these extra rigid pieces (loose
        /// plates, open wires, sparks, angry brows), and from an angry stage on its idle eyes burn in the angry colour. It
        /// changes nothing in the fight: a damaged opponent is not weaker (the model script writes the stages).
        /// </summary>
        [Serializable]
        public struct DamageStage
        {
            [Range(0.05f, 0.95f)] public float lifeBelow;
            [Tooltip("Names of the rig's damage pieces this stage adds (the earlier stages' stay).")]
            public string[] pieces;
            public bool angry;
        }

        /// <summary>Timing windows of one answer, half-widths in milliseconds (GDD 2.4).</summary>
        [Serializable]
        public struct Windows
        {
            [Range(10, 200)] public int perfectMs;
            [Range(10, 300)] public int goodMs;
            [Tooltip("Beyond good and up to here an answer is early or late: it uses up the strike and lets it land.")]
            [Range(10, 400)] public int outerMs;

            public Windows(int perfect, int good, int outer)
            {
                perfectMs = perfect;
                goodMs = good;
                outerMs = outer;
            }

            public bool IsValid => perfectMs > 0 && perfectMs <= goodMs && goodMs <= outerMs && outerMs <= 400;

            public HitWindows ToHitWindows() => HitWindows.FromMilliseconds(perfectMs, goodMs, outerMs);
        }

        /// <summary>
        /// Decision D9: how much of each phrase the opponent rehearses in the rehearsal bars before it. The first
        /// <see cref="wholePhrases"/> phrases are rehearsed whole (999: all of them, the henchmen); after them each phrase
        /// shows its first <see cref="strikesAfter"/> strikes, <see cref="fewerEachPhrase"/> fewer every phrase (never
        /// under none): the boss rehearses less and less.
        /// </summary>
        [Serializable]
        public struct RehearsalRule
        {
            public const int All = 999;

            [Range(0, All)] public int wholePhrases;
            [Range(0, 16)] public int strikesAfter;
            [Range(0, 16)] public int fewerEachPhrase;

            public RehearsalRule(int whole, int after, int fewer)
            {
                wholePhrases = whole;
                strikesAfter = after;
                fewerEachPhrase = fewer;
            }

            public bool IsValid => wholePhrases >= 0 && wholePhrases <= All && strikesAfter >= 0 && strikesAfter <= 16
                                   && fewerEachPhrase >= 0 && fewerEachPhrase <= 16;

            /// <summary>How many of its <paramref name="inPhrase"/> strikes the phrase number <paramref name="phrase"/> rehearses.</summary>
            public int StrikesFor(int phrase, int inPhrase)
            {
                if (phrase < wholePhrases)
                {
                    return inPhrase;
                }

                int shown = strikesAfter - (phrase - wholePhrases) * fewerEachPhrase;
                return Math.Max(0, Math.Min(inPhrase, shown));
            }
        }

        [Header("Look")]
        [SerializeField] private string displayName = "";
        [SerializeField] private Color eyeIdle = new Color32(0x7F, 0xD3, 0xEE, 0xFF);
        [SerializeField] private Color eyeHot = new Color32(0xFF, 0xC8, 0x3A, 0xFF);
        [Tooltip("The idle eyes from an angry damage stage on.")]
        [SerializeField] private Color eyeAngry = new Color32(0xFF, 0x5A, 0x2E, 0xFF);
        [Tooltip("L.4c: the colour of a strike to parry (a tap), shown by the rehearsal's fist, the timing ring and the HUD's sign. Green: apart from the wind-up's yellow and orange heat, and from the dodge's blue (also for the common colour blindness).")]
        [SerializeField] private Color parryColor = new Color32(0x2F, 0xCB, 0x5B, 0xFF);
        [Tooltip("L.4c: the colour of a strike to dodge (a swipe), the same three places. Deep blue: the dark side of the pair.")]
        [SerializeField] private Color dodgeColor = new Color32(0x4F, 0x5B, 0xFF, 0xFF);
        [Tooltip("Names of the rig's moving pieces, in the order of every pose's rotations.")]
        [SerializeField] private string[] movingPieces = Array.Empty<string>();
        [Tooltip("One pose per OpponentPose, in its order.")]
        [SerializeField] private Pose[] poses = Array.Empty<Pose>();
        [Tooltip("The damage looks, from the first (most life) to the last.")]
        [SerializeField] private DamageStage[] damageStages = Array.Empty<DamageStage>();

        [Header("Fight")]
        [SerializeField] private SongDefinition song;
        [Tooltip("Beats between the start of the wind-up and the hit (GDD 3.3: never under 300 ms at the song's tempo).")]
        [SerializeField, Range(0.25f, 2f)] private float windUpBeats = 1f;
        [Tooltip("D9: how much of each phrase it rehearses (henchmen everything; the boss less and less).")]
        [SerializeField] private RehearsalRule rehearsal = new RehearsalRule(RehearsalRule.All, 0, 0);
        [Tooltip("Beats before the hit when the timing ring appears over the fist (it closes on the beat).")]
        [SerializeField, Range(1f, 4f)] private float ringBeats = 2f;
        [SerializeField] private Windows parry = new Windows(45, 90, 150);
        [SerializeField] private Windows dodge = new Windows(60, 130, 180);
        [Tooltip("A hook is dodged by a swipe to either side (the first opponents); off: only away from it (GDD 2.3).")]
        [SerializeField] private bool dodgeEitherSide = true;
        [Tooltip("A swipe is judged this long after its touch-down (the dodge happens after the finger meets the glass).")]
        [SerializeField, Range(0, 120)] private int swipeLeadMs = 40;
        [Tooltip("Half hearts a strike that lands takes from the hero.")]
        [SerializeField, Range(1, 8)] private int strikeDamage = 1;
        [SerializeField, Range(1, 1000)] private int life = 160;
        [Tooltip("Defences that bring it to lethargy if they come before the pause (GDD 3.5: about 70% of them).")]
        [SerializeField, Range(1, 200)] private int stamina = 30;
        [SerializeField, Range(0, 20)] private int staminaPerDodge = 1;
        [SerializeField, Range(0, 20)] private int staminaPerParry = 1;
        [SerializeField, Range(0, 100)] private int counterDamage = 3;
        [SerializeField, Range(0, 100)] private int counterDamagePerfect = 4;
        [SerializeField, Range(0, 100)] private int furyDamage = 3;
        [SerializeField, Range(0, 100)] private int furyDamagePerfect = 4;

        public string DisplayName => displayName;
        public Color EyeIdle => eyeIdle;
        public Color EyeHot => eyeHot;
        public Color EyeAngry => eyeAngry;
        public Color ParryColor => parryColor;
        public Color DodgeColor => dodgeColor;

        /// <summary>The colour of the answer a strike asks: one per action, the single source of the rehearsal, the ring and the sign.</summary>
        public Color ColorOf(FightKind kind) => FightKinds.IsParry(kind) ? parryColor : dodgeColor;
        public RehearsalRule Rehearsal => rehearsal;
        public float RingBeats => ringBeats;
        public int DamageStageCount => damageStages.Length;
        public DamageStage DamageStageAt(int index) => damageStages[index];
        public string[] MovingPieces => movingPieces;
        public Pose PoseOf(OpponentPose pose) => poses[(int)pose];
        public SongDefinition Song => song;
        public float WindUpBeats => windUpBeats;
        public Windows Parry => parry;
        public Windows Dodge => dodge;
        public AnswerRules AnswerRules => new AnswerRules(dodgeEitherSide, swipeLeadMs / 1000d);

        /// <summary>How many damage stages a life fraction has reached (0: undamaged).</summary>
        public int DamageReached(float lifeFraction)
        {
            int reached = 0;
            while (reached < damageStages.Length && lifeFraction <= damageStages[reached].lifeBelow)
            {
                reached++;
            }

            return reached;
        }

        /// <summary>True when the stages reached include an angry one.</summary>
        public bool AngryAt(int reached)
        {
            for (int i = 0; i < reached && i < damageStages.Length; i++)
            {
                if (damageStages[i].angry)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>The fight's numbers, for the referee (pure logic).</summary>
        public FightTuning Tuning => new FightTuning(strikeDamage, life, stamina, staminaPerDodge, staminaPerParry, counterDamage,
            counterDamagePerfect, furyDamage, furyDamagePerfect);

        /// <summary>Fills the look (the Editor's builder; nothing calls it at run time).</summary>
        public void SetLook(string name, string[] pieces, Pose[] posesInOrder, DamageStage[] damage)
        {
            displayName = name;
            movingPieces = pieces;
            poses = posesInOrder;
            damageStages = damage ?? Array.Empty<DamageStage>();
        }

        /// <summary>Sets the fight's numbers that differ between opponents (the Editor's builder).</summary>
        public void SetFight(Windows parryWindows, Windows dodgeWindows, int lifePoints, int staminaPoints)
        {
            parry = parryWindows;
            dodge = dodgeWindows;
            life = lifePoints;
            stamina = staminaPoints;
        }

        /// <summary>Sets the song (the Editor's builder).</summary>
        public void SetSong(SongDefinition fightSong)
        {
            song = fightSong;
        }

        /// <summary>Null when the data can drive a rig and a fight, otherwise what is wrong.</summary>
        public string Validate()
        {
            if (string.IsNullOrWhiteSpace(displayName))
            {
                return "no name";
            }

            if (movingPieces == null || movingPieces.Length == 0)
            {
                return "no moving pieces";
            }

            if (poses == null || poses.Length != PoseCount)
            {
                return "not one pose per OpponentPose";
            }

            foreach (Pose pose in poses)
            {
                if (pose.rotations == null || pose.rotations.Length != movingPieces.Length)
                {
                    return "a pose does not have one rotation per moving piece";
                }

                foreach (Quaternion q in pose.rotations)
                {
                    float norm = q.x * q.x + q.y * q.y + q.z * q.z + q.w * q.w;
                    if (float.IsNaN(norm) || Mathf.Abs(norm - 1f) > 1e-3f)
                    {
                        return "a pose rotation is not a unit quaternion";
                    }
                }

                if (float.IsNaN(pose.standAt) || pose.standAt < 0f || pose.standAt > 3f)
                {
                    return "a pose stands outside the ring";
                }

                if (float.IsNaN(pose.sink) || pose.sink < 0f || pose.sink > 0.5f)
                {
                    return "a pose sinks too deep";
                }
            }

            for (int i = 0; i < damageStages.Length; i++)
            {
                DamageStage stage = damageStages[i];
                if (!(stage.lifeBelow > 0f && stage.lifeBelow < 1f) || (i > 0 && stage.lifeBelow >= damageStages[i - 1].lifeBelow))
                {
                    return "the damage stages must come at falling life fractions between 0 and 1";
                }

                if (stage.pieces == null || stage.pieces.Length == 0 || Array.Exists(stage.pieces, string.IsNullOrWhiteSpace))
                {
                    return "a damage stage names no pieces";
                }
            }

            if (swipeLeadMs < 0 || swipeLeadMs > AnswerRules.MaxSwipeLeadSeconds * 1000d)
            {
                return "the swipe's lead is out of range";
            }

            if (!rehearsal.IsValid || float.IsNaN(ringBeats) || ringBeats < 1f || ringBeats > 4f)
            {
                return "the rehearsal rule or the ring's lead is out of range";
            }

            if (!parry.IsValid || !dodge.IsValid)
            {
                return "the windows must be 0 < perfect <= good <= outer <= 400 ms";
            }

            if (song == null)
            {
                return "no song";
            }

            string songProblem = song.Validate();
            if (songProblem != null)
            {
                return "song: " + songProblem;
            }

            if (windUpBeats * 60d / song.BeatsPerMinute < 0.3d)
            {
                return "the wind-up shows less than 300 ms before the hit";
            }

            return Tuning.Validate();
        }
    }
}
