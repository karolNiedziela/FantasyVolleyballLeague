using FantasyVolleyballLeague.DataApi.Common.API.Paging;
using FantasyVolleyballLeague.DataApi.Features.Statistics.GetPlayerStatistics;
using FantasyVolleyballLeague.DataApi.IntegrationTests.Fixtures;
using FantasyVolleyballLeague.DataApi.IntegrationTests.Seeds;
using FantasyVolleyballLeague.VolleyballData.Domain;
using FantasyVolleyballLeague.VolleyballData.Domain.Lookups;

namespace FantasyVolleyballLeague.DataApi.IntegrationTests.Features.Statistics.GetPlayerStatistics
{
    public sealed class GetPlayerStatisticsQueryHandlerTests : IntegrationTestBase
    {
        private static readonly (int Home, int Away)[] Sets = [(25, 20), (25, 20), (25, 20)];

        private readonly League _men = new League("Men's league", 1, Country.Poland.Id, LeagueGender.Men.Id);

        public GetPlayerStatisticsQueryHandlerTests(DataApiFactory factory)
            : base(factory)
        {
        }

        [Fact]
        public async Task HandleAsync_Should_ReturnNotFoundError_When_ThePlayerDoesNotExist()
        {
            var result = await HandleResult(new GetPlayerStatisticsQuery(EntityId.New()));

            result.ShouldBeError(NotFoundErrors.Player);
        }

        [Fact]
        public async Task HandleAsync_Should_ReturnAnEmptyPage_When_ThePlayerHasNoStatistics()
        {
            var player = NameSeeds.Player("Jan Kowalski");
            await SeedAsync(_men, player);

            var page = await Handle(new GetPlayerStatisticsQuery(player.Id));

            page.ShouldNotBeNull().Items.ShouldBeEmpty();
            page.TotalCount.ShouldBe(0);
        }

        [Fact]
        public async Task HandleAsync_Should_ReturnEveryStatisticTheRosterAndTheMatchOfALine()
        {
            var arena = new MatchArena(_men);
            var match = arena.Match(date: new DateTimeOffset(2023, 10, 1, 17, 30, 0, TimeSpan.Zero), sets: [(25, 20), (22, 25), (25, 23), (25, 18)], statisticsLevel: StatisticsLevel.Full);
            var player = NameSeeds.Player("Jan Kowalski");
            var line = StatisticsSeeds.Line(
                match,
                arena.Away,
                player,
                shirtNumber: 7,
                pointsTotal: 18,
                serveTotal: 15,
                serveErrors: 2,
                aces: 3,
                receptionTotal: 20,
                receptionErrors: 1,
                receptionPositivePercent: 55.5m,
                receptionPerfectPercent: 30.25m,
                attackTotal: 25,
                attackErrors: 4,
                attackBlocked: 2,
                attackPoints: 13,
                attackSuccessPercent: 28m,
                blocks: 2);
            await SeedAsync(_men, player);
            await SeedAsync(arena.Entities.Concat([match, line]));

            var page = await Handle(new GetPlayerStatisticsQuery(player.Id));

            var actual = page.ShouldNotBeNull().Items.ShouldHaveSingleItem();
            actual.Roster.Id.ShouldBe(arena.Away.Id);
            actual.Roster.Name.ShouldBe(arena.Away.Name);
            actual.Match.Id.ShouldBe(match.Id);
            actual.Match.StatisticsLevel.ShouldBe("full");
            actual.Match.HomeRoster.Id.ShouldBe(arena.Home.Id);
            actual.Match.HomeSetsWon.ShouldBe(3);
            actual.Match.Sets.Count.ShouldBe(4);
            actual.ShirtNumber.ShouldBe(7);
            actual.PointsTotal.ShouldBe(18);
            actual.ServeTotal.ShouldBe(15);
            actual.ServeErrors.ShouldBe(2);
            actual.Aces.ShouldBe(3);
            actual.ReceptionTotal.ShouldBe(20);
            actual.ReceptionErrors.ShouldBe(1);
            actual.ReceptionPositivePercent.ShouldBe(55.5m);
            actual.ReceptionPerfectPercent.ShouldBe(30.25m);
            actual.AttackTotal.ShouldBe(25);
            actual.AttackErrors.ShouldBe(4);
            actual.AttackBlocked.ShouldBe(2);
            actual.AttackPoints.ShouldBe(13);
            actual.AttackSuccessPercent.ShouldBe(28m);
            actual.Blocks.ShouldBe(2);
        }

