using FantasyVolleyballLeague.DataApi.Common.API.Paging;
using FantasyVolleyballLeague.DataApi.Features.Statistics.GetSeasonPlayerStatistics;
using FantasyVolleyballLeague.DataApi.IntegrationTests.Fixtures;
using FantasyVolleyballLeague.DataApi.IntegrationTests.Seeds;
using FantasyVolleyballLeague.VolleyballData.Domain;
using FantasyVolleyballLeague.VolleyballData.Domain.Lookups;

namespace FantasyVolleyballLeague.DataApi.IntegrationTests.Features.Statistics.GetSeasonPlayerStatistics
{
    public sealed class GetSeasonPlayerStatisticsQueryHandlerTests : IntegrationTestBase
    {
        private readonly League _men = new League("Men's league", 1, Country.Poland.Id, LeagueGender.Men.Id);
        private readonly MatchArena _arena;
        private readonly Player _jan = NameSeeds.Player("Jan Kowalski");
        private readonly Player _piotr = NameSeeds.Player("Piotr Nowak");
        private readonly Player _adam = NameSeeds.Player("Adam Zieliński");

        public GetSeasonPlayerStatisticsQueryHandlerTests(DataApiFactory factory)
            : base(factory)
        {
            _arena = new MatchArena(_men);
        }

        [Fact]
        public async Task HandleAsync_Should_ReturnNotFoundError_When_TheSeasonDoesNotExist()
        {
            var result = await HandleResult(new GetSeasonPlayerStatisticsQuery(EntityId.New()));

            result.ShouldBeError(NotFoundErrors.Season);
        }

        [Fact]
        public async Task HandleAsync_Should_SumTheLinesAndComputeThePercentagesFromTheSums()
        {
            var first = FullMatch(day: 1);
            var second = FullMatch(day: 2);
            await SeedSeason(
                first,
                second,
                StatisticsSeeds.Line(
                    first, _arena.Home, _jan, pointsTotal: 18, serveTotal: 15, serveErrors: 2, aces: 3,
                    receptionTotal: 20, receptionErrors: 1, receptionPositiveCount: 11, receptionPerfectCount: 6,
                    attackTotal: 25, attackErrors: 4, attackBlocked: 2, attackPoints: 13, blocks: 2),
                StatisticsSeeds.Line(
                    second, _arena.Home, _jan, pointsTotal: 5, serveTotal: 10, serveErrors: 1, aces: 0,
                    receptionTotal: 10, receptionErrors: 2, receptionPositiveCount: 2, receptionPerfectCount: 1,
                    attackTotal: 5, attackErrors: 1, attackBlocked: 0, attackPoints: 4, blocks: 1));

            var page = await Handle(new GetSeasonPlayerStatisticsQuery(_arena.Season.Id));

            var actual = page.ShouldNotBeNull().Items.ShouldHaveSingleItem();
            actual.Player.Id.ShouldBe(_jan.Id);
            actual.Player.FullName.ShouldBe("Jan Kowalski");
            actual.Rosters.ShouldHaveSingleItem().Name.ShouldBe(_arena.Home.Name);
            actual.MatchesPlayed.ShouldBe(2);
            actual.PointsTotal.ShouldBe(23);
            actual.PointsPerMatch.ShouldBe(11.5m);
            actual.ServeTotal.ShouldBe(25);
            actual.ServeErrors.ShouldBe(3);
            actual.Aces.ShouldBe(3);
            actual.ReceptionTotal.ShouldBe(30);
            actual.ReceptionErrors.ShouldBe(3);
            actual.ReceptionPositivePercent.ShouldBe(43.33m);
            actual.ReceptionPerfectPercent.ShouldBe(23.33m);
            actual.AttackTotal.ShouldBe(30);
            actual.AttackErrors.ShouldBe(5);
            actual.AttackBlocked.ShouldBe(2);
            actual.AttackPoints.ShouldBe(17);
            actual.AttackSuccessPercent.ShouldBe(56.67m);
            actual.AttackEfficiencyPercent.ShouldBe(33.33m);
            actual.Blocks.ShouldBe(3);
        }

