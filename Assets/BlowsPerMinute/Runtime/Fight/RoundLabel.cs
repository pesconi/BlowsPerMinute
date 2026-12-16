namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// The round the HUD names (T48, pure arithmetic). A song's fight parts are its rounds; because the song starts over until
    /// someone falls, the count goes on across passes: pass 0's rounds are 1, 2, ..., the next pass goes on from there, so the
    /// label never returns to "round 1". The pause is not a round. No allocation.
    /// </summary>
    public static class RoundLabel
    {
        /// <summary>The round of a part that is none (the pause).</summary>
        public const int Pause = -1;

        /// <summary>
        /// What <see cref="FightHud.ShowPart"/> takes for song part <paramref name="part"/> (−1: none) in pass
        /// <paramref name="pass"/>: the round's number (from 1), or <see cref="FightHud.PausePart"/>. <paramref name="roundOfPart"/>
        /// is the part's round inside a pass (<see cref="FightDirector.RoundParts"/>).
        /// </summary>
        public static int Of(int[] roundOfPart, int part, int pass)
        {
            if (part < 0)
            {
                return pass * RoundsPerPass(roundOfPart) + 1;
            }

            int round = roundOfPart[part];
            return round == Pause ? FightHud.PausePart : pass * RoundsPerPass(roundOfPart) + round + 1;
        }

        /// <summary>The rounds in one pass of the song (at least 1).</summary>
        public static int RoundsPerPass(int[] roundOfPart)
        {
            int rounds = 0;
            for (int i = 0; i < roundOfPart.Length; i++)
            {
                if (roundOfPart[i] >= rounds)
                {
                    rounds = roundOfPart[i] + 1;
                }
            }

            return rounds < 1 ? 1 : rounds;
        }
    }
}