        [Fact]
        public async Task HandleAsync_Should_ReturnNullStatistics_When_TheMatchIsLineupOnly()
        {
            var arena = new MatchArena(_men);
            var match = arena.Match(sets: Sets, statisticsLevel: StatisticsLevel.LineupOnly);
            var player = NameSeeds.Player("Jan Kowalski");
            await SeedAsync(_men, player);
            await SeedAsync(arena.Entities.Concat([match, StatisticsSeeds.Line(match, arena.Home, player, shirtNumber: 7)]));

            var page = await Handle(new GetPlayerStatisticsQuery(player.Id));

            var actual = page.ShouldNotBeNull().Items.ShouldHaveSingleItem();
            actual.Match.StatisticsLevel.ShouldBe("lineup_only");
            actual.ShirtNumber.ShouldBe(7);
            actual.PointsTotal.ShouldBeNull();
            actual.AttackSuccessPercent.ShouldBeNull();
        }

        [Fact]
        public async Task HandleAsync_Should_ReturnOnlyTheLinesOfThePlayer()
        {
            var arena = new MatchArena(_men);
            var match = arena.Match(sets: Sets, statisticsLevel: StatisticsLevel.Full);
            var player = NameSeeds.Player("Jan Kowalski");
            var other = NameSeeds.Player("Piotr Nowak");
            await SeedAsync(_men, player, other);
            await SeedAsync(arena.Entities.Concat(
            [
                match,
                StatisticsSeeds.Line(match, arena.Home, player, pointsTotal: 10),
                StatisticsSeeds.Line(match, arena.Away, other, pointsTotal: 20)
            ]));

            var page = await Handle(new GetPlayerStatisticsQuery(player.Id));

            page.ShouldNotBeNull().Items.ShouldHaveSingleItem().PointsTotal.ShouldBe(10);
            page.TotalCount.ShouldBe(1);
        }

        [Fact]
        public async Task HandleAsync_Should_SortByDate_NewestFirstByDefault()
        {
            var arena = new MatchArena(_men);
            var player = NameSeeds.Player("Jan Kowalski");
            var matches = Enumerable.Range(1, 3)
                .Select(day => arena.Match(date: new DateTimeOffset(2023, 10, day, 18, 0, 0, TimeSpan.Zero), sets: Sets, statisticsLevel: StatisticsLevel.Full))
                .ToList();
            await SeedAsync(_men, player);
            await SeedAsync(arena.Entities.Concat(matches).Concat(matches.Select(match => StatisticsSeeds.Line(match, arena.Home, player, pointsTotal: 1))));

            var newestFirst = await Handle(new GetPlayerStatisticsQuery(player.Id));
            var oldestFirst = await Handle(new GetPlayerStatisticsQuery(player.Id, Sort: "date"));

            newestFirst.ShouldNotBeNull().Items.Select(item => item.Match.Id).ShouldBe([matches[2].Id, matches[1].Id, matches[0].Id]);
            oldestFirst.ShouldNotBeNull().Items.Select(item => item.Match.Id).ShouldBe([matches[0].Id, matches[1].Id, matches[2].Id]);
        }

        [Fact]
        public async Task HandleAsync_Should_FilterBySeasonAndLeague()
        {
            var second = new League("Second league", 2, Country.Poland.Id, LeagueGender.Men.Id);
            var arena = new MatchArena(_men);
            var otherSeason = new MatchArena(_men, startYear: 2024, homeName: "Rzeszów", awayName: "Gdańsk");
            var otherLeague = new MatchArena(second, homeName: "Katowice", awayName: "Olsztyn");
            var player = NameSeeds.Player("Jan Kowalski");
            var inSeason = arena.Match(sets: Sets, statisticsLevel: StatisticsLevel.Full);
            var inOtherSeason = otherSeason.Match(sets: Sets, statisticsLevel: StatisticsLevel.Full);
            var inOtherLeague = otherLeague.Match(sets: Sets, statisticsLevel: StatisticsLevel.Full);
            await SeedAsync(_men, second, player);
            await SeedAsync(arena.Entities.Concat(otherSeason.Entities).Concat(otherLeague.Entities).Concat(
            [
                inSeason,
                inOtherSeason,
                inOtherLeague,
                StatisticsSeeds.Line(inSeason, arena.Home, player, pointsTotal: 1),
                StatisticsSeeds.Line(inOtherSeason, otherSeason.Home, player, pointsTotal: 2),
                StatisticsSeeds.Line(inOtherLeague, otherLeague.Home, player, pointsTotal: 3)
            ]));

            var bySeason = await Handle(new GetPlayerStatisticsQuery(player.Id, SeasonId: otherSeason.Season.Id));
            var byLeague = await Handle(new GetPlayerStatisticsQuery(player.Id, LeagueId: second.Id));
            var all = await Handle(new GetPlayerStatisticsQuery(player.Id));

            bySeason.ShouldNotBeNull().Items.ShouldHaveSingleItem().Match.Id.ShouldBe(inOtherSeason.Id);
            byLeague.ShouldNotBeNull().Items.ShouldHaveSingleItem().Match.Id.ShouldBe(inOtherLeague.Id);
            all.ShouldNotBeNull().TotalCount.ShouldBe(3);
        }