        [Fact]
        public async Task HandleAsync_Should_NotCountAMatchWithoutActionsAsPlayed()
        {
            var played = FullMatch(day: 1);
            var onTheBench = FullMatch(day: 2);
            await SeedSeason(
                played,
                onTheBench,
                StatisticsSeeds.Line(played, _arena.Home, _jan, pointsTotal: 10, attackTotal: 20, attackPoints: 10),
                StatisticsSeeds.Line(onTheBench, _arena.Home, _jan, pointsTotal: 0, serveTotal: 0, receptionTotal: 0, attackTotal: 0, blocks: 0));

            var page = await Handle(new GetSeasonPlayerStatisticsQuery(_arena.Season.Id));

            var actual = page.ShouldNotBeNull().Items.ShouldHaveSingleItem();
            actual.MatchesPlayed.ShouldBe(1);
            actual.PointsPerMatch.ShouldBe(10m);
        }

        [Fact]
        public async Task HandleAsync_Should_LeaveALineWithoutAReceptionCountOutOfThePercentageOnly()
        {
            var first = FullMatch(day: 1);
            var second = FullMatch(day: 2);
            await SeedSeason(
                first,
                second,
                StatisticsSeeds.Line(first, _arena.Home, _jan, pointsTotal: 0, receptionTotal: 10, receptionPositiveCount: 5, receptionPerfectCount: 2),
                StatisticsSeeds.Line(second, _arena.Home, _jan, pointsTotal: 0, receptionTotal: 58, receptionPositiveCount: null, receptionPerfectCount: 10));

            var page = await Handle(new GetSeasonPlayerStatisticsQuery(_arena.Season.Id));

            var actual = page.ShouldNotBeNull().Items.ShouldHaveSingleItem();
            actual.ReceptionTotal.ShouldBe(68);
            actual.ReceptionPositivePercent.ShouldBe(50m);
            actual.ReceptionPerfectPercent.ShouldBe(17.65m);
        }

        [Fact]
        public async Task HandleAsync_Should_ReturnOneItemWithBothRosters_When_ThePlayerChangedClubs()
        {
            var first = FullMatch(day: 1);
            var second = FullMatch(day: 2);
            await SeedSeason(
                first,
                second,
                StatisticsSeeds.Line(first, _arena.Away, _jan, pointsTotal: 10),
                StatisticsSeeds.Line(second, _arena.Home, _jan, pointsTotal: 7));

            var page = await Handle(new GetSeasonPlayerStatisticsQuery(_arena.Season.Id));

            var actual = page.ShouldNotBeNull().Items.ShouldHaveSingleItem();
            actual.PointsTotal.ShouldBe(17);
            actual.Rosters.Select(roster => roster.Id).ShouldBe([_arena.Away.Id, _arena.Home.Id]);
        }

        [Fact]
        public async Task HandleAsync_Should_CountOnlyTheMatchesOfTheRoster_When_FilteredByRoster()
        {
            var first = FullMatch(day: 1);
            var second = FullMatch(day: 2);
            await SeedSeason(
                first,
                second,
                StatisticsSeeds.Line(first, _arena.Away, _jan, pointsTotal: 10),
                StatisticsSeeds.Line(second, _arena.Home, _jan, pointsTotal: 7),
                StatisticsSeeds.Line(first, _arena.Away, _piotr, pointsTotal: 3));

            var page = await Handle(new GetSeasonPlayerStatisticsQuery(_arena.Season.Id, RosterId: _arena.Home.Id));

            var actual = page.ShouldNotBeNull().Items.ShouldHaveSingleItem();
            actual.Player.Id.ShouldBe(_jan.Id);
            actual.PointsTotal.ShouldBe(7);
            actual.Rosters.ShouldHaveSingleItem().Id.ShouldBe(_arena.Home.Id);
        }

