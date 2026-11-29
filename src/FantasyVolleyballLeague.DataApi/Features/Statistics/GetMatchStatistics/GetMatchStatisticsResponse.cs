namespace FantasyVolleyballLeague.DataApi.Features.Statistics.GetMatchStatistics
{
    internal sealed record GetMatchStatisticsResponse
    {
        public Guid MatchId { get; init; }

        /// <summary>
        /// Code of the statistics level: none (no players listed), lineup_only (players without statistics) or full.
        /// </summary>
        public string StatisticsLevel { get; init; } = string.Empty;

        public RosterStatisticsResponse HomeRoster { get; init; } = new();

        public RosterStatisticsResponse AwayRoster { get; init; } = new();
    }
}
