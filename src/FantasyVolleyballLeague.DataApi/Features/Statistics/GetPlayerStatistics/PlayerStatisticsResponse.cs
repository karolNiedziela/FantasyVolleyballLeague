using FantasyVolleyballLeague.DataApi.Common.API.Statistics;
using FantasyVolleyballLeague.DataApi.Common.API.Summaries;

namespace FantasyVolleyballLeague.DataApi.Features.Statistics.GetPlayerStatistics
{
    internal sealed record PlayerStatisticsResponse : PlayerMatchStatisticsResponse
    {
        public RosterSummaryResponse Roster { get; init; } = new();

        public MatchSummaryResponse Match { get; init; } = new();
    }
}
