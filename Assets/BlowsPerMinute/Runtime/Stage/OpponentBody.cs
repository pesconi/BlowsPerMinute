using UnityEngine;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// How the opponent's body carries itself at a beat, whatever blow it is throwing: the sway on the beat, the breath, the
    /// stagger in and out of exhaustion, and how far its guard has dropped. A pure function of the beat, of how tired it is and
    /// of how far it has slumped, so it never jumps between one state and the next. Every sway takes a whole number of turns in
    /// eight beats: it also runs on unbroken when the song turns over.
    /// </summary>
    public readonly struct OpponentBody
    {
        private const float HalfTurn = Mathf.PI;
        private const float QuarterTurn = 0.5f * Mathf.PI;

        /// <summary>0 = guard up, 1 = fully slumped.</summary>
        public readonly float Droop;

        /// <summary>Sideways tilt, in degrees.</summary>
        public readonly float Roll;

        /// <summary>Tilt towards the player, in degrees.</summary>
        public readonly float Lean;

        /// <summary>Sideways step, in meters.</summary>
        public readonly float ShiftX;

        /// <summary>How much the chest swells with the breath, as a fraction of its height.</summary>
        public readonly float Swell;

        /// <summary>How hard it pants, 0..1: steam out of the vents on every breath.</summary>
        public readonly float Pant;

        private OpponentBody(float droop, float roll, float lean, float shiftX, float swell, float pant)
        {
            Droop = droop;
            Roll = roll;
            Lean = lean;
            ShiftX = shiftX;
            Swell = swell;
            Pant = pant;
        }

        /// <param name="beat">The beat of the song on screen.</param>
        /// <param name="fatigue">0 = fresh, 1 = out of stamina.</param>
        /// <param name="slump">0 = standing guard, 1 = exhausted, open to the player.</param>
        /// <param name="acting">How deep it is in a wind-up or a strike, 0..1: the sway gives way so the blow reads clean.</param>
        public static OpponentBody At(double beat, float fatigue, float slump, float acting)
        {
            fatigue = Mathf.Clamp01(fatigue);
            slump = Mathf.Clamp01(slump);
            float still = 1f - Mathf.Clamp01(acting);
            float turn = (float)(beat - 8d * System.Math.Floor(beat / 8d));
            float slow = Mathf.Sin(QuarterTurn * turn);
            float quick = Mathf.Sin(HalfTurn * turn);
            float stagger = 4f * slump * (1f - slump);
            float heavy = Mathf.Max(slump, 0.6f * fatigue);
            float calmBreath = 0.5f - 0.5f * Mathf.Cos(QuarterTurn * turn);
            float heavyBreath = 0.5f - 0.5f * Mathf.Cos(HalfTurn * turn);
            float breath = Mathf.Lerp(calmBreath, heavyBreath, heavy);
            float upright = 1f - slump;
            return new OpponentBody(
                Mathf.Max(slump, 0.28f * fatigue * still),
                still * ((1.2f + 1.6f * fatigue) * upright * slow + 6f * stagger * quick + 2.5f * slump * slow),
                still * (3f * fatigue * upright + 1.2f * heavy * breath),
                still * 0.06f * stagger * slow,
                Mathf.Lerp(0.008f, 0.03f, heavy) * breath,
                0.5f * slump * breath);
        }
    }
}
