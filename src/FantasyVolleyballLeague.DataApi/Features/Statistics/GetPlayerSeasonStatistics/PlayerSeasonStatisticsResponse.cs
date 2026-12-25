namespace FantasyVolleyballLeague.DataApi.Features.Statistics.GetPlayerSeasonStatistics
{
    internal sealed record PlayerSeasonStatisticsResponse
    {
        /// <summary>
        /// The seasons the player has matches in, newest first. A player with matches in two leagues in one year has two items.
        /// </summary>
        public IReadOnlyList<SeasonStatisticsResponse> Seasons { get; init; } = [];

        /// <summary>
        /// Null when no season has statistics: the player has no matches, or only seasons with lineups.
        /// </summary>
        public CareerStatisticsResponse? Career { get; init; }
    }
}
