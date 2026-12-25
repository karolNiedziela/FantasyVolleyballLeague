namespace FantasyVolleyballLeague.DataApi.Features.Statistics
{
    /// <summary>
    /// The summed match lines of one player. Percentages are computed from these sums, never averaged over matches.
    /// </summary>
    internal sealed record PlayerStatisticsTotals
    {
        public Guid PlayerOrSeasonId { get; init; }

        /// <summary>
        /// 0 when the player only has lineup-only lines, so the zero sums below mean "unknown".
        /// </summary>
        public int LinesWithStatistics { get; init; }

        public int MatchesPlayed { get; init; }

        public int PointsTotal { get; init; }

        public int ServeTotal { get; init; }

        public int ServeErrors { get; init; }

        public int Aces { get; init; }

        public int ReceptionTotal { get; init; }

        public int ReceptionErrors { get; init; }

        public int ReceptionPositiveCount { get; init; }

        /// <summary>
        /// Receptions of the lines whose positive count is known: the base of the positive percentage.
        /// </summary>
        public int ReceptionTotalWithPositiveCount { get; init; }

        public int ReceptionPerfectCount { get; init; }

        /// <summary>
        /// Receptions of the lines whose perfect count is known: the base of the perfect percentage.
        /// </summary>
        public int ReceptionTotalWithPerfectCount { get; init; }

        public int AttackTotal { get; init; }

        public int AttackErrors { get; init; }

        public int AttackBlocked { get; init; }

        public int AttackPoints { get; init; }

        public int Blocks { get; init; }
    }
}
