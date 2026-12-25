using System.Globalization;
using System.Text.RegularExpressions;
using FantasyVolleyballLeague.Scraper.Extensions;
using FantasyVolleyballLeague.Scraper.Models;
using HtmlAgilityPack;

namespace FantasyVolleyballLeague.Scraper.Sources.Poland.Pls.Awards
{
    /// <summary>
    /// Parses a page of the season ranking of the Red Bull Super As: every ace of at least 100 km/h, fastest first.
    /// A page that cannot be read completely throws <see cref="InvalidOperationException"/>: with a skipped row the
    /// award could go to the wrong player.
    /// </summary>
    internal static partial class PlsSuperAceParser
    {
        public static PlsSuperAcePage Parse(HtmlDocument document)
        {
            var root = document.DocumentNode;
            if (root.FindDescendantWithClass("p", "superas-ranking-empty") is not null)
            {
                return new PlsSuperAcePage([], PageCount: 1);
            }

            var rowNodes = root.FindDescendantWithClass("div", "ranking-table")?.Elements("div").ToList() ?? [];
            if (rowNodes.Count == 0)
            {
                throw new InvalidOperationException("The Super As ranking was not found on the page.");
            }

            return new PlsSuperAcePage([.. rowNodes.Select(ParseRow)], ParsePageCount(root));
        }

        private static PlsSuperAceRow ParseRow(HtmlNode row)
        {
            var positionText = row.FindDescendantWithClass("div", "position")?.InnerText;
            var position = HtmlNodeExtensions.ParseIntOrNull(positionText);
            var playerLink = row.Elements("div").FirstOrDefault(div => div.HasClass("person"))?.Descendants("a").FirstOrDefault();
            var playerId = PlsExternalIds.FromPlayerUrl(Href(playerLink));
            var matchLink = row.FindDescendantWithClass("div", "ranking-match")?.Descendants("a").FirstOrDefault();
            var matchId = PlsExternalIds.FromMatchUrl(Href(matchLink));
            var speed = ParseSpeed(row.FindDescendantWithClass("span", "number"));

            if (position is null || playerLink is null || playerId is null || matchId is null || speed is null)
            {
                throw new InvalidOperationException(
                    $"Incomplete row in the Super As ranking: position '{positionText}', player {playerId}, match {matchId}, speed {speed}.");
            }

            return new PlsSuperAceRow(position.Value, new AceRecord
            {
                MatchId = matchId.Value,
                Player = new PlayerReference(playerLink.CleanText(), playerId),
                SpeedKmh = speed.Value,
            });
        }

        private static string? Href(HtmlNode? link)
        {
            return link?.GetAttributeValue("href", string.Empty);
        }

        private static int? ParseSpeed(HtmlNode? node)
        {
            var match = SpeedRegex().Match(node?.CleanText() ?? string.Empty);
            return match.Success ? int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture) : null;
        }

        /// <summary>
        /// The highest page number among the paging links, because the numbers in between are shortened to "…".
        /// </summary>
        private static int ParsePageCount(HtmlNode root)
        {
            var links = root.FindDescendantWithClass("div", "paging")?.Descendants("a") ?? [];
            var pages = links
                .Select(link => PageRegex().Match(link.GetAttributeValue("href", string.Empty)))
                .Where(match => match.Success)
                .Select(match => int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture));

            return pages.DefaultIfEmpty(1).Max();
        }

        [GeneratedRegex(@"^(\d{1,3}) km/h$")]
        private static partial Regex SpeedRegex();

        [GeneratedRegex(@"/p/(\d{1,4})/")]
        private static partial Regex PageRegex();
    }
}
