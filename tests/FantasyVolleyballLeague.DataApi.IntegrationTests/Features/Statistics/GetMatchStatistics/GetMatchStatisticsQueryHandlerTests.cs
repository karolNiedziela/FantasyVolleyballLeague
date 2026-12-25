using FantasyVolleyballLeague.DataApi.Features.Statistics.GetMatchStatistics;
using FantasyVolleyballLeague.DataApi.IntegrationTests.Fixtures;
using FantasyVolleyballLeague.DataApi.IntegrationTests.Seeds;
using FantasyVolleyballLeague.VolleyballData.Domain;
using FantasyVolleyballLeague.VolleyballData.Domain.Lookups;

namespace FantasyVolleyballLeague.DataApi.IntegrationTests.Features.Statistics.GetMatchStatistics
{
    public sealed class GetMatchStatisticsQueryHandlerTests : IntegrationTestBase
    {
        private static readonly (int Home, int Away)[] Sets = [(25, 20), (25, 20), (25, 20)];

        private readonly League _men = new League("Men's league", 1, Country.Poland.Id, LeagueGender.Men.Id);

        public GetMatchStatisticsQueryHandlerTests(DataApiFactory factory)
            : base(factory)
        {
        }

        [Fact]
        public async Task HandleAsync_Should_ReturnNotFoundError_When_TheMatchDoesNotExist()
        {
            var arena = new MatchArena(_men);
            await SeedAsync(_men);
            await SeedAsync(arena.Entities.Append(arena.Match()));

            var result = await HandleResult(EntityId.New());

            result.ShouldBeError(NotFoundErrors.Match);
        }

