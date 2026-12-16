using System;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>Where the fight is (L.7f): the opponent attacks, tires out, is open to the player's fury, gets its breath back.</summary>
    public enum FightPhase : byte
    {
        Attack = 0,

        /// <summary>The stamina is spent: it staggers and lowers the guard while the player's blows come up the trail.</summary>
        Exhaustion = 1,

        /// <summary>The player's window: every tap is a blow.</summary>
        Fury = 2,

        /// <summary>It gets its breath and its stamina back; nothing is thrown until it is over.</summary>
        Recovery = 3,
    }

    /// <summary>
    /// The phases of the fight on the song's beats (T51, pure logic): one cycle is planned at a time, with the beat each phase
    /// starts on, and the phases always follow one another in order, one step at a time. Besides the phase it gives the
    /// 0..1 weights every picture and sound of the transition reads, so nothing on the stage changes at once and everything
    /// changes together. Beats past the end of a pass are fine: <see cref="Fold"/> brings them back when the song turns over.
    /// </summary>
    public sealed class FightFlow
    {
        /// <summary>The fury opens and closes this early, so a tap a little ahead of its first beat is a blow too.</summary>
        public const double EarlyBeats = 0.25d;

        /// <summary>Beats the fury's music takes to rise before the fury and to fall after it.</summary>
        public const double MusicRampBeats = 2d;

        private double reached = double.NegativeInfinity;

        public FightPhase Phase { get; private set; }

        /// <summary>True from the moment a cycle is planned until its recovery is over.</summary>
        public bool Planned { get; private set; }

        public int ExhaustionStart { get; private set; }

        public int FuryStart { get; private set; }

        public int FuryEnd { get; private set; }

        public int RecoveryEnd { get; private set; }

        public void Reset()
        {
            Phase = FightPhase.Attack;
            Planned = false;
            ExhaustionStart = FuryStart = FuryEnd = RecoveryEnd = 0;
            reached = double.NegativeInfinity;
        }

        /// <summary>Sets the beats of the next cycle; only while the opponent attacks and none is planned.</summary>
        public void Plan(int exhaustionStart, int furyStart, int furyEnd, int recoveryEnd)
        {
            if (Phase != FightPhase.Attack || Planned)
            {
                throw new InvalidOperationException("A cycle is already planned.");
            }

            if (furyStart <= exhaustionStart || furyEnd <= furyStart || recoveryEnd <= furyEnd)
            {
                throw new ArgumentException("The phases must follow one another, each at least a beat long.");
            }

            ExhaustionStart = exhaustionStart;
            FuryStart = furyStart;
            FuryEnd = furyEnd;
            RecoveryEnd = recoveryEnd;
            Planned = true;
        }

        /// <summary>Takes the next phase when its beat has come; true when it did (call it until it says no).</summary>
        public bool Advance(double beat)
        {
            reached = Math.Max(reached, beat);
            switch (Phase)
            {
                case FightPhase.Attack:
                    return Planned && Enter(FightPhase.Exhaustion, ExhaustionStart);
                case FightPhase.Exhaustion:
                    return Enter(FightPhase.Fury, FuryStart - EarlyBeats);
                case FightPhase.Fury:
                    return Enter(FightPhase.Recovery, FuryEnd - EarlyBeats);
                default:
                    if (!Enter(FightPhase.Attack, RecoveryEnd))
                    {
                        return false;
                    }

                    Planned = false;
                    return true;
            }
        }

        /// <summary>The song turned over: the same instants are <paramref name="beats"/> lower on the new pass.</summary>
        public void Fold(int beats)
        {
            ExhaustionStart -= beats;
            FuryStart -= beats;
            FuryEnd -= beats;
            RecoveryEnd -= beats;
            reached -= beats;
        }

        /// <summary>How spent the opponent's body is: up along the exhaustion, whole in the fury, gone with the recovery.</summary>
        public float Slump(double beat) => Window(beat, ExhaustionStart, FuryStart, FuryEnd, RecoveryEnd);

        /// <summary>The fury's layer of the music and the lights that follow it.</summary>
        public float FuryMusic(double beat) => Window(beat, FuryStart - MusicRampBeats, FuryStart, FuryEnd, FuryEnd + MusicRampBeats);

        /// <summary>How much the trail's target is the fury's: the change happens where no note is.</summary>
        public float FuryWindow(double beat) => Window(beat, FuryStart - 1d, FuryStart - EarlyBeats, FuryEnd - EarlyBeats, FuryEnd + 1d - EarlyBeats);

        /// <summary>How much of its breath (the stamina bar) is back: 0 until the fury ends, 1 at the end of the recovery.</summary>
        public float Breath(double beat) => Up(Math.Max(beat, reached), FuryEnd, RecoveryEnd);

        private bool Enter(FightPhase next, double from)
        {
            if (reached < from)
            {
                return false;
            }

            Phase = next;
            return true;
        }

        // Never behind what was reached: a resume a few beats back does not undo a transition already shown.
        private float Window(double beat, double up, double full, double down, double gone)
        {
            if (RecoveryEnd <= ExhaustionStart)
            {
                return 0f; // no cycle yet in this fight
            }

            double at = Math.Max(beat, reached);
            return Up(at, up, full) * (1f - Up(at, down, gone));
        }

        private static float Up(double beat, double from, double to)
        {
            double t = to > from ? (beat - from) / (to - from) : beat >= to ? 1d : 0d;
            t = t < 0d ? 0d : t > 1d ? 1d : t;
            return (float)(t * t * (3d - 2d * t));
        }
    }
}
