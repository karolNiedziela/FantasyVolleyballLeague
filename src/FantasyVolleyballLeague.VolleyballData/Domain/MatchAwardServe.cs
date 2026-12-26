namespace FantasyVolleyballLeague.VolleyballData.Domain
{
    /// <summary>
    /// The serve a <see cref="MatchAward"/> was given for. It has no id of its own: an award has at most one serve.
    /// </summary>
    internal sealed class MatchAwardServe
    {
        public Guid MatchAwardId { get; private set; }

        public int SpeedKmh { get; private set; }

        private MatchAwardServe() { }

        public MatchAwardServe(Guid matchAwardId, int speedKmh)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(speedKmh);

            MatchAwardId = matchAwardId;
            SpeedKmh = speedKmh;
        }
    }
}
