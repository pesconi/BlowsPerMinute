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
    /// A looping song (the fight, T48) plays on two <see cref="ScheduledAudio"/> decks by turns: the kit has no gapless loop
    /// or seek, so the next pass is started on the idle deck, scheduled to begin where the playing one ends (about one frame
    /// early at most, never late), and the song position folds back while <see cref="Pass"/> counts the turn. The count-in and the
    /// intro play once (T49): the second deck holds a copy of the layers cut at the fight's first beat, built when the song is
    /// chosen, and every pass after the first plays that tail, so the position folds back to the fight and not to the start.
    /// </summary>
    [DefaultExecutionOrder(100)]
    [DisallowMultipleComponent]
    public sealed class StageBeat : MonoBehaviour
    {
        private const float FuryLevelStep = 0.02f;

        [SerializeField] private ScheduledAudio scheduledAudio;
        [Tooltip("The second deck of a looping song: the next pass starts on it before the first ends (see the summary).")]
        [SerializeField] private ScheduledAudio loopAudio;
        [Tooltip("From the frame's start to the glass (ms): measured on the OPPO, 22 ms from the GPU's end to the screen plus " +
            "about a frame before it (decision T15). The picture shows the song this much ahead of now.")]
        [SerializeField, Range(0, 120)] private int displayLatencyMs = 40;

        private LatencyProfile latency;
        private Action<AudioOutputKind> onOutputChanged;
        private SongDefinition song;
        private bool frozen;
        private bool paused;
        private double frozenBeat;
        private float furyLevel;
        private bool musicOn = true;
        private bool soundOn = true;
        private bool musicForced;
        private ScheduledAudio[] decks;
        private int active;
        private bool looping;
        private bool queued;
        private double passSeconds;
        private double loopSeconds;
        private double tailSeconds;
        private AudioClip[] tail;
        private bool tailPending;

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

        /// <summary>The passes of a looping song heard since <see cref="Play"/> began: 0 in the first, up one at each turn.</summary>
        public int Pass { get; private set; }

        /// <summary>The pass the frame shown belongs to: <see cref="Pass"/>, or one more in the instant the picture is ahead of the sound.</summary>
        public int PicturePass { get; private set; }

        /// <summary>True while the song plays (the clock has a song time).</summary>
        public bool IsPlaying => decks != null && (Deck.State == SongState.Playing || (queued && Next.State == SongState.Playing));

        /// <summary>True once a song that does not loop played to its end.</summary>
        public bool HasEnded => decks != null && !looping && Deck.State == SongState.Ended;

        /// <summary>The output in use (for its latency profile).</summary>
        public AudioOutputKind Output => decks != null ? Deck.Output : AudioOutputKind.Speaker;

        // The deck that plays now and the one that takes the next pass.
        private ScheduledAudio Deck => decks[active];

        private ScheduledAudio Next => decks[1 - active];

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
        /// <param name="loop">True when the song starts over, with no seam, each time it ends (the fight): see <see cref="Pass"/>.</param>
        public void Play(SongDefinition next, bool musicAlways = false, bool loop = false)
        {
            if (scheduledAudio == null || loopAudio == null || next == null || latency == null)
            {
                throw new InvalidOperationException("The beat needs its two decks, a song and a latency profile.");
            }

            StopDecks();
            song = next;
            frozen = false;
            paused = false;
            active = 0;
            queued = false;
            looping = loop;
            Pass = 0;
            ReleaseTail();
            for (int i = 0; i < decks.Length; i++)
            {
                decks[i].Release(ScheduledAudioHold.Game | ScheduledAudioHold.Ad); // a held defeat does not hold the next song
            }

            scheduledAudio.Load(next.Layers, next.BeatsPerMinute, next.BeatsPerBar);
            passSeconds = scheduledAudio.Transport.LengthSeconds;
            if (loop)
            {
                BuildTail(next);
                loopAudio.Load(tail ?? next.Layers, next.BeatsPerMinute, next.BeatsPerBar);
                tailSeconds = tail != null ? loopAudio.Transport.LengthSeconds : passSeconds;
            }

            tailPending = false;
            furyLevel = 0f;
            musicForced = musicAlways;
            ApplyMusic();
            latency.SetCurrent(scheduledAudio.Output);
            scheduledAudio.Play();
            Show(-1d);
        }

        /// <summary>
        /// How loud the song's fury layer plays (0..1), the pause's drums doubled (D12 B stage 2): it swells into the fury and
        /// sinks out of it (T51). Does nothing when the song has none or the level has not moved: safe to call every frame.
        /// </summary>
        public void SetFuryMusic(float level)
        {
            level = Mathf.Clamp01(level);
            bool settled = level <= 0f || level >= 1f;
            if (level == furyLevel || (!settled && Mathf.Abs(level - furyLevel) < FuryLevelStep) || song == null || song.FuryLayer < 0
                || scheduledAudio == null)
            {
                return;
            }

            furyLevel = level;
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

        // Every layer at the music's volume; the fury layer at its own level.
        private void ApplyMusic()
        {
            if (song == null || scheduledAudio == null)
            {
                return;
            }

            bool audible = musicOn || musicForced;
            AudioClip[] layers = song.Layers;
            for (int d = 0; d < (looping ? decks.Length : 1); d++)
            {
                for (int i = 0; i < layers.Length; i++)
                {
                    float level = i == song.FuryLayer ? furyLevel : 1f;
                    decks[d].SetLayerVolume(i, audible ? level : 0f);
                }
            }
        }

        /// <summary>Stops the song and every scheduled sound.</summary>
        public void Stop()
        {
            StopDecks();
            paused = false;
            ReleaseTail();
            Show(-1d);
        }

        /// <summary>Shows <paramref name="beat"/> from now on, whatever the music does (captures); the music stops.</summary>
        public void Freeze(double beat)
        {
            frozen = true;
            frozenBeat = beat;
            StopDecks();
            Show(beat);
        }

        /// <summary>The ad on the screen (L.7): the music is held for it and comes back when it closes.</summary>
        public void HoldForAd(bool on)
        {
            if (on)
            {
                CancelQueued(); // the next pass is scheduled again, from the new start, when the song is back
            }

            for (int i = 0; i < decks.Length; i++)
            {
                if (on)
                {
                    decks[i].Hold(ScheduledAudioHold.Ad);
                }
                else
                {
                    decks[i].Release(ScheduledAudioHold.Ad);
                }
            }
        }

        /// <summary>
        /// The player's pause (L.7d): the music is held and the picture and the heard time stay where they were, so the fight
        /// can be frozen under its pause page; released, the kit goes on from the start of the bar it was held in.
        /// </summary>
        public void Pause(bool on)
        {
            if (paused == on)
            {
                return;
            }

            paused = on;
            if (on)
            {
                CancelQueued(); // the next pass is scheduled again, from where the song is back
            }

            for (int i = 0; i < decks.Length; i++)
            {
                if (on)
                {
                    decks[i].Hold(ScheduledAudioHold.Game);
                }
                else
                {
                    decks[i].Release(ScheduledAudioHold.Game);
                }
            }
        }

        /// <summary>Song seconds heard at a system time (a touch's event time); NaN when no song is playing.</summary>
        public double SongSecondsAt(double systemSeconds)
        {
            if (!TryClockFor(out BeatClock clock, out double offset))
            {
                return double.NaN;
            }

            double raw = clock.SongSecondsAt(systemSeconds, latency.CurrentLatencySeconds) + offset;
            double folded = PassFold.Fold(raw, passSeconds, queued);
            return folded + LoopOffset(folded != raw ? Pass + 1 : Pass);
        }

        /// <summary>The playing song's clock (for the calibration), or null.</summary>
        public BeatClock Clock => decks != null ? Deck.Clock : null;

        /// <summary>Schedules an effect to sound at a song beat (false when it is too late to be on time); a beat past the pass's
        /// end sounds on the next pass once that one is queued, and is false until then.</summary>
        public bool PlayAt(AudioClip clip, double beat, float volume = 1f, bool essential = false)
        {
            if (song == null)
            {
                return false;
            }

            double seconds = beat * 60d / song.BeatsPerMinute - LoopOffset(Pass);
            float level = soundOn || essential ? volume : 0f;
            if (looping && seconds >= passSeconds)
            {
                return queued && Next.PlayAt(clip, seconds - passSeconds, level);
            }

            return seconds >= 0d && Deck.PlayAt(clip, seconds, level);
        }

        /// <summary>Plays an effect now (a reply to a touch, or something the song does not know in advance).</summary>
        public void PlayNow(AudioClip clip, float volume = 1f, bool essential = false)
        {
            Deck.PlayNow(clip, soundOn || essential ? volume : 0f);
        }

        private void Awake()
        {
            if (scheduledAudio == null || loopAudio == null)
            {
                Debug.LogError("[Stage] the beat needs its two decks of scheduled audio", this);
                enabled = false;
                return;
            }

            decks = new[] { scheduledAudio, loopAudio };
            onOutputChanged = output => latency?.SetCurrent(output);
            scheduledAudio.OutputChanged += onOutputChanged;
            loopAudio.OutputChanged += onOutputChanged;
        }

        private void OnDestroy()
        {
            if (scheduledAudio != null && onOutputChanged != null)
            {
                scheduledAudio.OutputChanged -= onOutputChanged;
            }

            if (loopAudio != null && onOutputChanged != null)
            {
                loopAudio.OutputChanged -= onOutputChanged;
            }
        }

        // ---- the loop ---------------------------------------------------------------------------------------------------
        private void StopDecks()
        {
            queued = false;
            if (decks == null)
            {
                return;
            }

            for (int i = 0; i < decks.Length; i++)
            {
                decks[i].Stop();
            }
        }

        private void CancelQueued()
        {
            if (queued)
            {
                Next.Stop();
                queued = false;
            }
        }

        // The clock to read a song time from, and what to add to what it says to have the time on the playing deck's timeline:
        // once the next pass is scheduled its clock is read (it is already running, with its start ahead, so it reads a negative
        // time before the turn), because the playing deck's clock stops when its last sample is out, a latency before it is heard.
        private bool TryClockFor(out BeatClock clock, out double offset)
        {
            offset = 0d;
            clock = null;
            if (decks == null || song == null)
            {
                return false;
            }

            if (queued && Usable(Next.Clock))
            {
                clock = Next.Clock;
                offset = passSeconds;
                return true;
            }

            if (Deck.State == SongState.Playing && Usable(Deck.Clock))
            {
                clock = Deck.Clock;
                return true;
            }

            return false;
        }

        private static bool Usable(BeatClock clock) => clock != null && clock.IsReady && clock.IsSongStarted;

        // Schedules the next pass on the idle deck when the playing one is within the lead of its end. The start is taken at
        // the frame before the exact moment, so it falls before the end by less than a frame (an overlap of silence and
        // tail) and never after it (a gap).
        private void ScheduleNextPass()
        {
            if (queued || Deck.State == SongState.Paused)
            {
                return;
            }

            SongTransport transport = Deck.Transport;
            double end = transport.SongStartAudioTime + transport.LengthSeconds;
            double frame = Math.Min(Math.Max(Time.unscaledDeltaTime, 0.004d), 0.05d);
            if (Deck.State == SongState.Playing && AudioSettings.dspTime < end - Next.LeadSeconds - frame)
            {
                return;
            }

            Next.Play();
            queued = Next.State == SongState.Playing;
        }

        // The next pass is the playing one from the instant it is heard: the pass counts and the position folds back.
        private void Turn()
        {
            active = 1 - active;
            queued = false;
            Pass++;
            passSeconds = tailSeconds;
            tailPending = tail != null && Pass == 1; // the deck that played the whole song takes the tail once it is out
        }

        // What to add to a time on a pass's own timeline to have the song's: the passes after the first start in the fight.
        private double LoopOffset(int pass) => pass >= 1 ? loopSeconds : 0d;

        private void Update()
        {
            if (frozen)
            {
                Show(frozenBeat);
                return;
            }

            if (paused)
            {
                return; // the last picture and the last heard time stay
            }

            if (looping && song != null)
            {
                ServeLoop();
            }

            double now = Time.realtimeSinceStartupAsDouble;
            double heard = TryClockFor(out BeatClock clock, out double offset)
                ? clock.SongSecondsAt(now, latency.CurrentLatencySeconds) + offset
                : double.NaN;
            if (queued && heard >= passSeconds)
            {
                heard -= passSeconds;
                Turn();
            }


            double picture = double.NaN;
            PicturePass = Pass;
            if (!double.IsNaN(heard) && TryClockFor(out clock, out offset))
            {
                double seen = FightSync.PictureSeconds(clock, now, latency.CurrentLatencySeconds, DisplaySeconds) + offset;
                picture = PassFold.Fold(seen, passSeconds, queued);
                if (picture != seen)
                {
                    PicturePass++; // the frame shown is already in the next pass, before the heard song is
                }

                picture += LoopOffset(PicturePass);
            }

            Show(double.IsNaN(picture) ? -1d : picture * song.BeatsPerMinute / 60d);
            HeardSeconds = double.IsNaN(heard) ? -1d : heard + LoopOffset(Pass);
        }

        // A scheduled pass the kit stopped (the app went to the background) is dropped to be scheduled again.
        private void ServeLoop()
        {
            if (queued && Next.State != SongState.Playing)
            {
                CancelQueued();
            }

            if (tailPending && !queued && Next.State != SongState.Playing)
            {
                Next.Load(tail, song.BeatsPerMinute, song.BeatsPerBar); // once, at the first turn: the passes after it are all tail
                tailPending = false;
                ApplyMusic();
            }

            if (!queued && Deck.State != SongState.Stopped)
            {
                ScheduleNextPass();
            }
        }

        // The layers cut at the fight's first beat (null when the song has no intro to leave out): made once, when the song is chosen.
        private void BuildTail(SongDefinition from)
        {
            AudioClip[] layers = from.Layers;
            int cut = (int)Math.Round(from.LoopStartBeat * 60d / from.BeatsPerMinute * layers[0].frequency);
            int length = layers[0].samples - cut;
            if (cut <= 0 || length <= 0)
            {
                return;
            }

            int channels = layers[0].channels;
            var scratch = new float[length * channels];
            tail = new AudioClip[layers.Length];
            for (int i = 0; i < layers.Length; i++)
            {
                if (!layers[i].GetData(scratch, cut))
                {
                    ReleaseTail();
                    return;
                }

                tail[i] = AudioClip.Create(layers[i].name + "_Loop", length, channels, layers[i].frequency, false);
                tail[i].SetData(scratch, 0);
            }

            loopSeconds = cut / (double)layers[0].frequency;
            tailSeconds = length / (double)layers[0].frequency;
        }

        private void ReleaseTail()
        {
            if (tail == null)
            {
                return;
            }

            for (int i = 0; i < tail.Length; i++)
            {
                if (tail[i] != null)
                {
                    if (Application.isPlaying)
                    {
                        Destroy(tail[i]);
                    }
                    else
                    {
                        DestroyImmediate(tail[i]);
                    }
                }
            }

            tail = null;
            loopSeconds = 0d;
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
