using FantasyVolleyballLeague.DataApi.Common.API.Statistics;
using FantasyVolleyballLeague.DataApi.Common.API.Summaries;

namespace FantasyVolleyballLeague.DataApi.Features.Statistics.GetMatchStatistics
{
    internal sealed class MatchPlayerStatisticsResponse : PlayerMatchStatisticsResponse
    {
        public PlayerSummaryResponse Player { get; init; } = new();
    }
}
