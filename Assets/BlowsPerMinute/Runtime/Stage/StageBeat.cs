using System;
using JungleDegree.StudioKit.Rhythm;
using JungleDegree.StudioKit.RhythmAudio;
using UnityEngine;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// The stage's beat, read from the audio clock (rule 8: the music leads). Plays a song's layers once on the kit's
    /// <see cref="ScheduledAudio"/> and, once per frame after it sampled the clock, turns the system time into the song
    /// position heard now (the output latency of the <see cref="LatencyProfile"/> taken out), <see cref="HeardSeconds"/>,
    /// which the fight's rules run on, and the position the picture shows (decision T15): what will be heard when this frame
    /// reaches the glass, <see cref="displayLatencyMs"/> later (<see cref="FightSync.PictureSeconds"/>), so the strikes, the
    /// crowd and the lights land with the sound: <see cref="Beat"/> in beats (negative before the first one) and
    /// <see cref="Pulse"/>, 1 on a beat falling to 0 before the next. A touch's own
    /// time is turned into a song time the same way (<see cref="SongSecondsAt"/>). Effects that sound with the beat are
    /// scheduled on the song (<see cref="PlayAt"/>); a reply to a touch plays at once (<see cref="PlayNow"/>). Every view of
    /// the stage reads these values; nothing here allocates per frame. A capture can <see cref="Freeze"/> the beat.
    /// </summary>
    [DefaultExecutionOrder(100)]
    [DisallowMultipleComponent]
    public sealed class StageBeat : MonoBehaviour
    {
        [SerializeField] private ScheduledAudio scheduledAudio;
        [Tooltip("From the frame's start to the glass (ms): measured on the OPPO, 22 ms from the GPU's end to the screen plus " +
            "about a frame before it (decision T15). The picture shows the song this much ahead of now.")]
        [SerializeField, Range(0, 120)] private int displayLatencyMs = 40;

        private LatencyProfile latency;
        private Action<AudioOutputKind> onOutputChanged;
        private SongDefinition song;
        private bool frozen;
        private double frozenBeat;
        private bool furyMusic;
        private bool musicOn = true;
        private bool soundOn = true;
        private bool musicForced;

        /// <summary>Song position heard now, in beats from the song's start (negative before it starts or when stopped).</summary>
        public double Beat { get; private set; } = -1d;

        /// <summary>Song position the picture shows (heard when the frame reaches the glass), in seconds.</summary>
        public double SongSeconds { get; private set; } = -1d;

        /// <summary>Song position heard now, in seconds (negative before the song): the clock of the fight's rules.</summary>
        public double HeardSeconds { get; private set; } = -1d;

        /// <summary>The display's delay the picture is ahead by.</summary>
        public double DisplaySeconds => displayLatencyMs / 1000d;

        /// <summary>1 on a beat, falling to 0 just before the next (cubic); 0 before the song starts.</summary>
        public float Pulse { get; private set; }

        public SongDefinition Song => song;

        public int BeatsPerBar => song != null ? song.BeatsPerBar : 4;

        public bool IsFrozen => frozen;

        /// <summary>True while the song plays (the clock has a song time).</summary>
        public bool IsPlaying => scheduledAudio != null && scheduledAudio.State == SongState.Playing;

        /// <summary>True once the song played to its end.</summary>
        public bool HasEnded => scheduledAudio != null && scheduledAudio.State == SongState.Ended;

        /// <summary>The output in use (for its latency profile).</summary>
        public AudioOutputKind Output => scheduledAudio != null ? scheduledAudio.Output : AudioOutputKind.Speaker;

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

        /// <summary>The latency profile every song time is corrected with (the game's, saved between runs).</summary>
        public void UseLatency(LatencyProfile profile)
        {
            latency = profile ?? throw new ArgumentNullException(nameof(profile));
            latency.SetCurrent(Output);
        }

        /// <summary>Loads a song and plays it from its first sample (allocates the clock: a song start, not a frame).</summary>
        /// <param name="next">The song.</param>
        /// <param name="musicAlways">True when the song is the player's guide to the beat (the warm-up): it sounds even with the music off.</param>
        public void Play(SongDefinition next, bool musicAlways = false)
        {
            if (scheduledAudio == null || next == null || latency == null)
            {
                throw new InvalidOperationException("The beat needs its scheduled audio, a song and a latency profile.");
            }

            song = next;
            frozen = false;
            scheduledAudio.Release(ScheduledAudioHold.Game | ScheduledAudioHold.Ad); // a held defeat does not hold the next song
            scheduledAudio.Load(next.Layers, next.BeatsPerMinute, next.BeatsPerBar);
            furyMusic = false;
            musicForced = musicAlways;
            ApplyMusic();
            latency.SetCurrent(scheduledAudio.Output);
            scheduledAudio.Play();
            Show(-1d);
        }

        /// <summary>
        /// Raises (or silences) the song's fury layer, the pause's drums doubled (D12 B stage 2). Does nothing when the song
        /// has none or the state is the same: it is safe to call every frame.
        /// </summary>
        public void SetFuryMusic(bool on)
        {
            if (on == furyMusic || song == null || song.FuryLayer < 0 || scheduledAudio == null)
            {
                return;
            }

            furyMusic = on;
            ApplyMusic();
        }

        /// <summary>
        /// The player's mix (L.8): the music (every layer of the song) and the effects (what <see cref="PlayAt"/> and
        /// <see cref="PlayNow"/> play, but the cues marked essential). The music keeps playing at volume 0 when it is off, so the
        /// clock and the rules do not change.
        /// </summary>
        public void SetMix(bool music, bool sound)
        {
            soundOn = sound;
            if (music != musicOn)
            {
                musicOn = music;
                ApplyMusic();
            }
        }

        // Every layer at the music's volume; the fury layer only while the fury plays.
        private void ApplyMusic()
        {
            if (song == null || scheduledAudio == null)
            {
                return;
            }

            bool audible = musicOn || musicForced;
            AudioClip[] layers = song.Layers;
            for (int i = 0; i < layers.Length; i++)
            {
                bool on = audible && (i != song.FuryLayer || furyMusic);
                scheduledAudio.SetLayerVolume(i, on ? 1f : 0f);
            }
        }

        /// <summary>Stops the song and every scheduled sound.</summary>
        public void Stop()
        {
            if (scheduledAudio != null)
            {
                scheduledAudio.Stop();
            }

            Show(-1d);
        }

        /// <summary>Shows <paramref name="beat"/> from now on, whatever the music does (captures); the music stops.</summary>
        public void Freeze(double beat)
        {
            frozen = true;
            frozenBeat = beat;
            if (scheduledAudio != null)
            {
                scheduledAudio.Stop();
            }

            Show(beat);
        }

        /// <summary>
        /// A defeat that may still be continued (L.7): the picture stays on <paramref name="beat"/> and the music is held
        /// where it is, not stopped, so <see cref="Continue"/> brings it back from the start of the bar.
        /// </summary>
        public void Hold(double beat)
        {
            frozen = true;
            frozenBeat = beat;
            scheduledAudio.Hold(ScheduledAudioHold.Game);
            Show(beat);
        }

        /// <summary>True while a song is held by <see cref="Hold"/> (the picture frozen, the music paused in place).</summary>
        public bool IsHeld => frozen && scheduledAudio != null && scheduledAudio.Transport != null
            && scheduledAudio.Transport.State == SongState.Paused;

        /// <summary>Brings a song held by <see cref="Hold"/> back (after the lead, from the start of the bar it was held in).</summary>
        public void Continue()
        {
            frozen = false;
            scheduledAudio.Release(ScheduledAudioHold.Game);
        }

        /// <summary>The ad on the screen (L.7): the music is held for it and comes back when it closes.</summary>
        public void HoldForAd(bool on)
        {
            if (on)
            {
                scheduledAudio.Hold(ScheduledAudioHold.Ad);
            }
            else
            {
                scheduledAudio.Release(ScheduledAudioHold.Ad);
            }
        }

        /// <summary>Song second of the first sample of the bar a held song comes back from; NaN when no song is held.</summary>
        public double HeldBarStartSeconds
        {
            get
            {
                SongTransport transport = scheduledAudio != null ? scheduledAudio.Transport : null;
                if (transport == null || transport.State != SongState.Paused)
                {
                    return double.NaN;
                }

                return (double)transport.BarStartSample(transport.BarOf(transport.PausedSample)) / transport.SampleRate;
            }
        }

        /// <summary>Song seconds heard at a system time (a touch's event time); NaN when no song is playing.</summary>
        public double SongSecondsAt(double systemSeconds)
        {
            BeatClock clock = scheduledAudio != null ? scheduledAudio.Clock : null;
            return IsPlaying && clock != null && clock.IsReady && clock.IsSongStarted
                ? clock.SongSecondsAt(systemSeconds, latency.CurrentLatencySeconds)
                : double.NaN;
        }

        /// <summary>The playing song's clock (for the calibration), or null.</summary>
        public BeatClock Clock => scheduledAudio != null ? scheduledAudio.Clock : null;

        /// <summary>Schedules an effect to sound at a song beat (false when it is too late to be on time).</summary>
        public bool PlayAt(AudioClip clip, double beat, float volume = 1f, bool essential = false)
        {
            return song != null && scheduledAudio.PlayAt(clip, beat * 60d / song.BeatsPerMinute, soundOn || essential ? volume : 0f);
        }

        /// <summary>Plays an effect now (a reply to a touch, or something the song does not know in advance).</summary>
        public void PlayNow(AudioClip clip, float volume = 1f, bool essential = false)
        {
            scheduledAudio.PlayNow(clip, soundOn || essential ? volume : 0f);
        }

        private void Awake()
        {
            if (scheduledAudio == null)
            {
                Debug.LogError("[Stage] the beat needs the scheduled audio", this);
                enabled = false;
                return;
            }

            onOutputChanged = output => latency?.SetCurrent(output);
            scheduledAudio.OutputChanged += onOutputChanged;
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

            double now = Time.realtimeSinceStartupAsDouble;
            double heard = song != null ? SongSecondsAt(now) : double.NaN;
            double picture = double.IsNaN(heard)
                ? double.NaN
                : FightSync.PictureSeconds(scheduledAudio.Clock, now, latency.CurrentLatencySeconds, DisplaySeconds);
            Show(double.IsNaN(picture) ? -1d : picture * song.BeatsPerMinute / 60d);
            HeardSeconds = double.IsNaN(heard) ? -1d : heard;
        }

        private void Show(double beat)
        {
            HeardSeconds = song != null && beat >= 0d ? beat * 60d / song.BeatsPerMinute : beat;
            Beat = beat;
            SongSeconds = song != null && beat >= 0d ? beat * 60d / song.BeatsPerMinute : beat;
            Pulse = PulseAt(beat);
        }
    }
}
