using FantasyVolleyballLeague.VolleyballData.Domain.Lookups;

namespace FantasyVolleyballLeague.VolleyballData.Domain
{
    /// <summary>
    /// An award a player won in a match. It holds only what every award has: the data of one kind of award lives in
    /// its own table, for example <see cref="MatchAwardServe"/>.
    /// </summary>
    internal sealed class MatchAward : Entity
    {
        public Guid MatchId { get; private set; }

        public Match Match { get; private set; } = default!;

        public int AwardId { get; private set; }

        public Award Award { get; private set; } = default!;

        public Guid PlayerId { get; private set; }

        public Player Player { get; private set; } = default!;

        /// <summary>
        /// The awarded serve; <c>null</c> for awards that are not given for a serve.
        /// </summary>
        public MatchAwardServe? Serve { get; private set; }

        private MatchAward() { }

        public MatchAward(Guid matchId, int awardId, Guid playerId)
        {
            MatchId = matchId;
            AwardId = awardId;
            PlayerId = playerId;
        }

        public void AssignServe(int speedKmh)
        {
            Serve = new MatchAwardServe(Id, speedKmh);
        }
    }
}
