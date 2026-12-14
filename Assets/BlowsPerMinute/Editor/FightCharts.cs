using System;
using System.Collections.Generic;
using JungleDegree.StudioKit.Editor;
using JungleDegree.StudioKit.Rhythm;
using UnityEditor;

namespace JungleDegree.BlowsPerMinute.Editor
{
    /// <summary>
    /// The game's charts for the kit's chart robots (rule 11, <see cref="RhythmChartValidation"/>): each opponent's song
    /// with that opponent's windows and the warm-up's song with the first opponent's, all with the fight's kinds
    /// (<see cref="FightKinds.Rules"/>) and the kit's default gesture thresholds.
    /// </summary>
    public sealed class FightCharts : RhythmChartProvider
    {
        public override IEnumerable<RhythmChartCase> Cases()
        {
            var warmUp = AssetDatabase.LoadAssetAtPath<SongDefinition>(SongImport.AssetPath(SongImport.WarmUpSong))
                ?? throw new InvalidOperationException("no warm-up song (run Configure Project)");
            foreach (OpponentSpec spec in Opponents.All)
            {
                OpponentDefinition opponent = Load(spec);
                yield return new RhythmChartCase(opponent.Song.SongName, opponent.Song.Chart, RulesOf(opponent));
            }

            yield return new RhythmChartCase(warmUp.SongName, warmUp.Chart, RulesOf(Load(Opponents.All[0])));
        }

        public static OpponentDefinition Load(OpponentSpec spec)
        {
            return AssetDatabase.LoadAssetAtPath<OpponentDefinition>(spec.AssetPath)
                ?? throw new InvalidOperationException("no opponent at " + spec.AssetPath + " (run Configure Project)");
        }

        public static ChartRules RulesOf(OpponentDefinition opponent)
        {
            return FightKinds.Rules(opponent.Parry.ToHitWindows(), opponent.Dodge.ToHitWindows(), GestureSettings.Default);
        }
    }
}
