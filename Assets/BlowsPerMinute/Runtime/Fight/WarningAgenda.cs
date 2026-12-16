using System;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// The one answer to "is this rehearsal cue warned": the cue's sound and its glow on the fists both ask it, so what is
    /// heard is always what is seen (L.7e). A cue is warned when the strike it teaches is thrown and either the opponent's
    /// rule shows it (D9) or the strike opens the attack after a transition, where every one is warned (T51).
    /// </summary>
    public sealed class WarningAgenda
    {
        private readonly FightReferee referee;
        private readonly RehearsalPlan rehearsal;
        private readonly Func<int, bool> warned;

        public WarningAgenda(FightReferee referee, RehearsalPlan rehearsal)
        {
            this.referee = referee ?? throw new ArgumentNullException(nameof(referee));
            this.rehearsal = rehearsal ?? throw new ArgumentNullException(nameof(rehearsal));
            warned = CueWarned;
        }

        /// <summary>True when the cue sounds and glows.</summary>
        public bool CueWarned(int cue)
        {
            int strike = rehearsal.Event(cue);
            return !referee.HeldBack(strike) && (rehearsal.Shown(cue) || referee.Opening(strike));
        }

        /// <summary>The glow on the fists at <paramref name="beat"/>: that of the warned cue being shown, 0 when there is none.</summary>
        public float Glow(double beat, out FightKind kind) => rehearsal.GlowAt(beat, out kind, out _, warned);
    }
}
