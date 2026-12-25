using FantasyVolleyballLeague.DataApi.Common.API.Summaries;

namespace FantasyVolleyballLeague.DataApi.Features.Statistics.GetPlayerSeasonStatistics
{
    /// <summary>
    /// The statistics of the player summed over one season of a league. Every statistic is null when the season only has
    /// lineups (statistics level lineup_only); the percentages are computed from the sums.
    /// </summary>
    internal sealed record SeasonStatisticsResponse : PlayerStatisticsTotalsResponse
    {
        public SeasonStatisticsResponse()
        {
        }

        public SeasonStatisticsResponse(PlayerStatisticsTotals totals)
            : base(totals)
        {
        }

        public SeasonSummaryResponse Season { get; init; } = new();

        /// <summary>
        /// The league with its current name.
        /// </summary>
        public LeagueSummaryResponse League { get; init; } = new();

        /// <summary>
        /// The name of the league in this season.
        /// </summary>
        public string LeagueName { get; init; } = string.Empty;

        /// <summary>
        /// The rosters the player played for in the season, in order of the first match.
        /// </summary>
        public IReadOnlyList<RosterSummaryResponse> Rosters { get; init; } = [];
    }
}