        [Fact]
        public async Task HandleAsync_Should_ReturnEveryStatisticOfALine()
        {
            var arena = new MatchArena(_men);
            var match = arena.Match(sets: Sets, statisticsLevel: StatisticsLevel.Full);
            var player = NameSeeds.Player("Jan Kowalski");
            var line = StatisticsSeeds.Line(
                match,
                arena.Home,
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

            var response = await Handle(match.Id);

            response.ShouldNotBeNull();
            response.MatchId.ShouldBe(match.Id);
            response.StatisticsLevel.ShouldBe("full");
            var actual = response.HomeRoster.Players.ShouldHaveSingleItem();
            actual.Player.Id.ShouldBe(player.Id);
            actual.Player.FullName.ShouldBe("Jan Kowalski");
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
        public async Task HandleAsync_Should_GroupThePlayersIntoTheHomeAndTheAwayRoster()
        {
            var arena = new MatchArena(_men);
            var match = arena.Match(sets: Sets, statisticsLevel: StatisticsLevel.Full);
            var homePlayer = NameSeeds.Player("Jan Kowalski");
            var awayPlayer = NameSeeds.Player("Piotr Nowak");
            await SeedAsync(_men, homePlayer, awayPlayer);
            await SeedAsync(arena.Entities.Concat(
            [
                match,
                StatisticsSeeds.Line(match, arena.Home, homePlayer, shirtNumber: 1, pointsTotal: 10),
                StatisticsSeeds.Line(match, arena.Away, awayPlayer, shirtNumber: 1, pointsTotal: 12)
            ]));

            var response = await Handle(match.Id);

            response.ShouldNotBeNull();
            response.HomeRoster.Id.ShouldBe(arena.Home.Id);
            response.HomeRoster.Name.ShouldBe(arena.Home.Name);
            response.HomeRoster.Players.ShouldHaveSingleItem().Player.Id.ShouldBe(homePlayer.Id);
            response.AwayRoster.Id.ShouldBe(arena.Away.Id);
            response.AwayRoster.Name.ShouldBe(arena.Away.Name);
            response.AwayRoster.Players.ShouldHaveSingleItem().Player.Id.ShouldBe(awayPlayer.Id);
        }

        [Fact]
        public async Task HandleAsync_Should_OrderThePlayersByShirtNumberWithoutOneLast_ThenByName()
        {
            var arena = new MatchArena(_men);
            var match = arena.Match(sets: Sets, statisticsLevel: StatisticsLevel.Full);
            var number12 = NameSeeds.Player("Adam Zieliński");
            var number3 = NameSeeds.Player("Bartosz Wiśniewski");
            var lukasz = NameSeeds.Player("Łukasz Lewandowski");
            var leon = NameSeeds.Player("Leon Mazur");
            await SeedAsync(_men, number12, number3, lukasz, leon);
            await SeedAsync(arena.Entities.Concat(
            [
                match,
                StatisticsSeeds.Line(match, arena.Home, lukasz),
                StatisticsSeeds.Line(match, arena.Home, number12, shirtNumber: 12),
                StatisticsSeeds.Line(match, arena.Home, leon),
                StatisticsSeeds.Line(match, arena.Home, number3, shirtNumber: 3)
            ]));

            var response = await Handle(match.Id);

            response.ShouldNotBeNull().HomeRoster.Players.Select(line => line.Player.Id)
                .ShouldBe([number3.Id, number12.Id, leon.Id, lukasz.Id]);
        }

        [Fact]
        public async Task HandleAsync_Should_ReturnThePlayersWithNullStatistics_When_TheMatchIsLineupOnly()
        {
            var arena = new MatchArena(_men);
            var match = arena.Match(sets: Sets, statisticsLevel: StatisticsLevel.LineupOnly);
            var player = NameSeeds.Player("Jan Kowalski");
            await SeedAsync(_men, player);
            await SeedAsync(arena.Entities.Concat([match, StatisticsSeeds.Line(match, arena.Home, player, shirtNumber: 7)]));

            var response = await Handle(match.Id);

            response.ShouldNotBeNull().StatisticsLevel.ShouldBe("lineup_only");
            var actual = response.HomeRoster.Players.ShouldHaveSingleItem();
            actual.ShirtNumber.ShouldBe(7);
            actual.PointsTotal.ShouldBeNull();
            actual.AttackSuccessPercent.ShouldBeNull();
            actual.Blocks.ShouldBeNull();
        }

        [Fact]
        public async Task HandleAsync_Should_ReturnBothRostersWithEmptyLists_When_TheMatchHasNoStatistics()
        {
            var arena = new MatchArena(_men);
            var match = arena.Match();
            await SeedAsync(_men);
            await SeedAsync(arena.Entities.Append(match));

            var response = await Handle(match.Id);

            response.ShouldNotBeNull().StatisticsLevel.ShouldBe("none");
            response.HomeRoster.Id.ShouldBe(arena.Home.Id);
            response.HomeRoster.Players.ShouldBeEmpty();
            response.AwayRoster.Id.ShouldBe(arena.Away.Id);
            response.AwayRoster.Players.ShouldBeEmpty();
        }

        [Fact]
        public async Task HandleAsync_Should_LeaveOutTheLinesOfOtherMatches()
        {
            var arena = new MatchArena(_men);
            var match = arena.Match(sets: Sets, statisticsLevel: StatisticsLevel.Full);
            var other = arena.Match(sets: Sets, statisticsLevel: StatisticsLevel.Full);
            var player = NameSeeds.Player("Jan Kowalski");
            await SeedAsync(_men, player);
            await SeedAsync(arena.Entities.Concat(
            [
                match,
                other,
                StatisticsSeeds.Line(match, arena.Home, player, pointsTotal: 10),
                StatisticsSeeds.Line(other, arena.Home, player, pointsTotal: 20)
            ]));

            var response = await Handle(match.Id);

            response.ShouldNotBeNull().HomeRoster.Players.ShouldHaveSingleItem().PointsTotal.ShouldBe(10);
            response.AwayRoster.Players.ShouldBeEmpty();
        }

        private async Task<GetMatchStatisticsResponse> Handle(Guid matchId)
        {
            return (await HandleResult(matchId)).ShouldBeSuccess();
        }

        private Task<Result<GetMatchStatisticsResponse>> HandleResult(Guid matchId)
        {
            return ExecuteDbContextAsync(dbContext =>
                new GetMatchStatisticsQueryHandler(dbContext).HandleAsync(new GetMatchStatisticsQuery(matchId), TestContext.Current.CancellationToken));
        }
    }
}
