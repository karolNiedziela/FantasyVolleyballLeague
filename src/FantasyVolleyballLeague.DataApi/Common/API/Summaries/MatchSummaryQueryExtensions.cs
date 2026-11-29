using FantasyVolleyballLeague.VolleyballData.Domain;

namespace FantasyVolleyballLeague.DataApi.Common.API.Summaries
{
    internal static class MatchSummaryQueryExtensions
    {
        public static IQueryable<MatchSummaryResponse> ProjectToSummary(this IQueryable<Match> matches)
        {
            return matches.Select(x => new MatchSummaryResponse
            {
                Id = x.Id,
                Date = x.Date,
                IsTimeConfirmed = x.IsTimeConfirmed,
                MatchNumber = x.MatchNumber,
                Status = x.Status.Code,
                StatisticsLevel = x.StatisticsLevel.Code,
                HomeRoster = new RosterSummaryResponse { Id = x.HomeRoster.Id, Name = x.HomeRoster.Name },
                AwayRoster = new RosterSummaryResponse { Id = x.AwayRoster.Id, Name = x.AwayRoster.Name },
                HomeSetsWon = x.HomeSetsWon,
                AwaySetsWon = x.AwaySetsWon,
                Sets = x.Sets
                    .OrderBy(set => set.SetNumber)
                    .Select(set => new SetScoreResponse { HomePoints = set.HomeScore, AwayPoints = set.AwayScore })
                    .ToList()
            });
        }
    }
}
