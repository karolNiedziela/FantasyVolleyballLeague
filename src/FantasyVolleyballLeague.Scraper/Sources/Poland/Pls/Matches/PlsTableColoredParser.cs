using FantasyVolleyballLeague.Scraper.Extensions;
using FantasyVolleyballLeague.Scraper.Models;
using HtmlAgilityPack;

namespace FantasyVolleyballLeague.Scraper.Sources.Poland.Pls.Matches
{
    /// <summary>
    /// Player statistics of seasons 2008/09–2018/19, rendered as two <c>table.table-colored</c> tables
    /// (home first). Row header: <c>&lt;th&gt;&lt;span&gt;&amp;nbsp;1 &amp;nbsp;&lt;/span&gt;&lt;a href="/players/id/1516/..."&gt;Name&lt;/a&gt;&lt;/th&gt;</c>.
    /// </summary>
    internal static class PlsTableColoredParser
    {
        public static bool CanParse(HtmlDocument document)
        {
            return GetTables(document).Count >= 2;
        }

        public static IReadOnlyList<PlayerMatchStatistics> GetPlayers(HtmlDocument document, int tableIndex)
        {
            var tables = GetTables(document);
            if (tables.Count <= tableIndex)
            {
                throw new InvalidOperationException($"Stats table {tableIndex} not found");
            }

            return tables[tableIndex]
                .SelectNodes(".//tbody/tr")
                ?.Select(ParsePlayerRow)
                .OfType<PlayerMatchStatistics>()
                .ToList() ?? [];
        }

        private static List<HtmlNode> GetTables(HtmlDocument document)
        {
            return [.. document.DocumentNode.FindDescendantsWithClass("table", "table-colored")];
        }

        private static PlayerMatchStatistics? ParsePlayerRow(HtmlNode row)
        {
            var th = row.Element("th");
            var link = th?.Descendants("a").FirstOrDefault(a => PlsExternalIds.FromPlayerUrl(a.GetAttributeValue("href", string.Empty)) is not null);
            if (th is null || link is null)
            {
                return null;
            }

            var cells = row.Elements("td")
                .Select(td => td.CleanText())
                .ToArray();

            // td columns: 0-4=sets, 5=PointsTotal, 6=BP, 7=Bilans,
            //   8=ServeTotal, 9=ServeErrors, 10=Aces, 11=ServeEff%,
            //   12=ReceptionTotal, 13=ReceptionErrors, 14=Pos%, 15=Perf%,
            //   16=AttackTotal, 17=AttackErrors, 18=Blocked, 19=AttackPts, 20=Skut%, 21=Eff%,
            //   22=Blocks, 23=Wyblok, 24=Obrona, 25=Asysta
            var receptionTotal = cells.IntAt(12);
            var receptionPositivePercent = cells.TextAt(14);
            var receptionPerfectPercent = cells.TextAt(15);

            return new PlayerMatchStatistics
            {
                Number = HtmlNodeExtensions.ParseIntOrNull(th.Element("span")?.InnerText),
                Name = link.CleanText(),
                ExternalId = PlsExternalIds.FromPlayerUrl(link.GetAttributeValue("href", string.Empty)),
                PointsTotal = cells.IntAt(5),
                ServeTotal = cells.IntAt(8),
                ServeErrors = cells.IntAt(9),
                Aces = cells.IntAt(10),
                ReceptionTotal = receptionTotal,
                ReceptionErrors = cells.IntAt(13),
                ReceptionPositivePercent = receptionPositivePercent,
                ReceptionPerfectPercent = receptionPerfectPercent,
                ReceptionPositiveCount = PlsReceptionCounts.FromRoundedPercent(receptionTotal, receptionPositivePercent),
                ReceptionPerfectCount = PlsReceptionCounts.FromRoundedPercent(receptionTotal, receptionPerfectPercent),
                AttackTotal = cells.IntAt(16),
                AttackErrors = cells.IntAt(17),
                AttackBlocked = cells.IntAt(18),
                AttackPoints = cells.IntAt(19),
                AttackEfficiencyPercent = cells.TextAt(20),
                Blocks = cells.IntAt(22),
            };
        }
    }
}