        [Fact]
        public async Task HandleAsync_Should_FilterByTheDateRange_InclusiveOfBothUtcDays()
        {
            var arena = new MatchArena(_men);
            var player = NameSeeds.Player("Jan Kowalski");
            var before = arena.Match(date: new DateTimeOffset(2023, 9, 30, 23, 59, 0, TimeSpan.Zero), sets: Sets, statisticsLevel: StatisticsLevel.Full);
            var first = arena.Match(date: new DateTimeOffset(2023, 10, 1, 0, 0, 0, TimeSpan.Zero), sets: Sets, statisticsLevel: StatisticsLevel.Full);
            var last = arena.Match(date: new DateTimeOffset(2023, 10, 31, 23, 59, 0, TimeSpan.Zero), sets: Sets, statisticsLevel: StatisticsLevel.Full);
            var after = arena.Match(date: new DateTimeOffset(2023, 11, 1, 0, 0, 0, TimeSpan.Zero), sets: Sets, statisticsLevel: StatisticsLevel.Full);
            var matches = new[] { before, first, last, after };
            await SeedAsync(_men, player);
            await SeedAsync(arena.Entities.Concat(matches).Concat(matches.Select(match => StatisticsSeeds.Line(match, arena.Home, player, pointsTotal: 1))));

            var page = await Handle(new GetPlayerStatisticsQuery(player.Id, DateFrom: new DateOnly(2023, 10, 1), DateTo: new DateOnly(2023, 10, 31), Sort: "date"));

            page.ShouldNotBeNull().Items.Select(item => item.Match.Id).ShouldBe([first.Id, last.Id]);
        }

        [Fact]
        public async Task HandleAsync_Should_ShowTheRosterOfEachLine_When_ThePlayerChangedClubs()
        {
            var first = new MatchArena(_men, startYear: 2023);
            var second = new MatchArena(_men, startYear: 2024, homeName: "Rzeszów", awayName: "Gdańsk");
            var player = NameSeeds.Player("Jan Kowalski");
            var firstMatch = first.Match(date: new DateTimeOffset(2023, 10, 1, 18, 0, 0, TimeSpan.Zero), sets: Sets, statisticsLevel: StatisticsLevel.Full);
            var secondMatch = second.Match(date: new DateTimeOffset(2024, 10, 1, 18, 0, 0, TimeSpan.Zero), sets: Sets, statisticsLevel: StatisticsLevel.Full);
            await SeedAsync(_men, player);
            await SeedAsync(first.Entities.Concat(second.Entities).Concat(
            [
                firstMatch,
                secondMatch,
                StatisticsSeeds.Line(firstMatch, first.Home, player, pointsTotal: 1),
                StatisticsSeeds.Line(secondMatch, second.Away, player, pointsTotal: 2)
            ]));

            var page = await Handle(new GetPlayerStatisticsQuery(player.Id, Sort: "date"));

            page.ShouldNotBeNull().Items.Select(item => item.Roster.Id).ShouldBe([first.Home.Id, second.Away.Id]);
        }

        [Fact]
        public async Task HandleAsync_Should_ReturnTheRequestedPageAndTheTotalCount()
        {
            var arena = new MatchArena(_men);
            var player = NameSeeds.Player("Jan Kowalski");
            var matches = Enumerable.Range(1, 5)
                .Select(day => arena.Match(date: new DateTimeOffset(2023, 10, day, 18, 0, 0, TimeSpan.Zero), sets: Sets, statisticsLevel: StatisticsLevel.Full))
                .ToList();
            await SeedAsync(_men, player);
            await SeedAsync(arena.Entities.Concat(matches).Concat(matches.Select(match => StatisticsSeeds.Line(match, arena.Home, player, pointsTotal: 1))));

            var page = await Handle(new GetPlayerStatisticsQuery(player.Id, Sort: "date", Offset: 1, Limit: 2));

            page.ShouldNotBeNull().TotalCount.ShouldBe(5);
            page.Items.Select(item => item.Match.Id).ShouldBe([matches[1].Id, matches[2].Id]);
        }

        private async Task<PagedResponse<PlayerStatisticsResponse>> Handle(GetPlayerStatisticsQuery query)
        {
            return (await HandleResult(query)).ShouldBeSuccess();
        }

        private Task<Result<PagedResponse<PlayerStatisticsResponse>>> HandleResult(GetPlayerStatisticsQuery query)
        {
            return ExecuteDbContextAsync(dbContext =>
                new GetPlayerStatisticsQueryHandler(dbContext).HandleAsync(query, TestContext.Current.CancellationToken));
        }
    }
}
