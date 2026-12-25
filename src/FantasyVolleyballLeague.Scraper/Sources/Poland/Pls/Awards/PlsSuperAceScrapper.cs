using FantasyVolleyballLeague.Scraper.Models;
using FantasyVolleyballLeague.Shared.Constants;
using HtmlAgilityPack;

namespace FantasyVolleyballLeague.Scraper.Sources.Poland.Pls.Awards
{
    internal static class PlsSuperAceScrapper
    {
        /// <summary>
        /// The award was introduced in 2026/27, so earlier seasons are not requested from the website.
        /// </summary>
        private const int FirstSeason = 2026;

        /// <returns><c>null</c> when the season has no aces in the ranking.</returns>
        public static async Task<AwardRecord?> GetAwardAsync(LeagueOptions league, Season season, PlaywrightSession session)
        {
            if (season.StartYear < FirstSeason)
            {
                return null;
            }

            var aces = await GetAcesAsync(league, season, session);
            if (aces.Count == 0)
            {
                return null;
            }

            return new AwardRecord
            {
                ScrapedAtUtc = DateTime.UtcNow,
                League = league.Key,
                Season = season.Reference,
                Award = AwardCodes.RedBullSuperAce,
                Aces = aces,
            };
        }

        private static async Task<IReadOnlyList<AceRecord>> GetAcesAsync(LeagueOptions league, Season season, PlaywrightSession session)
        {
            // Without the season id the website shows the current season, whatever season was asked for.
            var tour = season.Tour ?? throw new InvalidOperationException($"Season {season.Name} has no id on the website.");

            var firstPage = await LoadPageAsync(league, tour, page: 1, session);
            var rows = new List<PlsSuperAceRow>(firstPage.Rows);
            for (var page = 2; page <= firstPage.PageCount; page++)
            {
                var nextPage = await LoadPageAsync(league, tour, page, session);
                rows.AddRange(nextPage.Rows);
            }

            return ToAces(rows);
        }

        /// <summary>
        /// The aces of all pages. Positions other than 1, 2, 3... mean that a page is missing or that the ranking
        /// changed while it was read.
        /// </summary>
        internal static IReadOnlyList<AceRecord> ToAces(IReadOnlyList<PlsSuperAceRow> rows)
        {
            var positions = rows.Select(row => row.Position);
            if (!positions.SequenceEqual(Enumerable.Range(1, rows.Count)))
            {
                throw new InvalidOperationException("The Super As ranking is incomplete: its positions are not consecutive.");
            }

            return [.. rows.Select(row => row.Ace)];
        }

        private static async Task<PlsSuperAcePage> LoadPageAsync(LeagueOptions league, int tour, int page, PlaywrightSession session)
        {
            var document = new HtmlDocument();
            document.LoadHtml(await session.GetHtmlAsync(PlsUrls.SuperAceRanking(league, tour, page)));
            return PlsSuperAceParser.Parse(document);
        }
    }
}
