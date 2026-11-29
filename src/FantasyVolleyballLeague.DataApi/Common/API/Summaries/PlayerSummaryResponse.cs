namespace FantasyVolleyballLeague.DataApi.Common.API.Summaries
{
    internal sealed record PlayerSummaryResponse
    {
        public Guid Id { get; init; }

        public string FullName { get; init; } = string.Empty;
    }
}
