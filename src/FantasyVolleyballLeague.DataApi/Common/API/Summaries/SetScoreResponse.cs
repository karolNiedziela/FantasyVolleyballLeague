namespace FantasyVolleyballLeague.DataApi.Common.API.Summaries
{
    internal sealed record SetScoreResponse
    {
        public int HomePoints { get; init; }

        public int AwayPoints { get; init; }
    }
}
