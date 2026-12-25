namespace FantasyVolleyballLeague.DataApi.Features.Statistics
{
    internal static class StatisticsRoutes
    {
        public const string OfMatch = "/matches/{matchId:guid}/statistics";

        public const string OfPlayer = "/players/{playerId:guid}/statistics";

        public const string OfPlayerSeasons = "/players/{playerId:guid}/season-statistics";

        public const string OfSeasonPlayers = "/seasons/{seasonId:guid}/player-statistics";

        public const string Tag = "Statistics";
    }
}
