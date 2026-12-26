using FantasyVolleyballLeague.DataApi.Common.API.Summaries;

namespace FantasyVolleyballLeague.DataApi.Features.Matches.GetMatchById
{
    internal sealed record GetMatchByIdResponse
    {
        public Guid Id { get; init; }

        /// <summary>
        /// The id of the match on the league website; informational, not a key of this API.
        /// </summary>
        public int? ExternalId { get; init; }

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

        public int? Attendance { get; init; }

        public LeagueSummaryResponse League { get; init; } = new();

        public SeasonSummaryResponse Season { get; init; } = new();

        public RoundSummaryResponse Round { get; init; } = new();

        public RosterSummaryResponse HomeRoster { get; init; } = default!;

        public RosterSummaryResponse AwayRoster { get; init; } = default!;

        public int? HomeSetsWon { get; init; }

        public int? AwaySetsWon { get; init; }

        public IReadOnlyList<SetScoreResponse> Sets { get; init; } = [];

        public VenueResponse Venue { get; init; } = new();

        public OfficialsResponse Officials { get; init; } = new();

        public PlayerSummaryResponse? Mvp { get; init; }

        /// <summary>
        /// The awards won in the match, without the MVP. Players who tie have one entry each.
        /// </summary>
        public IReadOnlyList<MatchAwardResponse> Awards { get; init; } = [];
    }
}
