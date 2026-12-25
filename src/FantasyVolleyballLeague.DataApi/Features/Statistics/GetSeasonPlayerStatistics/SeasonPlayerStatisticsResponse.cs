using FantasyVolleyballLeague.DataApi.Common.API.Summaries;

namespace FantasyVolleyballLeague.DataApi.Features.Statistics.GetSeasonPlayerStatistics
{
    /// <summary>
    /// The statistics of one player summed over a season. Every statistic is null when the season only has lineups
    /// (statistics level lineup_only); the percentages are computed from the sums.
    /// </summary>
    internal sealed record SeasonPlayerStatisticsResponse : PlayerStatisticsTotalsResponse
    {
        public SeasonPlayerStatisticsResponse()
        {
        }

        public SeasonPlayerStatisticsResponse(PlayerStatisticsTotals totals)
            : base(totals)
        {
        }

        public PlayerSummaryResponse Player { get; init; } = new();

        /// <summary>
        /// The rosters the player played for in the season, in order of the first match. With the rosterId filter only that roster.
        /// </summary>
        public IReadOnlyList<RosterSummaryResponse> Rosters { get; init; } = [];
    }
}
