using FantasyVolleyballLeague.DataApi.Common.API.Summaries;

namespace FantasyVolleyballLeague.DataApi.Features.Matches.GetMatchById
{
    internal sealed record MatchAwardResponse
    {
        /// <summary>
        /// Code of the award.
        /// </summary>
        public string Award { get; init; } = string.Empty;

        public PlayerSummaryResponse Player { get; init; } = new();

        public AwardedServeResponse? Serve { get; init; }
    }
}
