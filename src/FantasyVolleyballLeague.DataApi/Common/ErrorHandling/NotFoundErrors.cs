namespace FantasyVolleyballLeague.DataApi.Common.ErrorHandling
{
    internal static class NotFoundErrors
    {
        public static readonly Error League = new("League.NotFound", "The league does not exist.");

        public static readonly Error Season = new("Season.NotFound", "The season does not exist.");

        public static readonly Error Round = new("Round.NotFound", "The round does not exist.");

        public static readonly Error Match = new("Match.NotFound", "The match does not exist.");

        public static readonly Error Roster = new("Roster.NotFound", "The roster does not exist.");

        public static readonly Error Player = new("Player.NotFound", "The player does not exist.");
    }
}
