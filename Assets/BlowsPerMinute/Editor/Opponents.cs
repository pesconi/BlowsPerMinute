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
            OpponentDefinition.Windows dodge, int life, int stamina)
        {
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

        public string AssetPath => "Assets/BlowsPerMinute/Data/" + Id + ".asset";

        public string RigFile => Id.ToLowerInvariant() + "_rig.json";
    }

    /// <summary>The roster, in the order the player meets them (the first is the default).</summary>
    public static class Opponents
    {
        public static readonly OpponentSpec Rebite = new OpponentSpec("Rebite", "REBITE", "Faixa1_Rebite",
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
        /// L.5c (T37): funk at 132 BPM, synthesized by the kit until the AI funk of M.3 replaces it (the song file carries the
        /// tempo). The feint is a strike's wind-up that comes undone: its events keep a beat from every neighbour (454 ms), so
        /// the dodge's outer window (170 ms) stays under half of the gap.
        /// </summary>
        public static readonly OpponentSpec Malandro = new OpponentSpec("Malandro", "MALANDRO", "Faixa4_Malandro",
            new OpponentDefinition.Windows(50, 120, 150), new OpponentDefinition.Windows(70, 130, 170), 100, 22);

        public static readonly OpponentSpec[] All = { Rebite, Pistao, Piao, Malandro };

        public static OpponentSpec Named(string id) => Array.Find(All, spec => spec.Id == id);
    }
}
