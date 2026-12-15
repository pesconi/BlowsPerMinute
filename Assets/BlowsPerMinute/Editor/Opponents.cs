using System;

namespace JungleDegree.BlowsPerMinute.Editor
{
    /// <summary>
    /// One opponent of the roster as the Editor builds it (rule 11): its id (the rig's name, the asset's and, in lower
    /// case, its model files'), the name on the HUD, its song and its fight's numbers. The rest of its fight keeps
    /// <see cref="OpponentDefinition"/>'s defaults.
    /// </summary>
    public sealed class OpponentSpec
    {
        public OpponentSpec(string id, string displayName, string song, OpponentDefinition.Windows parry,
            OpponentDefinition.Windows dodge, int life, int stamina, float windUpBeats = 1f, int strikeDamage = 1,
            int staminaPerDodge = 1)
        {
            WindUpBeats = windUpBeats;
            StrikeDamage = strikeDamage;
            StaminaPerDodge = staminaPerDodge;
            Id = id;
            DisplayName = displayName;
            Song = song;
            Parry = parry;
            Dodge = dodge;
            Life = life;
            Stamina = stamina;
        }

        public string Id { get; }

        public string DisplayName { get; }

        public string Song { get; }

        public OpponentDefinition.Windows Parry { get; }

        public OpponentDefinition.Windows Dodge { get; }

        public int Life { get; }

        public int Stamina { get; }

        /// <summary>Beats from the start of a strike's wind-up to its hit.</summary>
        public float WindUpBeats { get; }

        /// <summary>Half hearts a strike that lands takes from the hero.</summary>
        public int StrikeDamage { get; }

        /// <summary>Stamina the opponent loses for each strike dodged (a parry costs 1).</summary>
        public int StaminaPerDodge { get; }

        public string AssetPath => "Assets/BlowsPerMinute/Data/" + Id + ".asset";

        public string RigFile => Id.ToLowerInvariant() + "_rig.json";
    }

    /// <summary>The roster, in the order the player meets them (the first is the default).</summary>
    public static class Opponents
    {
        /// <summary>The first opponent, to the AI-made rap at 92 BPM since M.3 (the song file carries the tempo).</summary>
        public static readonly OpponentSpec Rebite = new OpponentSpec("Rebite", "REBITE", "RapRebite",
            new OpponentDefinition.Windows(50, 135, 160), new OpponentDefinition.Windows(70, 150, 200), 110, 20);

        /// <summary>L.5a (T27). Its pairs are half a beat apart (273 ms): the outer windows stay under half of two of them.</summary>
        public static readonly OpponentSpec Pistao = new OpponentSpec("Pistao", "PISTÃO", "Faixa2_Pistao",
            new OpponentDefinition.Windows(50, 120, 136), new OpponentDefinition.Windows(70, 130, 136), 115, 21);

        /// <summary>
        /// L.5b (T28), to the AI-made rock at 126 BPM since M.2 (D13, option 1; the song and its tempo come from the song
        /// file). Hooks chained beat after beat (476 ms) and the low sweep; no pair closer than a beat.
        /// </summary>
        public static readonly OpponentSpec Piao = new OpponentSpec("Piao", "PIÃO", "PiaoRock",
            new OpponentDefinition.Windows(50, 120, 150), new OpponentDefinition.Windows(70, 130, 170), 105, 22);

        /// <summary>
        /// L.5c (T37): funk at 132 BPM, the AI-made funk since M.3 (the song file carries the tempo). The feint is a strike's wind-up that comes undone: its events keep a beat from every neighbour (454 ms), so
        /// the dodge's outer window (170 ms) stays under half of the gap.
        /// </summary>
        public static readonly OpponentSpec Malandro = new OpponentSpec("Malandro", "MALANDRO", "FunkMalandro",
            new OpponentDefinition.Windows(50, 120, 150), new OpponentDefinition.Windows(70, 130, 170), 100, 22);

        /// <summary>
        /// L.5d (T38): dubstep at 140 BPM, the AI-made dubstep since M.3 (the song file carries the tempo; the chart is on its
        /// 140 grid, the half-time feel being the kick on the one and the clap on the three). The heavy one (GDD 3.4): the hammer is raised for two beats (857 ms), is only dodged, takes a whole
        /// heart (2 half hearts) and drains 2 stamina a dodge; 22 stamina is 11 of the 16 strikes before the pause (about
        /// 70%, GDD 3.5). Life 50: with no parry there is no counter, so the fury of the pause (16 beats) is the only damage a perfect fight deals. Its strikes are at least two beats apart, so the dodge's outer window (160 ms) is far under half the gap.
        /// </summary>
        public static readonly OpponentSpec Martelo = new OpponentSpec("Martelo", "MARTELO", "DubstepMartelo",
            new OpponentDefinition.Windows(50, 120, 150), new OpponentDefinition.Windows(60, 125, 160), 50, 22, 2f, 2, 2);

        /// <summary>
        /// L.6 (T40): the boss, two phases at one tempo (124 BPM, the kit has no tempo map): the armor of scrap (A and B)
        /// falls away in the pause, then the Rei fights on (the final: the feint, four strikes a phrase, hooks and lows).
        /// Synthesized for now (the AI track swaps in later, the tempo and chart being data). Life is tuned so that a
        /// perfect fight does NOT knock it out in the pause, but in the final (the test); its strikes are at least a beat
        /// apart (484 ms): the outer windows (170 ms) stay under half of the gap.
        /// </summary>
        public static readonly OpponentSpec Rei = new OpponentSpec("Rei", "REI SUCATA", "Faixa6_Rei",
            new OpponentDefinition.Windows(50, 120, 150), new OpponentDefinition.Windows(70, 130, 170), 120, 26);

        public static readonly OpponentSpec[] All = { Rebite, Pistao, Piao, Malandro, Martelo, Rei };

        public static OpponentSpec Named(string id) => Array.Find(All, spec => spec.Id == id);
    }
}
