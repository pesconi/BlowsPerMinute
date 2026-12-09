using System;
using JungleDegree.StudioKit.Rhythm;
using JungleDegree.StudioKit.RhythmAudio;
using UnityEngine;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// The stage's beat, read from the audio clock (rule 8: the music leads). Plays the stage song's layers on the kit's
    /// <see cref="ScheduledAudio"/> and, once per frame after it sampled the clock, turns the system time into the song
    /// position heard now (the output latency of the <see cref="LatencyProfile"/> taken out): <see cref="Beat"/> in beats
    /// (negative before the first one) and <see cref="Pulse"/>, 1 on a beat falling to 0 before the next. The song plays
    /// again when it ends. Every view of the stage reads these two values; nothing here allocates per frame.
    /// A capture can <see cref="Freeze"/> the beat (the music keeps playing, the pictures stop on one instant).
    /// </summary>
    [DefaultExecutionOrder(100)]
    [DisallowMultipleComponent]
    public sealed class StageBeat : MonoBehaviour
    {
        [SerializeField] private ScheduledAudio scheduledAudio;
        [Tooltip("The song's layers (rhythm music: PCM, decompressed on load), all the same length.")]
        [SerializeField] private AudioClip[] layers = Array.Empty<AudioClip>();
        [SerializeField, Range(30f, 300f)] private float beatsPerMinute = 96f;
        [SerializeField, Range(1, 8)] private int beatsPerBar = 4;
        [Tooltip("Bars at the start of the song before the fight's beat (the count-in).")]
        [SerializeField, Min(0)] private int countInBars = 1;

        private LatencyProfile latency;
        private Action<AudioOutputKind> onOutputChanged;
        private bool frozen;
        private double frozenBeat;

        /// <summary>Song position heard now, in beats from the song's start (negative before it starts).</summary>
        public double Beat { get; private set; } = -1d;

        /// <summary>1 on a beat, falling to 0 just before the next (cubic); 0 before the song starts.</summary>
        public float Pulse { get; private set; }

        public int BeatsPerBar => beatsPerBar;

        /// <summary>Beats of the count-in: the fight's bars start after them.</summary>
        public int CountInBeats => countInBars * beatsPerBar;

        public bool IsFrozen => frozen;

        /// <summary>1 on a beat, cubic fall to 0 before the next; 0 for a negative beat.</summary>
        public static float PulseAt(double beat)
        {
            if (beat < 0d)
            {
                return 0f;
            }

            float rest = 1f - (float)(beat - Math.Floor(beat));
            return rest * rest * rest;
        }

        /// <summary>Shows <paramref name="beat"/> from now on, whatever the music does (captures).</summary>
        public void Freeze(double beat)
        {
            frozen = true;
            frozenBeat = beat;
            Show(beat);
        }

        private void Start()
        {
            if (scheduledAudio == null || layers.Length == 0)
            {
                Debug.LogError("[Stage] the beat needs the scheduled audio and the song's layers", this);
                enabled = false;
                return;
            }

            latency = new LatencyProfile();
            onOutputChanged = latency.SetCurrent;
            scheduledAudio.OutputChanged += onOutputChanged;
            scheduledAudio.Load(layers, beatsPerMinute, beatsPerBar);
            latency.SetCurrent(scheduledAudio.Output);
            scheduledAudio.Play();
        }

        private void OnDestroy()
        {
            if (scheduledAudio != null && onOutputChanged != null)
            {
                scheduledAudio.OutputChanged -= onOutputChanged;
            }
        }

        private void Update()
        {
            if (frozen)
            {
                Show(frozenBeat);
                return;
            }

            if (scheduledAudio.State == SongState.Ended)
            {
                scheduledAudio.Play();
            }

            BeatClock clock = scheduledAudio.Clock;
            bool heard = scheduledAudio.State == SongState.Playing && clock != null && clock.IsReady && clock.IsSongStarted;
            Show(heard ? clock.SongBeatsAt(Time.realtimeSinceStartupAsDouble, latency.CurrentLatencySeconds) : -1d);
        }

        private void Show(double beat)
        {
            Beat = beat;
            Pulse = PulseAt(beat);
        }
    }
}