        [Fact]
        public async Task HandleAsync_Should_KeepTheMatchesOfBothClubs_When_FilteredByAPositionKnownAtOneClub()
        {
            var first = FullMatch(day: 1);
            var second = FullMatch(day: 2);
            await SeedSeason(
                first,
                second,
                NameSeeds.RosterPlayer(_arena.Away, _jan, position: null),
                NameSeeds.RosterPlayer(_arena.Home, _jan, position: PlayerPosition.Libero),
                NameSeeds.RosterPlayer(_arena.Home, _piotr, position: PlayerPosition.Setter),
                StatisticsSeeds.Line(first, _arena.Away, _jan, pointsTotal: 1),
                StatisticsSeeds.Line(second, _arena.Home, _jan, pointsTotal: 2),
                StatisticsSeeds.Line(second, _arena.Home, _piotr, pointsTotal: 9));

            var page = await Handle(new GetSeasonPlayerStatisticsQuery(_arena.Season.Id, Position: "libero"));

            var actual = page.ShouldNotBeNull().Items.ShouldHaveSingleItem();
            actual.Player.Id.ShouldBe(_jan.Id);
            actual.PointsTotal.ShouldBe(3);
        }

        [Fact]
        public async Task HandleAsync_Should_IgnoreThePositionFromAnotherSeason()
        {
            var match = FullMatch(day: 1);
            var nextSeason = new MatchArena(_men, startYear: 2024, homeName: "Rzeszów", awayName: "Gdańsk");
            await SeedSeason(
                match,
                NameSeeds.RosterPlayer(_arena.Home, _jan, position: PlayerPosition.OutsideHitter),
                StatisticsSeeds.Line(match, _arena.Home, _jan, pointsTotal: 1));
            await SeedAsync(nextSeason.Entities.Append(NameSeeds.RosterPlayer(nextSeason.Home, _jan, position: PlayerPosition.Libero)));

            var page = await Handle(new GetSeasonPlayerStatisticsQuery(_arena.Season.Id, Position: "libero"));

            page.ShouldNotBeNull().Items.ShouldBeEmpty();
        }

        [Theory]
        [InlineData(null, new[] { "Jan Kowalski", "Piotr Nowak", "Adam Zieliński" })]
        [InlineData("-blocks", new[] { "Piotr Nowak", "Adam Zieliński", "Jan Kowalski" })]
        [InlineData("-aces", new[] { "Adam Zieliński", "Jan Kowalski", "Piotr Nowak" })]
        [InlineData("-pointsPerMatch", new[] { "Piotr Nowak", "Jan Kowalski", "Adam Zieliński" })]
        [InlineData("-matchesPlayed,-points", new[] { "Jan Kowalski", "Piotr Nowak", "Adam Zieliński" })]
        [InlineData("-receptionPositivePercent", new[] { "Adam Zieliński", "Jan Kowalski", "Piotr Nowak" })]
        [InlineData("receptionPositivePercent", new[] { "Jan Kowalski", "Adam Zieliński", "Piotr Nowak" })]
        public async Task HandleAsync_Should_RankThePlayersByTheSort(string? sort, string[] expected)
        {
            await SeedRanking();

            var page = await Handle(new GetSeasonPlayerStatisticsQuery(_arena.Season.Id, Sort: sort));

            page.ShouldNotBeNull().Items.Select(item => item.Player.FullName).ShouldBe(expected);
        }

        [Fact]
        public async Task HandleAsync_Should_LeaveOutPlayersBelowTheMinimumReceptions()
        {
            await SeedRanking();

            var page = await Handle(new GetSeasonPlayerStatisticsQuery(_arena.Season.Id, MinReceptions: 100));

            page.ShouldNotBeNull().Items.ShouldHaveSingleItem().Player.Id.ShouldBe(_jan.Id);
            page.TotalCount.ShouldBe(1);
        }

        [Fact]
        public async Task HandleAsync_Should_ReturnTheRequestedPageAndTheTotalCount()
        {
            await SeedRanking();

            var page = await Handle(new GetSeasonPlayerStatisticsQuery(_arena.Season.Id, Offset: 1, Limit: 1));

            page.ShouldNotBeNull().Items.ShouldHaveSingleItem().Player.Id.ShouldBe(_piotr.Id);
            page.TotalCount.ShouldBe(3);
        }

