namespace FantasyVolleyballLeague.DataApi.Common.API.Summaries
{
    internal sealed record StageSummaryResponse
    {
        public string Name { get; init; } = string.Empty;

        public int Order { get; init; }
    }
}
