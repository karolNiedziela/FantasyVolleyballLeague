using FantasyVolleyballLeague.Scraper.Sources.Poland.Pls.Matches;
using FantasyVolleyballLeague.Scraper.Tests.Fixtures;
using HtmlAgilityPack;

namespace FantasyVolleyballLeague.Scraper.Tests.Sources.Poland.Pls
{
    public sealed class PlsPlayerStatisticsParserTests
    {
        private const string TableColoredMatch = "match_5604.html";
        private const string ArchiveMatch = "match_1000675.html";

        [Theory]
        [InlineData(TableColoredMatch, true)]
        [InlineData(ArchiveMatch, false)]
        public void CanParse_Should_DetectTheTableColoredEra(string fixture, bool expected)
        {
            PlsTableColoredParser.CanParse(Fixture.Load(fixture)).ShouldBe(expected);
        }

        [Fact]
        public void TableColoredGetPlayers_Should_ReadTheFirstPlayerOfTheHomeTable()
        {
            var home = PlsTableColoredParser.GetPlayers(Fixture.Load(TableColoredMatch), 0);

            var first = home[0];
            (first.Number, first.Name, first.ExternalId).ShouldBe((1, "Mariusz Schamlewski", 1516));
        }

        [Fact]
        public void TableColoredGetPlayers_Should_ReadNumberIdAndPointsOfEveryPlayer()
        {
            var document = Fixture.Load(TableColoredMatch);
            var players = PlsTableColoredParser.GetPlayers(document, 0)
                .Concat(PlsTableColoredParser.GetPlayers(document, 1))
                .ToList();

            players.ShouldNotBeEmpty();
            players.ShouldAllBe(player => player.Number != null && player.ExternalId != null && player.PointsTotal != null);
        }

        [Fact]
        public void TableColoredGetPlayers_Should_DeriveTheReceptionCountsFromThePercentages()
        {
            var document = Fixture.Load(TableColoredMatch);
            var receivers = PlsTableColoredParser.GetPlayers(document, 0)
                .Concat(PlsTableColoredParser.GetPlayers(document, 1))
                .Where(player => player.ReceptionTotal > 0)
                .ToList();

            receivers.ShouldNotBeEmpty();
            foreach (var receiver in receivers)
            {
                var total = receiver.ReceptionTotal!.Value;
                receiver.ReceptionPositiveCount.ShouldNotBeNull();
                receiver.ReceptionPerfectCount.ShouldNotBeNull();
                $"{Math.Round(100m * receiver.ReceptionPositiveCount.Value / total, MidpointRounding.AwayFromZero)}%".ShouldBe(receiver.ReceptionPositivePercent);
                $"{Math.Round(100m * receiver.ReceptionPerfectCount.Value / total, MidpointRounding.AwayFromZero)}%".ShouldBe(receiver.ReceptionPerfectPercent);
            }
        }

        [Fact]
        public void TableColoredGetPlayers_Should_ReturnDifferentPlayersForTheHomeAndAwayTables()
        {
            var document = Fixture.Load(TableColoredMatch);
            var home = PlsTableColoredParser.GetPlayers(document, 0);
            var away = PlsTableColoredParser.GetPlayers(document, 1);

            home.Select(player => player.ExternalId).Intersect(away.Select(player => player.ExternalId)).ShouldBeEmpty();
        }

        [Fact]
        public void TableColoredGetPlayers_Should_Throw_When_TheTableDoesNotExist()
        {
            var document = Fixture.Load(ArchiveMatch);

            var exception = Should.Throw<InvalidOperationException>(() => PlsTableColoredParser.GetPlayers(document, 1));

            exception.Message.ShouldContain("Stats table 1 not found");
        }

        [Fact]
        public void ArchiveGetPlayers_Should_ReadTheLineupWithoutStatistics()
        {
            var home = PlsArchiveTableParser.GetPlayers(Fixture.Load(ArchiveMatch), 0);

            var wlazly = home.Where(player => player.ExternalId == 1522).ShouldHaveSingleItem();
            (wlazly.Name, wlazly.Number).ShouldBe(("Mariusz Wlazły", 2));
            wlazly.PointsTotal.ShouldBeNull();
        }

        [Fact]
        public void ArchiveGetPlayers_Should_ReturnDifferentPlayersForTheHomeAndAwayTables()
        {
            var document = Fixture.Load(ArchiveMatch);
            var home = PlsArchiveTableParser.GetPlayers(document, 0);
            var away = PlsArchiveTableParser.GetPlayers(document, 1);

            away.ShouldNotBeEmpty();
            home.Select(player => player.ExternalId).Intersect(away.Select(player => player.ExternalId)).ShouldBeEmpty();
        }

        [Theory]
        [InlineData("match_1104808.html", true)]
        [InlineData("match_1104989.html", false)]
        [InlineData(TableColoredMatch, false)]
        public void WidgetParserDetectsWidgetEra(string fixture, bool expected)
        {
            PlsWidgetParser.CanParse(Fixture.Load(fixture)).ShouldBe(expected);
        }

        [Fact]
        public void WidgetParse_Should_DeriveTheReceptionCountsWithTheWidgetRule()
        {
            // A made-up row in the widget's markup: 14 receptions, 64% positive, 28% perfect (4/14 = 28.57%, which
            // the widget shows as 28, so the rounding rule of the table era would find no count).
            var document = new HtmlDocument();
            document.LoadHtml("""
                <div class="table match">
                  <div class="table-row">
                    <div>11</div>
                    <div><span class="name">Anna Testowa</span></div>
                    <div>1 2 3</div>
                    <div><div class="columns-item">6</div></div>
                    <div><div class="columns-item">10</div><div class="columns-item">1</div><div class="columns-item">2</div></div>
                    <div><div class="columns-item">14</div><div class="columns-item">0</div><div class="columns-item">64%</div><div class="columns-item">28%</div></div>
                    <div><div class="columns-item">12</div><div class="columns-item">2</div><div class="columns-item">1</div><div class="columns-item">4</div><div class="columns-item">8%</div></div>
                    <div><div class="columns-item">0</div></div>
                    <div></div>
                  </div>
                </div>
                """);

            var player = PlsWidgetParser.Parse(document).ShouldHaveSingleItem();

            player.Name.ShouldBe("Anna Testowa");
            (player.ReceptionTotal, player.ReceptionPositivePercent, player.ReceptionPerfectPercent).ShouldBe((14, "64%", "28%"));
            (player.ReceptionPositiveCount, player.ReceptionPerfectCount).ShouldBe((9, 4));
        }
    }
}
