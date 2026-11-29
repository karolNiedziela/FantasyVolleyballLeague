namespace FantasyVolleyballLeague.DataApi.Common.API.Summaries
{
    internal sealed record MatchSummaryResponse
    {
        public Guid Id { get; init; }

        public DateTimeOffset? Date { get; init; }

        public bool IsTimeConfirmed { get; init; }

        public string? MatchNumber { get; init; }

        /// <summary>
        /// Code of the match status: scheduled or finished.
        /// </summary>
        public string Status { get; init; } = string.Empty;

        /// <summary>
        /// Code of the statistics level: none, lineup_only or full.
        /// </summary>
        public string StatisticsLevel { get; init; } = string.Empty;

        public RosterSummaryResponse HomeRoster { get; init; } = default!;

        public RosterSummaryResponse AwayRoster { get; init; } = default!;

        public int? HomeSetsWon { get; init; }

        public int? AwaySetsWon { get; init; }

        public IReadOnlyList<SetScoreResponse> Sets { get; init; } = [];
    }
}
