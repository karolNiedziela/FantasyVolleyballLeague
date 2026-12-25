using FantasyVolleyballLeague.DataApi.Common.API.Summaries;

namespace FantasyVolleyballLeague.DataApi.Features.Statistics.GetSeasonPlayerStatistics
{
    /// <summary>
    /// The statistics of one player summed over a season. Every statistic is null when the season only has lineups
    /// (statistics level lineup_only); the percentages are computed from the sums.
    /// </summary>
    internal sealed record SeasonPlayerStatisticsResponse
    {
        public PlayerSummaryResponse Player { get; init; } = new();

        /// <summary>
        /// The rosters the player played for in the season, in order of the first match. With the rosterId filter only that roster.
        /// </summary>
        public IReadOnlyList<RosterSummaryResponse> Rosters { get; init; } = [];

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
