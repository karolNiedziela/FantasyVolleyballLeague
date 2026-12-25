using FantasyVolleyballLeague.Scraper.Extensions;
using FantasyVolleyballLeague.Scraper.Models;
using HtmlAgilityPack;

namespace FantasyVolleyballLeague.Scraper.Sources.Poland.Pls.Matches
{
    /// <summary>
    /// Player statistics of seasons 2019/20+, rendered client-side by volleystation widgets
    /// (<c>iframe.widget-team-a</c> = home, <c>iframe.widget-team-b</c> = away).
    /// The widget does not expose player ids.
    /// </summary>
    internal static class PlsWidgetParser
    {
        public const string HomeIframeClass = "widget-team-a";
        public const string AwayIframeClass = "widget-team-b";

        private const int MinRowItems = 8;

        public static bool CanParse(HtmlDocument matchDocument)
        {
            return GetIframeSource(matchDocument, HomeIframeClass) is not null;
        }

        public static async Task<IReadOnlyList<PlayerMatchStatistics>> GetPlayersAsync(
            PlsWidgetLoader loader, PlaywrightSession session, HtmlDocument matchDocument, string iframeClass)
        {
            var iframeSource = GetIframeSource(matchDocument, iframeClass)
                ?? throw new InvalidOperationException($"Iframe '{iframeClass}' not found");

            var widgetDocument = new HtmlDocument();
            widgetDocument.LoadHtml(await loader.LoadHtmlAsync(session, iframeSource));

            return Parse(widgetDocument);
        }

        public static IReadOnlyList<PlayerMatchStatistics> Parse(HtmlDocument widgetDocument)
        {
            var tableMatchNode = widgetDocument.DocumentNode.FindDescendantWithClass("div", "table", "match")
                ?? throw new InvalidOperationException("Widget table (div.table.match) not found");

            return tableMatchNode.Descendants("div")
                .Where(div => div.HasClass("table-row") && !div.HasClass("table-header") && !div.HasClass("summary"))
                .Select(ParsePlayerRow)
                .OfType<PlayerMatchStatistics>()
                .ToList();
        }

        private static string? GetIframeSource(HtmlDocument matchDocument, string iframeClass)
        {
            var source = matchDocument.DocumentNode.FindDescendantWithClass("iframe", iframeClass)
                ?.GetAttributeValue("src", string.Empty);

            return string.IsNullOrEmpty(source) ? null : HtmlEntity.DeEntitize(source);
        }

        private static PlayerMatchStatistics? ParsePlayerRow(HtmlNode row)
        {
            var items = row.ChildNodes
                .Where(n => n.NodeType == HtmlNodeType.Element)
                .ToArray();

            var name = items.ElementAtOrDefault(1)?.FindDescendantWithClass("span", "name")?.CleanText();
            if (items.Length < MinRowItems || string.IsNullOrEmpty(name))
            {
                return null;
            }

            // items: [0]=number, [1]=name, [2]=sets, [3]=points, [4]=serve,
            //        [5]=reception, [6]=attack, [7]=block, [8]=other
            var points = GetColumns(items[3]);
            var serve = GetColumns(items[4]);
            var reception = GetColumns(items[5]);
            var attack = GetColumns(items[6]);
            var block = GetColumns(items[7]);
            var receptionTotal = reception.IntAt(0);
            var receptionPositivePercent = reception.TextAt(2);
            var receptionPerfectPercent = reception.TextAt(3);

            return new PlayerMatchStatistics
            {
                Number = HtmlNodeExtensions.ParseIntOrNull(items[0].InnerText),
                Name = name,
                PointsTotal = points.IntAt(0),
                ServeTotal = serve.IntAt(0),
                ServeErrors = serve.IntAt(1),
                Aces = serve.IntAt(2),
                ReceptionTotal = receptionTotal,
                ReceptionErrors = reception.IntAt(1),
                ReceptionPositivePercent = receptionPositivePercent,
                ReceptionPerfectPercent = receptionPerfectPercent,
                ReceptionPositiveCount = PlsReceptionCounts.FromWidgetPercent(receptionTotal, receptionPositivePercent),
                ReceptionPerfectCount = PlsReceptionCounts.FromWidgetPercent(receptionTotal, receptionPerfectPercent),
                AttackTotal = attack.IntAt(0),
                AttackErrors = attack.IntAt(1),
                AttackBlocked = attack.IntAt(2),
                AttackPoints = attack.IntAt(3),
                AttackEfficiencyPercent = attack.TextAt(4),
                Blocks = block.IntAt(0),
            };
        }

        private static string[] GetColumns(HtmlNode section)
        {
            return [.. section.Descendants("div")
                .Where(d => d.HasClass("columns-item"))
                .Select(d => d.CleanText())];
        }
    }
}
