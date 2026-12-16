using System;
using JungleDegree.StudioKit.Rhythm;
using UnityEngine;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>What a part of a song is for (GDD 3.2), as the music script names it.</summary>
    public enum SongRole : byte
    {
        Count = 0,
        Intro = 1,
        Fight = 2,
        Pause = 3,
        End = 4,
        WarmUp = 5,
    }

    /// <summary>
    /// One song as data (rule 8: the chart comes from the file that makes the music): its layers (rhythm music, all the same
    /// length, started on one sample), its tempo and bar, the <c>B1</c> chart written by the same script and its parts with
    /// their role. The Editor writes it from <c>Tools/audio</c>'s JSON (and refuses layers that are not that script's
    /// bytes); the game reads the chart through the kit's validated <see cref="BeatMap"/> and refuses a song that fails
    /// <see cref="Validate"/>.
    /// </summary>
    [CreateAssetMenu(menuName = "BlowsPerMinute/Song", fileName = "Song")]
    public sealed class SongDefinition : ScriptableObject
    {
        public const int MaxParts = 32;
        public const int MaxRehearsals = 64;

        [Serializable]
        public struct Part
        {
            public string name;
            public SongRole role;
            public int firstBar;
            public int bars;
        }

        /// <summary>
        /// Decision D9: <see cref="bars"/> bars from <see cref="bar"/> carry no strike; in them the opponent shows the
        /// phrase that starts at <see cref="phraseBar"/> (the same strikes, shifted back by
        /// <c>(phraseBar − bar) × beatsPerBar</c> beats). Absolute bars of the song.
        /// </summary>
        [Serializable]
        public struct Rehearsal
        {
            public int bar;
            public int phraseBar;
            public int bars;
        }

        [SerializeField] private string songName = "";
        [SerializeField] private AudioClip[] layers = Array.Empty<AudioClip>();
        [SerializeField] private int furyLayer = -1;
        [SerializeField] private int milliBeatsPerMinute = 96000;
        [SerializeField] private int beatsPerBar = 4;
        [SerializeField, TextArea] private string chart = "";
        [SerializeField] private Part[] parts = Array.Empty<Part>();
        [SerializeField] private Rehearsal[] rehearsals = Array.Empty<Rehearsal>();

        public string SongName => songName;
        public AudioClip[] Layers => layers;

        /// <summary>
        /// The index in <see cref="Layers"/> of the fury layer (D12 B, stage 2: the pause's drums, doubled; silent outside
        /// the pause), or −1 when the song has none. The game raises its volume only while the opponent is lethargic.
        /// </summary>
        public int FuryLayer => furyLayer;

        public double BeatsPerMinute => milliBeatsPerMinute / 1000d;
        public int BeatsPerBar => beatsPerBar;
        public string Chart => chart;
        public int PartCount => parts.Length;
        public Part PartAt(int index) => parts[index];
        public int RehearsalCount => rehearsals.Length;
        public Rehearsal RehearsalAt(int index) => rehearsals[index];

        /// <summary>Bars from the first part's start to the last part's end.</summary>
        public int Bars => parts.Length == 0 ? 0 : parts[parts.Length - 1].firstBar + parts[parts.Length - 1].bars;

        /// <summary>The beats of one play of the layers, the ending's bar included: the song turns over there, not where its
        /// last part starts.</summary>
        public int PassBeats => Bars * beatsPerBar;

        /// <summary>Fills the asset (the Editor's importer; nothing calls it at run time).</summary>
        public void Set(string name, AudioClip[] clips, int milliBpm, int barBeats, string chartText, Part[] songParts,
            Rehearsal[] songRehearsals, int songFuryLayer = -1)
        {
            furyLayer = songFuryLayer;
            songName = name;
            layers = clips;
            milliBeatsPerMinute = milliBpm;
            beatsPerBar = barBeats;
            chart = chartText;
            parts = songParts;
            rehearsals = songRehearsals;
        }

        /// <summary>
        /// The chart, read and checked by the kit (null when it does not read), with the pause part filled by <see cref="PauseFill"/>
        /// so the fury of the stamina never ends in a stretch with nothing to dodge (T47).
        /// </summary>
        public BeatMap ReadChart()
        {
            if (!BeatMap.TryRead(chart, out BeatMap map))
            {
                return null;
            }

            return TryGetPart(SongRole.Pause, out int pauseFirst, out int pauseEnd) ? PauseFill.Apply(map, pauseFirst, pauseEnd - pauseFirst) : map;
        }

        /// <summary>
        /// The beat a looping song starts over at (T49): the first beat of its first fight part, so the count-in and the intro
        /// play once and every later pass goes on in the fight. 0 (the whole song loops) when it has no fight part.
        /// </summary>
        public int LoopStartBeat => TryGetPart(SongRole.Fight, out int first, out _) ? first : 0;

        /// <summary>The first part with <paramref name="role"/>: its first beat and the beat after its end. False when none.</summary>
        public bool TryGetPart(SongRole role, out int firstBeat, out int endBeat)
        {
            for (int i = 0; i < parts.Length; i++)
            {
                if (parts[i].role == role)
                {
                    firstBeat = parts[i].firstBar * beatsPerBar;
                    endBeat = (parts[i].firstBar + parts[i].bars) * beatsPerBar;
                    return true;
                }
            }

            firstBeat = endBeat = 0;
            return false;
        }

        /// <summary>The part playing at a song beat (−1 before the first or after the last).</summary>
        public int PartAtBeat(double beat)
        {
            if (beatsPerBar <= 0 || beat < 0d)
            {
                return -1;
            }

            int bar = (int)Math.Floor(beat / beatsPerBar);
            for (int i = 0; i < parts.Length; i++)
            {
                if (bar >= parts[i].firstBar && bar < parts[i].firstBar + parts[i].bars)
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>Null when the song can be played; otherwise what is wrong.</summary>
        public string Validate()
        {
            if (string.IsNullOrWhiteSpace(songName))
            {
                return "no name";
            }

            if (layers == null || layers.Length == 0 || Array.IndexOf(layers, null) >= 0)
            {
                return "a layer is missing";
            }

            if (beatsPerBar < SongTransport.MinBeatsPerBar || beatsPerBar > SongTransport.MaxBeatsPerBar)
            {
                return "beats per bar out of range";
            }

            if (furyLayer < -1 || furyLayer >= layers.Length)
            {
                return "the fury layer is not one of the layers";
            }

            BeatMap map = ReadChart();
            if (map == null)
            {
                return "the chart does not read as B1";
            }

            if (map.MilliBeatsPerMinute != milliBeatsPerMinute)
            {
                return "the chart's tempo is not the song's";
            }

            if (parts == null || parts.Length == 0 || parts.Length > MaxParts)
            {
                return "no parts";
            }

            int nextBar = 0;
            foreach (Part part in parts)
            {
                if (string.IsNullOrWhiteSpace(part.name) || part.bars < 1 || part.firstBar != nextBar
                    || !Enum.IsDefined(typeof(SongRole), part.role))
                {
                    return "the parts do not follow each other";
                }

                nextBar += part.bars;
            }

            double lastEventBeat = map.Beat(map.EventCount - 1) + (double)map.Length(map.EventCount - 1) / map.TicksPerBeat;
            if (lastEventBeat >= nextBar * beatsPerBar)
            {
                return "the chart goes past the song";
            }

            return ValidateRehearsals(map, nextBar);
        }

        /// <summary>
        /// Rehearsals in order, inside the song, not overlapping, each ending before its phrase; the rehearsal bars carry
        /// no strike and the phrase (as long as the rehearsal) at least one.
        /// </summary>
        private string ValidateRehearsals(BeatMap map, int songBars)
        {
            if (rehearsals == null || rehearsals.Length > MaxRehearsals)
            {
                return "too many rehearsals";
            }

            int free = 0;
            foreach (Rehearsal r in rehearsals)
            {
                if (r.bars < 1 || r.bar < free || r.bar + r.bars > r.phraseBar || r.phraseBar + r.bars > songBars)
                {
                    return "a rehearsal is out of order or out of the song";
                }

                if (CountEvents(map, r.bar, r.bars) != 0)
                {
                    return "a rehearsal bar carries a strike";
                }

                if (CountEvents(map, r.phraseBar, r.bars) == 0)
                {
                    return "a rehearsal shows an empty phrase";
                }

                free = r.phraseBar + r.bars;
            }

            return null;
        }

        private int CountEvents(BeatMap map, int firstBar, int bars)
        {
            double from = firstBar * beatsPerBar;
            double to = (firstBar + bars) * beatsPerBar;
            int count = 0;
            for (int i = 0; i < map.EventCount; i++)
            {
                double beat = map.Beat(i);
                if (beat >= from && beat < to)
                {
                    count++;
                }
            }

            return count;
        }
    }
}
