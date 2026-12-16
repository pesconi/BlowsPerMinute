using System;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// A level shown on screen (stamina, life, wounds) that walks to its value at a set pace on the beat instead of jumping.
    /// When the beat goes back (the song turned over, the fight resumed) it holds for that frame and walks on from there.
    /// </summary>
    public struct EasedLevel
    {
        private double last;

        public float Value { get; private set; }

        public void Reset(float value, double beat)
        {
            Value = value;
            last = beat;
        }

        /// <param name="perBeat">The most it may move in a beat.</param>
        public float Step(double beat, float target, float perBeat)
        {
            double elapsed = Math.Max(0d, beat - last);
            last = beat;
            float most = (float)Math.Min(1d, perBeat * elapsed);
            Value += Math.Max(-most, Math.Min(most, target - Value));
            return Value;
        }
    }
}
