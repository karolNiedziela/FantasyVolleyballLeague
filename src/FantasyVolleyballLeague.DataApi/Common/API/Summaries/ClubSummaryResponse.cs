namespace FantasyVolleyballLeague.DataApi.Common.API.Summaries
{
    internal sealed record ClubSummaryResponse
    {
        public Guid Id { get; init; }

        public string Name { get; init; } = string.Empty;
    }
}
