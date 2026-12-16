namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// The moves the fight shows besides the opponent's strikes (pure state on the song beat, decision T10): the hero's
    /// dodge, parry, jab (a counter or a fury blow) and recoil (a strike taken), the opponent's hurt recoil and the slump of
    /// its knock-out (the slump of its exhaustion is a phase of the fight: <see cref="FightFlow"/>), the parry's flash and
    /// the view's shake. Each move is an envelope that rises in <see cref="RiseBeats"/>, holds until its end and falls in
    /// <see cref="FallBeats"/>; the director starts them from the gestures and the referee's notes and reads the weights
    /// every frame. Allocates nothing.
    /// </summary>
    public sealed class FightMotion
    {
        public const float RiseBeats = 0.12f;
        public const float FallBeats = 0.35f;

        /// <summary>A move answered with no strike near still shows this long (beats).</summary>
        public const float BareMoveBeats = 0.3f;

        /// <summary>How long after the strike's beat a defence stays in its pose (beats).</summary>
        public const float HoldAfterHitBeats = 0.2f;

        private struct Envelope
        {
            public double Start;
            public double End;
            public float Power;
            public bool On;

            public float At(double beat)
            {
                if (!On || beat < Start)
                {
                    return 0f;
                }

                return Power * Up(beat, Start, Start + RiseBeats) * (1f - Up(beat, End, End + FallBeats));
            }

            public void Fold(double beats)
            {
                Start -= beats;
                End -= beats;
            }
        }

        private Envelope dodge;
        private Envelope parry;
        private Envelope jabRight;
        private Envelope jabLeft;
        private Envelope recoil;
        private Envelope hurt;
        private Envelope flash;
        private Envelope dazed;

        /// <summary>Side of the last dodge: −1 left, +1 right, 0 a duck or a hop.</summary>
        public int DodgeSide { get; private set; } = -1;

        /// <summary>Side of the last blow the hero landed (−1 / +1, alternating): the way the opponent's head is kicked.</summary>
        public int BlowSide { get; private set; } = 1;

        /// <summary>True when the last dodge was a hop over a low sweep.</summary>
        public bool Hopping { get; private set; }

        /// <summary>Everything back to the guard.</summary>
        public void Clear()
        {
            dodge = parry = jabRight = jabLeft = recoil = hurt = flash = dazed = default;
            DodgeSide = -1;
            BlowSide = 1;
            Hopping = false;
        }

        /// <summary>The song turned over and its beats went back: the moves in progress go on, neither cut nor played again.</summary>
        public void Fold(double beats)
        {
            dodge.Fold(beats);
            parry.Fold(beats);
            jabRight.Fold(beats);
            jabLeft.Fold(beats);
            recoil.Fold(beats);
            hurt.Fold(beats);
            flash.Fold(beats);
            dazed.Fold(beats);
        }

        /// <summary>A dodge to a side (or a duck, side 0), from <paramref name="beat"/> until just after the strike it answers (or briefly).</summary>
        public void Dodge(double beat, int side, double hitBeat)
        {
            DodgeSide = System.Math.Sign(side);
            Hopping = false;
            parry = default;
            dodge = Make(beat, HoldUntil(beat, hitBeat));
        }

        /// <summary>A hop over a low sweep, timed as a dodge.</summary>
        public void Hop(double beat, double hitBeat)
        {
            Dodge(beat, 0, hitBeat);
            Hopping = true;
        }

        /// <summary>A parry from <paramref name="beat"/> until just after the strike it answers (or briefly).</summary>
        public void Parry(double beat, double hitBeat)
        {
            dodge = default;
            parry = Make(beat, HoldUntil(beat, hitBeat));
        }

        /// <summary>The parry met the glove on its beat: the flash pops.</summary>
        public void Flash(double beat)
        {
            flash = Make(beat - RiseBeats, beat + 0.05d);
        }

        /// <summary>The hero's jab lands on the opponent (a counter or a fury blow); it rocks with the blow's power (0..1). The fists take turns.</summary>
        public void Jab(double beat, float power = 1f)
        {
            BlowSide = -BlowSide;
            Envelope blow = Make(beat - RiseBeats, beat + 0.1d);
            if (BlowSide < 0)
            {
                jabRight = blow;
            }
            else
            {
                jabLeft = blow;
            }

            hurt = Make(beat - 0.5d * RiseBeats, beat + 0.15d, power);
        }

        /// <summary>A strike landed on the hero, who reels with its power (0..1).</summary>
        public void Recoil(double beat, float power = 1f)
        {
            dodge = parry = default;
            recoil = Make(beat - 0.5d * RiseBeats, beat + 0.1d, power);
        }

        /// <summary>The opponent is knocked out at <paramref name="beat"/> and stays down.</summary>
        public void Daze(double beat)
        {
            dazed = Make(beat, double.MaxValue);
        }

        public float DodgeAt(double beat) => dodge.At(beat);

        public float ParryAt(double beat) => parry.At(beat);

        /// <summary>How far the right fist is into its blow; the left one's is its own, so a quick second blow cuts neither.</summary>
        public float JabRightAt(double beat) => jabRight.At(beat);

        public float JabLeftAt(double beat) => jabLeft.At(beat);

        public float RecoilAt(double beat) => recoil.At(beat);

        public float HurtAt(double beat) => hurt.At(beat);

        public float FlashAt(double beat) => flash.At(beat);

        public float DazedAt(double beat) => dazed.At(beat);

        /// <summary>The view's shake: with a strike taken, and a little with a parry's flash.</summary>
        public float ShakeAt(double beat) => System.Math.Max(recoil.At(beat), 0.5f * flash.At(beat));

        private static double HoldUntil(double beat, double hitBeat)
        {
            double bare = beat + BareMoveBeats;
            double held = hitBeat + HoldAfterHitBeats;
            return double.IsNaN(hitBeat) || held < bare ? bare : held;
        }

        private static Envelope Make(double start, double end, float power = 1f)
        {
            return new Envelope { Start = start, End = end, Power = power, On = true };
        }

        private static float Up(double beat, double from, double to)
        {
            double t = (beat - from) / (to - from);
            t = t < 0d ? 0d : t > 1d ? 1d : t;
            return (float)(t * t * (3d - 2d * t));
        }
    }
}
