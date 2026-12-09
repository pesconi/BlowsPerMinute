using UnityEngine;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// The stage's rehearsal, beat by beat (no game yet, L.2): in every bar the opponent winds up and strikes on its last
    /// beat, and the hero dodges it in even bars and parries it in odd ones (with the flash and a short shake). Pure
    /// arithmetic on the beat within the bar, so the captures can stop on any instant and the tests read the same values.
    /// </summary>
    public readonly struct RehearsalTimeline
    {
        /// <summary>Beats of the reaction before the hit (the hero starts moving), and how long the flash lasts.</summary>
        public const float ReactionLead = 0.2f;
        public const float FlashBeats = 0.25f;
        public const float ShakeBeats = 0.15f;

        public RehearsalTimeline(int beatsPerBar, float windUpBeats)
        {
            BeatsPerBar = Mathf.Max(1, beatsPerBar);
            WindUpBeats = Mathf.Clamp(windUpBeats, 0.25f, BeatsPerBar - 0.25f);
        }

        public int BeatsPerBar { get; }

        public float WindUpBeats { get; }

        /// <summary>The beat of the bar the strike lands on (the last one).</summary>
        public float HitBeat => BeatsPerBar - 1;

        /// <summary>Wind-up weight at <paramref name="b"/> (beat within the bar): up from the wind-up's start, gone at the hit.</summary>
        public float WindUp(float b)
        {
            float start = HitBeat - WindUpBeats;
            return Up(b, start, start + 0.4f * WindUpBeats) * (1f - Up(b, HitBeat - 0.1f, HitBeat));
        }

        /// <summary>Strike weight: snaps out just before the hit, holds a moment and comes back to the guard.</summary>
        public float Strike(float b)
        {
            return Up(b, HitBeat - 0.1f, HitBeat) * (1f - Up(b, HitBeat + 0.15f, HitBeat + 0.6f));
        }

        /// <summary>The steam's puff: out of the pipes with the wind-up, gone just after the hit.</summary>
        public float Puff(float b)
        {
            float start = HitBeat - WindUpBeats;
            return Up(b, start, start + 0.5f * WindUpBeats) * (1f - Up(b, HitBeat - 0.2f, HitBeat + 0.3f));
        }

        /// <summary>The hero's reaction weight (dodge or parry): starts just before the hit, holds through it.</summary>
        public float Reaction(float b)
        {
            return Up(b, HitBeat - ReactionLead, HitBeat) * (1f - Up(b, HitBeat + 0.25f, HitBeat + 0.7f));
        }

        /// <summary>The parry's flash: full on the hit, shrinking to nothing in <see cref="FlashBeats"/>.</summary>
        public float Flash(float b)
        {
            float since = b - HitBeat;
            return since < 0f || since >= FlashBeats ? 0f : 1f - since / FlashBeats;
        }

        /// <summary>The hit's shake (0..1), for <see cref="ShakeBeats"/> after the hit.</summary>
        public float Shake(float b)
        {
            float since = b - HitBeat;
            return since < 0f || since >= ShakeBeats ? 0f : 1f - since / ShakeBeats;
        }

        private static float Up(float b, float from, float to)
        {
            return Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(from, to, b));
        }
    }
}
