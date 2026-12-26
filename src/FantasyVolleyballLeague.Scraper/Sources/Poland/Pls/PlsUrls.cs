using System.Globalization;

namespace FantasyVolleyballLeague.Scraper.Sources.Poland.Pls
{
    /// <summary>
    /// URL patterns of the PLS websites, relative to <see cref="LeagueOptions.BaseUrl"/>.
    /// </summary>
    internal static class PlsUrls
    {
        public static string Games(LeagueOptions league)
        {
            return $"{league.BaseUrl}/games.html";
        }

        public static string Teams(LeagueOptions league)
        {
            return $"{league.BaseUrl}/teams.html";
        }

        public static string Match(LeagueOptions league, int matchId)
        {
            return $"{league.BaseUrl}/games/action/show/id/{matchId.ToString(CultureInfo.InvariantCulture)}.html";
        }

        public static string Team(LeagueOptions league, int clubId, int? tour)
        {
            var club = clubId.ToString(CultureInfo.InvariantCulture);
            return tour is null
                ? $"{league.BaseUrl}/teams/id/{club}.html"
                : $"{league.BaseUrl}/teams/id/{club}/tour/{tour.Value.ToString(CultureInfo.InvariantCulture)}.html";
        }

        /// <summary>
        /// The women's sites redirect <c>/players/</c> to their <c>/zawodnicy/</c> pages.
        /// </summary>
        public static string Player(LeagueOptions league, int playerId, int? tour)
        {
            var player = playerId.ToString(CultureInfo.InvariantCulture);
            return tour is null
                ? $"{league.BaseUrl}/players/id/{player}.html"
                : $"{league.BaseUrl}/players/id/{player}/tour/{tour.Value.ToString(CultureInfo.InvariantCulture)}.html";
        }

        /// <summary>
        /// A page (from 1) of the Super As season ranking, on the <c>superas</c> subdomain of the league's website.
        /// </summary>
        public static string SuperAceRanking(LeagueOptions league, int tour, int page)
        {
            var baseUrl = league.BaseUrl.Replace("://www.", "://superas.", StringComparison.Ordinal);
            var pageNumber = page.ToString(CultureInfo.InvariantCulture);
            var tourId = tour.ToString(CultureInfo.InvariantCulture);
            return $"{baseUrl}/super-as/p/{pageNumber}/rankingScope/season/tour/{tourId}/action/ranking.html";
        }
    }
}
