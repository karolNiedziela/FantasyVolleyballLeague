namespace FantasyVolleyballLeague.DataApi.Features.Statistics.GetPlayerSeasonStatistics
{
    /// <summary>
    /// The statistics of the player summed over all seasons with statistics. Seasons with only lineups and matches
    /// missing from the source are not included, so the sums can be lower than in the real career.
    /// </summary>
    internal sealed record CareerStatisticsResponse : PlayerStatisticsTotalsResponse
    {
        public CareerStatisticsResponse()
        {
        }

        public CareerStatisticsResponse(PlayerStatisticsTotals totals)
            : base(totals)
        {
        }
    }
}
