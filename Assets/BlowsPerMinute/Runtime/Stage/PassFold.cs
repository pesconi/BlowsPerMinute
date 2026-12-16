namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// The song position across the turn of a looping song (T48, pure arithmetic): while the next pass is scheduled, a position
    /// read from its clock (the playing pass's time plus the pass's length) that has gone past the pass's end belongs to the next
    /// pass and folds back to near its start. No allocation.
    /// </summary>
    public static class PassFold
    {
        /// <summary>
        /// <paramref name="seconds"/> on the playing pass's timeline folded into the next pass when it is at or past
        /// <paramref name="passSeconds"/> and a next pass is <paramref name="scheduled"/>; unchanged otherwise.
        /// </summary>
        public static double Fold(double seconds, double passSeconds, bool scheduled)
        {
            return scheduled && seconds >= passSeconds ? seconds - passSeconds : seconds;
        }
    }
}
