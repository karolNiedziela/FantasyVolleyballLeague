using FantasyVolleyballLeague.Scraper.Models;
using FantasyVolleyballLeague.Scraper.Sources.Poland.Pls.Awards;
using FantasyVolleyballLeague.Scraper.Tests.Fixtures;
using HtmlAgilityPack;

namespace FantasyVolleyballLeague.Scraper.Tests.Sources.Poland.Pls
{
    public sealed class PlsSuperAceParserTests
    {
        [Fact]
        public void Parse_Should_ReadTheAceWithItsPlayerMatchAndSpeed()
        {
            var page = PlsSuperAceParser.Parse(Fixture.Load("superas_ranking_tour53_p1.html"));

            page.Rows[0].ShouldBe(new PlsSuperAceRow(1, new AceRecord
            {
                MatchId = 1104865,
                Player = new PlayerReference("Moritz Karlitzek", 1784),
                SpeedKmh = 132,
            }));
        }

        [Theory]
        [InlineData("superas_ranking_tour53_p1.html", 1)]
        [InlineData("superas_ranking_tour53_p8.html", 351)]
        public void Parse_Should_ReadEveryRowAndTheNumberOfPages(string fileName, int firstPosition)
        {
            var page = PlsSuperAceParser.Parse(Fixture.Load(fileName));

            page.Rows.Select(row => row.Position).ShouldBe(Enumerable.Range(firstPosition, 5));
            page.PageCount.ShouldBe(8);
        }

        [Fact]
        public void Parse_Should_ReturnNoRows_When_TheSeasonHasNoAces()
        {
            var page = PlsSuperAceParser.Parse(Fixture.Load("superas_ranking_tour52_empty.html"));

            page.Rows.ShouldBeEmpty();
        }

        [Fact]
        public void Parse_Should_Throw_When_ThePageHasNoRanking()
        {
            var document = Load("<main><h1>Ranking</h1></main>");

            Should.Throw<InvalidOperationException>(() => PlsSuperAceParser.Parse(document));
        }

        [Theory]
        [InlineData("/players/id/1784.html", "/games/id/1104865.html", "szybko")]
        [InlineData("/players/id/1784.html", "/games.html", "132 km/h")]
        [InlineData("/players.html", "/games/id/1104865.html", "132 km/h")]
        public void Parse_Should_Throw_When_ARowIsIncomplete(string playerUrl, string matchUrl, string speed)
        {
            var document = Load($"""
                <div class="ranking-table"><div>
                    <div class="position">1</div>
                    <div class="person"><a href="{playerUrl}">Jan Kowalski</a></div>
                    <div class="ranking-match"><a href="{matchUrl}">V S</a></div>
                    <span class="number">{speed}</span>
                </div></div>
                """);

            Should.Throw<InvalidOperationException>(() => PlsSuperAceParser.Parse(document));
        }

        private static HtmlDocument Load(string html)
        {
            var document = new HtmlDocument();
            document.LoadHtml(html);
            return document;
        }
    }
}
