namespace FantasyVolleyballLeague.DataApi.Common.API.Summaries
{
    internal sealed class PlayerSummaryResponse
    {
        public Guid Id { get; init; }

        public string FullName { get; init; } = string.Empty;
    }
}
