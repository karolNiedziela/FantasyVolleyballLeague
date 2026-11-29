namespace FantasyVolleyballLeague.DataApi.Features.Statistics.GetMatchStatistics
{
    internal sealed record RosterStatisticsResponse
    {
        public Guid Id { get; init; }

        public string Name { get; init; } = string.Empty;

        public IReadOnlyList<MatchPlayerStatisticsResponse> Players { get; init; } = [];
    }
}
