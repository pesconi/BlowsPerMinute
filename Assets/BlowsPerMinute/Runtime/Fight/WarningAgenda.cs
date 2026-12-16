namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// The one answer to "is this rehearsal cue warned": the cue's sound and its glow on the fists both ask it, so what is
    /// heard is always what is seen (L.7e). A cue is warned when its beat is not in a quiet stretch (the opening of a pass,
    /// the fury and the calm after it) and the strike it teaches was not held back by a fury.
    /// </summary>
    public sealed class WarningAgenda
    {
        private readonly FightReferee referee;
        private readonly RehearsalPlan rehearsal;

        public WarningAgenda(FightReferee referee, RehearsalPlan rehearsal)
        {
            this.referee = referee ?? throw new System.ArgumentNullException(nameof(referee));
            this.rehearsal = rehearsal ?? throw new System.ArgumentNullException(nameof(rehearsal));
        }

        /// <summary>True when the cue sounds and glows.</summary>
        public bool CueWarned(int cue) => !referee.Silent(rehearsal.Beat(cue)) && !referee.HeldBack(rehearsal.Event(cue));

        /// <summary>The glow on the fists at <paramref name="beat"/>: that of the cue being shown, 0 when the cue is not warned.</summary>
        public float Glow(double beat, out FightKind kind)
        {
            float glow = rehearsal.GlowAt(beat, out kind, out int cue);
            return cue >= 0 && CueWarned(cue) ? glow : 0f;
        }
    }
}
