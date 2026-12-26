using FantasyVolleyballLeague.VolleyballData.Domain.Lookups;

namespace FantasyVolleyballLeague.VolleyballData.Domain
{
    internal sealed class LeagueAward : Entity
    {
        public Guid LeagueId { get; private set; }

        public League League { get; private set; } = default!;

        public int AwardId { get; private set; }

        public Award Award { get; private set; } = default!;

        private LeagueAward() { }

        public LeagueAward(Guid leagueId, int awardId)
        {
            LeagueId = leagueId;
            AwardId = awardId;
        }
    }
}
