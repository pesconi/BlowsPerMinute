namespace JungleDegree.BlowsPerMinute
{
    /// <summary>How two strikes in a row are tied on screen (D11): a new colour would read as a new gesture, so a tie.</summary>
    public enum StrikeLink : byte
    {
        None = 0,

        /// <summary>Half a beat apart: a thick bar.</summary>
        Pair = 1,

        /// <summary>On beats in a row: a thin wire.</summary>
        Sequence = 2,
    }

    public static class StrikeLinks
    {
        public const double PairBeats = 0.5d;
        public const double SequenceBeats = 1d;
        private const double Slack = 0.01d;

        /// <summary>The tie between two strikes <paramref name="gapBeats"/> apart (the earlier one first).</summary>
        public static StrikeLink Between(double gapBeats)
        {
            if (!(gapBeats > 0d) || gapBeats > SequenceBeats + Slack)
            {
                return StrikeLink.None;
            }

            return gapBeats <= PairBeats + Slack ? StrikeLink.Pair : StrikeLink.Sequence;
        }

        /// <summary>How thick the tie is drawn, as a fraction of the sign it ties (0 for none).</summary>
        public static float Thickness(StrikeLink link) => link == StrikeLink.Pair ? 0.32f : link == StrikeLink.Sequence ? 0.1f : 0f;
    }
}
