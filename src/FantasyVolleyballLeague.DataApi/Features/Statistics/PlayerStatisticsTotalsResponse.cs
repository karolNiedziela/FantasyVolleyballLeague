namespace FantasyVolleyballLeague.DataApi.Features.Statistics
{
    /// <summary>
    /// The statistics of one player summed over several matches. Every statistic is null when those matches only have
    /// lineups (statistics level lineup_only); the percentages are computed from the sums.
    /// </summary>
    internal abstract record PlayerStatisticsTotalsResponse
    {
        protected PlayerStatisticsTotalsResponse()
        {
        }

        protected PlayerStatisticsTotalsResponse(PlayerStatisticsTotals totals)
        {
            if (totals.LinesWithStatistics == 0)
            {
                return;
            }

            MatchesPlayed = totals.MatchesPlayed;
            PointsTotal = totals.PointsTotal;
            PointsPerMatch = StatisticsRates.PerMatch(totals.PointsTotal, totals.MatchesPlayed);
            ServeTotal = totals.ServeTotal;
            ServeErrors = totals.ServeErrors;
            Aces = totals.Aces;
            ReceptionTotal = totals.ReceptionTotal;
            ReceptionErrors = totals.ReceptionErrors;
            ReceptionPositivePercent = StatisticsRates.Percent(totals.ReceptionPositiveCount, totals.ReceptionTotalWithPositiveCount);
            ReceptionPerfectPercent = StatisticsRates.Percent(totals.ReceptionPerfectCount, totals.ReceptionTotalWithPerfectCount);
            AttackTotal = totals.AttackTotal;
            AttackErrors = totals.AttackErrors;
            AttackBlocked = totals.AttackBlocked;
            AttackPoints = totals.AttackPoints;
            AttackSuccessPercent = StatisticsRates.Percent(totals.AttackPoints, totals.AttackTotal);
            AttackEfficiencyPercent = StatisticsRates.Percent(
                totals.AttackPoints - totals.AttackErrors - totals.AttackBlocked,
                totals.AttackTotal);
            Blocks = totals.Blocks;
        }

        /// <summary>
        /// Matches with at least one recorded action (serve, reception, attack, block or point).
        /// </summary>
        public int? MatchesPlayed { get; init; }

        public int? PointsTotal { get; init; }

        /// <summary>
        /// Points divided by the matches played.
        /// </summary>
        public decimal? PointsPerMatch { get; init; }

        public int? ServeTotal { get; init; }

        public int? ServeErrors { get; init; }

        public int? Aces { get; init; }

        public int? ReceptionTotal { get; init; }

        public int? ReceptionErrors { get; init; }

        /// <summary>
        /// Null when the player has no receptions.
        /// </summary>
        public decimal? ReceptionPositivePercent { get; init; }

        /// <summary>
        /// Null when the player has no receptions.
        /// </summary>
        public decimal? ReceptionPerfectPercent { get; init; }

        public int? AttackTotal { get; init; }

        public int? AttackErrors { get; init; }

        public int? AttackBlocked { get; init; }

        public int? AttackPoints { get; init; }

        /// <summary>
        /// Attack points / attacks. Null when the player has no attacks.
        /// </summary>
        public decimal? AttackSuccessPercent { get; init; }

        /// <summary>
        /// (Attack points - attack errors - blocked attacks) / attacks, so it can be negative. Null when the player has no attacks.
        /// </summary>
        public decimal? AttackEfficiencyPercent { get; init; }

        public int? Blocks { get; init; }
    }
}