        [Fact]
        public async Task HandleAsync_Should_ReturnThePlayersWithNullStatistics_When_TheSeasonIsLineupOnly()
        {
            var match = _arena.Match(sets: [(25, 20), (25, 20), (25, 20)], statisticsLevel: StatisticsLevel.LineupOnly);
            await SeedSeason(match, StatisticsSeeds.Line(match, _arena.Home, _jan, shirtNumber: 7));

            var page = await Handle(new GetSeasonPlayerStatisticsQuery(_arena.Season.Id));

            var actual = page.ShouldNotBeNull().Items.ShouldHaveSingleItem();
            actual.Player.Id.ShouldBe(_jan.Id);
            actual.Rosters.ShouldHaveSingleItem().Id.ShouldBe(_arena.Home.Id);
            actual.MatchesPlayed.ShouldBeNull();
            actual.PointsTotal.ShouldBeNull();
            actual.PointsPerMatch.ShouldBeNull();
            actual.ReceptionPositivePercent.ShouldBeNull();
        }

        [Fact]
        public async Task HandleAsync_Should_LeaveOutTheMatchesOfOtherSeasons()
        {
            var match = FullMatch(day: 1);
            var nextSeason = new MatchArena(_men, startYear: 2024, homeName: "Rzeszów", awayName: "Gdańsk");
            var nextMatch = nextSeason.Match(sets: [(25, 20), (25, 20), (25, 20)], statisticsLevel: StatisticsLevel.Full);
            await SeedSeason(match, StatisticsSeeds.Line(match, _arena.Home, _jan, pointsTotal: 1));
            await SeedAsync(nextSeason.Entities.Concat([nextMatch, StatisticsSeeds.Line(nextMatch, nextSeason.Home, _jan, pointsTotal: 20)]));

            var page = await Handle(new GetSeasonPlayerStatisticsQuery(_arena.Season.Id));

            page.ShouldNotBeNull().Items.ShouldHaveSingleItem().PointsTotal.ShouldBe(1);
        }

        // Jan: most points and many receptions. Piotr: best per match and in block, never receives. Adam: best server, one perfect reception.
        private async Task SeedRanking()
        {
            var first = FullMatch(day: 1);
            var second = FullMatch(day: 2);
            await SeedSeason(
                first,
                second,
                StatisticsSeeds.Line(first, _arena.Home, _jan, pointsTotal: 10, aces: 1, receptionTotal: 60, receptionPositiveCount: 30, blocks: 0),
                StatisticsSeeds.Line(second, _arena.Home, _jan, pointsTotal: 10, aces: 1, receptionTotal: 60, receptionPositiveCount: 30, blocks: 0),
                StatisticsSeeds.Line(first, _arena.Away, _piotr, pointsTotal: 15, aces: 0, receptionTotal: 0, receptionPositiveCount: 0, blocks: 8),
                StatisticsSeeds.Line(first, _arena.Away, _adam, pointsTotal: 6, aces: 5, receptionTotal: 1, receptionPositiveCount: 1, blocks: 1));
        }

        private Match FullMatch(int day)
        {
            return _arena.Match(
                date: new DateTimeOffset(2023, 10, day, 18, 0, 0, TimeSpan.Zero),
                sets: [(25, 20), (25, 20), (25, 20)],
                statisticsLevel: StatisticsLevel.Full);
        }

        private async Task SeedSeason(params Entity[] entities)
        {
            await SeedAsync(_men, _jan, _piotr, _adam);
            await SeedAsync(_arena.Entities.Concat(entities));
        }

        private async Task<PagedResponse<SeasonPlayerStatisticsResponse>> Handle(GetSeasonPlayerStatisticsQuery query)
        {
            return (await HandleResult(query)).ShouldBeSuccess();
        }

        private Task<Result<PagedResponse<SeasonPlayerStatisticsResponse>>> HandleResult(GetSeasonPlayerStatisticsQuery query)
        {
            return ExecuteDbContextAsync(dbContext =>
                new GetSeasonPlayerStatisticsQueryHandler(dbContext).HandleAsync(query, TestContext.Current.CancellationToken));
        }
    }
}
