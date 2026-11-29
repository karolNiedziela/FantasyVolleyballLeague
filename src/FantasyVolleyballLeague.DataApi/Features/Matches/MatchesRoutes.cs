namespace FantasyVolleyballLeague.DataApi.Features.Matches
{
    internal static class MatchesRoutes
    {
        public const string Resource = "/matches";

        public const string ResourceById = Resource + "/{id:guid}";

        public const string BySeason = "/seasons/{seasonId:guid}/matches";

        public const string ByRound = "/rounds/{roundId:guid}/matches";

        public const string ByRoster = "/rosters/{rosterId:guid}/matches";

        public const string Tag = "Matches";
    }
}
