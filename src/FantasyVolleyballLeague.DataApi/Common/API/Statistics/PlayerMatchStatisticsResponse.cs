namespace FantasyVolleyballLeague.DataApi.Common.API.Statistics
{
    /// <summary>
    /// The statistics of one player in one match. Every counting statistic is null when the match has none
    /// (statistics level lineup_only); the percentages are 0-100.
    /// </summary>
    internal abstract record PlayerMatchStatisticsResponse
    {
        public int? ShirtNumber { get; init; }

        public int? PointsTotal { get; init; }

        public int? ServeTotal { get; init; }

        public int? ServeErrors { get; init; }

        public int? Aces { get; init; }

        public int? ReceptionTotal { get; init; }

        public int? ReceptionErrors { get; init; }

        public decimal? ReceptionPositivePercent { get; init; }

        public decimal? ReceptionPerfectPercent { get; init; }

        public int? AttackTotal { get; init; }

        public int? AttackErrors { get; init; }

        public int? AttackBlocked { get; init; }

        public int? AttackPoints { get; init; }

        public decimal? AttackEfficiencyPercent { get; init; }

        public int? Blocks { get; init; }
    }
}
