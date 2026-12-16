using JungleDegree.StudioCast;
using UnityEngine;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// The bleachers jump to the music: the studio cast's <see cref="BibopziStage"/> draws the figures (stickers with their
    /// faces, one instanced draw) and this moves them on the beat. Half of the crowd hops on every beat, landing on it; the
    /// other half hops every other beat, higher; every third figure cheers (arms up) through the first beat of each bar. In
    /// the fury (L.4a) the whole crowd goes wild: everyone cheers and hops higher on every beat; it gets there, and calms
    /// down, a few figures at a time (L.7f).
    /// The stage's own places are the feet on the benches; a frame only sets places and poses (no allocation).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CrowdBeat : MonoBehaviour
    {
        [SerializeField] private BibopziStage stage;
        [Tooltip("Height of a hop on every beat (metres); the every-other-beat hop is 1.6 times higher.")]
        [SerializeField, Range(0f, 0.3f)] private float hop = 0.05f;

        private Vector3[] feet;
        private float[] yaws;

        private void Start()
        {
            if (stage == null || !stage.isActiveAndEnabled)
            {
                Debug.LogError("[Stage] crowd: no stage", this);
                enabled = false;
                return;
            }

            int count = stage.FigureCount;
            feet = new Vector3[count];
            yaws = new float[count];
            for (int i = 0; i < count; i++)
            {
                feet[i] = stage.PositionOf(i);
                yaws[i] = stage.YawOf(i);
            }
        }

        /// <summary>The crowd at <paramref name="beat"/> (song beats; negative = before the song: standing still), as
        /// <paramref name="wild"/> (0..1) as the fury makes it.</summary>
        public void Show(double beat, int beatsPerBar, float wild = 0f)
        {
            if (feet == null)
            {
                return;
            }

            bool playing = beat >= 0d;
            float every = playing ? Frac(beat) : 0f;
            float everyOther = playing ? Frac(beat * 0.5d) : 0f;
            bool downbeat = playing && beatsPerBar > 0 && (long)System.Math.Floor(beat) % beatsPerBar == 0;
            for (int i = 0; i < feet.Length; i++)
            {
                float calm = i % 2 == 0 ? hop * Mathf.Sin(Mathf.PI * every) : 1.6f * hop * Mathf.Sin(Mathf.PI * everyOther);
                float lift = playing ? Mathf.Lerp(calm, 2f * hop * Mathf.Sin(Mathf.PI * every), wild) : 0f;
                bool cheers = wild > (i % 8 + 0.5f) / 8f || (downbeat && i % 3 == 0);
                Vector3 at = feet[i];
                at.y += lift;
                stage.SetPlace(i, at, yaws[i]);
                stage.SetPose(i, cheers ? BibopziStage.Pose.Cheer : BibopziStage.Pose.Stand);
            }
        }

        private static float Frac(double value)
        {
            return (float)(value - System.Math.Floor(value));
        }
    }
}
