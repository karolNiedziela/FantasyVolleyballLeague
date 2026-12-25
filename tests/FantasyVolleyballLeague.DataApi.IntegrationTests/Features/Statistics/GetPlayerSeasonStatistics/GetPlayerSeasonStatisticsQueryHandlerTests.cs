using FantasyVolleyballLeague.DataApi.Features.Statistics.GetPlayerSeasonStatistics;
using FantasyVolleyballLeague.DataApi.IntegrationTests.Fixtures;
using FantasyVolleyballLeague.DataApi.IntegrationTests.Seeds;
using FantasyVolleyballLeague.VolleyballData.Domain;
using FantasyVolleyballLeague.VolleyballData.Domain.Lookups;

namespace FantasyVolleyballLeague.DataApi.IntegrationTests.Features.Statistics.GetPlayerSeasonStatistics
{
    public sealed class GetPlayerSeasonStatisticsQueryHandlerTests : IntegrationTestBase
    {
        private readonly League _men = new League("Men's league", 1, Country.Poland.Id, LeagueGender.Men.Id);
        private readonly League _menSecond = new League("Men's second league", 2, Country.Poland.Id, LeagueGender.Men.Id);
        private readonly Player _jan = NameSeeds.Player("Jan Kowalski");
        private readonly Player _piotr = NameSeeds.Player("Piotr Nowak");

        public GetPlayerSeasonStatisticsQueryHandlerTests(DataApiFactory factory)
            : base(factory)
        {
        }

        [Fact]
        public async Task HandleAsync_Should_ReturnNotFoundError_When_ThePlayerDoesNotExist()
        {
            var result = await HandleResult(EntityId.New());

            result.ShouldBeError(NotFoundErrors.Player);
        }

        [Fact]
        public async Task HandleAsync_Should_ReturnNoSeasonsAndNoCareer_When_ThePlayerHasNoMatches()
        {
            var arena = new MatchArena(_men);
            await Seed([arena], NameSeeds.RosterPlayer(arena.Home, _jan));

            var actual = await Handle();

            actual.Seasons.ShouldBeEmpty();
            actual.Career.ShouldBeNull();
        }

        [Fact]
        public async Task HandleAsync_Should_ComputeTheCareerFromTheSumsOfAllSeasons()
        {
            var older = new MatchArena(_men, startYear: 2022);
            var newer = new MatchArena(_men, startYear: 2023);
            var olderMatch = Match(older, month: 10);
            var newerFirst = Match(newer, month: 10);
            var newerSecond = Match(newer, month: 11);
            await Seed(
                [older, newer],
                olderMatch,
                newerFirst,
                newerSecond,
                StatisticsSeeds.Line(olderMatch, older.Home, _jan, pointsTotal: 10, receptionTotal: 10, receptionPositiveCount: 9, receptionPerfectCount: 5),
                StatisticsSeeds.Line(newerFirst, newer.Home, _jan, pointsTotal: 2, receptionTotal: 20, receptionPositiveCount: 1, receptionPerfectCount: 0),
                StatisticsSeeds.Line(newerSecond, newer.Home, _jan, pointsTotal: 3, receptionTotal: 10, receptionPositiveCount: 2, receptionPerfectCount: 0));

            var actual = await Handle();

            actual.Seasons.Select(season => season.PointsTotal).ShouldBe([5, 10]);
            actual.Seasons.Select(season => season.PointsPerMatch).ShouldBe([2.5m, 10m]);
            actual.Seasons.Select(season => season.ReceptionPositivePercent).ShouldBe([10m, 90m]);
            var career = actual.Career.ShouldNotBeNull();
            career.MatchesPlayed.ShouldBe(3);
            career.PointsTotal.ShouldBe(15);
            career.PointsPerMatch.ShouldBe(5m);
            career.ReceptionTotal.ShouldBe(40);
            career.ReceptionPositivePercent.ShouldBe(30m);
        }

        [Theory]
        [InlineData(10, 2, "Second")]
        [InlineData(2, 10, "First")]
        public async Task HandleAsync_Should_ListTheSeasonsNewestFirst_And_TheLeagueOfTheLastMatchFirstWithinAYear(
            int firstLeagueMonth,
            int secondLeagueMonth,
            string expectedLatest)
        {
            var oldest = new MatchArena(_men, startYear: 2021);
            var first = new MatchArena(_men, startYear: 2023, homeName: "First");
            var second = new MatchArena(_menSecond, startYear: 2023, homeName: "Second");
            var oldestMatch = Match(oldest, month: 10);
            var firstMatch = Match(first, firstLeagueMonth);
            var secondMatch = Match(second, secondLeagueMonth);
            await Seed(
                [oldest, first, second],
                oldestMatch,
                firstMatch,
                secondMatch,
                StatisticsSeeds.Line(oldestMatch, oldest.Home, _jan, pointsTotal: 1),
                StatisticsSeeds.Line(firstMatch, first.Home, _jan, pointsTotal: 2),
                StatisticsSeeds.Line(secondMatch, second.Home, _jan, pointsTotal: 3));

            var actual = await Handle();

            actual.Seasons.Select(season => season.Season.StartYear).ShouldBe([2023, 2023, 2021]);
            actual.Seasons[0].Rosters.ShouldHaveSingleItem().Name.ShouldBe(expectedLatest);
        }

        [Fact]
        public async Task HandleAsync_Should_ReturnOneSeasonWithBothRosters_When_ThePlayerChangedClubs()
        {
            var arena = new MatchArena(_men);
            var first = Match(arena, month: 10);
            var second = Match(arena, month: 11);
            await Seed(
                [arena],
                first,
                second,
                StatisticsSeeds.Line(first, arena.Away, _jan, pointsTotal: 10),
                StatisticsSeeds.Line(second, arena.Home, _jan, pointsTotal: 7));

            var actual = await Handle();

            var season = actual.Seasons.ShouldHaveSingleItem();
            season.PointsTotal.ShouldBe(17);
            season.Rosters.Select(roster => roster.Id).ShouldBe([arena.Away.Id, arena.Home.Id]);
        }

        [Fact]
        public async Task HandleAsync_Should_ListALineupOnlySeasonWithNulls_And_LeaveItOutOfTheCareer()
        {
            var lineupOnly = new MatchArena(_men, startYear: 2007);
            var full = new MatchArena(_men, startYear: 2008);
            var lineupMatch = Match(lineupOnly, month: 10, StatisticsLevel.LineupOnly);
            var fullMatch = Match(full, month: 10);
            await Seed(
                [lineupOnly, full],
                lineupMatch,
                fullMatch,
                StatisticsSeeds.Line(lineupMatch, lineupOnly.Home, _jan),
                StatisticsSeeds.Line(fullMatch, full.Home, _jan, pointsTotal: 12));

            var actual = await Handle();

            actual.Seasons.Select(season => season.Season.StartYear).ShouldBe([2008, 2007]);
            actual.Seasons[1].MatchesPlayed.ShouldBeNull();
            actual.Seasons[1].PointsTotal.ShouldBeNull();
            actual.Seasons[1].Rosters.ShouldHaveSingleItem().Id.ShouldBe(lineupOnly.Home.Id);
            var career = actual.Career.ShouldNotBeNull();
            career.MatchesPlayed.ShouldBe(1);
            career.PointsPerMatch.ShouldBe(12m);
        }

        [Fact]
        public async Task HandleAsync_Should_ReturnNoCareer_When_EverySeasonIsLineupOnly()
        {
            var arena = new MatchArena(_men, startYear: 2005);
            var match = Match(arena, month: 10, StatisticsLevel.LineupOnly);
            await Seed([arena], match, StatisticsSeeds.Line(match, arena.Home, _jan));

            var actual = await Handle();

            actual.Seasons.ShouldHaveSingleItem().PointsTotal.ShouldBeNull();
            actual.Career.ShouldBeNull();
        }

        [Fact]
        public async Task HandleAsync_Should_LeaveOutTheLinesOfOtherPlayers()
        {
            var arena = new MatchArena(_men, startYear: 2023);
            var otherSeason = new MatchArena(_men, startYear: 2022);
            var match = Match(arena, month: 10);
            var otherMatch = Match(otherSeason, month: 10);
            await Seed(
                [arena, otherSeason],
                match,
                otherMatch,
                StatisticsSeeds.Line(match, arena.Home, _jan, pointsTotal: 4),
                StatisticsSeeds.Line(match, arena.Away, _piotr, pointsTotal: 20),
                StatisticsSeeds.Line(otherMatch, otherSeason.Home, _piotr, pointsTotal: 30));

            var actual = await Handle();

            var season = actual.Seasons.ShouldHaveSingleItem();
            season.PointsTotal.ShouldBe(4);
            season.Rosters.ShouldHaveSingleItem().Id.ShouldBe(arena.Home.Id);
            actual.Career.ShouldNotBeNull().PointsTotal.ShouldBe(4);
        }

        [Fact]
        public async Task HandleAsync_Should_ReturnTheLeagueNameOfTheSeasonNextToTheCurrentOne()
        {
            var arena = new MatchArena(_men);
            arena.Season.SetLeagueName("Old league name");
            var match = Match(arena, month: 10);
            await Seed([arena], match, StatisticsSeeds.Line(match, arena.Home, _jan, pointsTotal: 1));

            var actual = await Handle();

            var season = actual.Seasons.ShouldHaveSingleItem();
            season.LeagueName.ShouldBe("Old league name");
            season.League.Id.ShouldBe(_men.Id);
            season.League.Name.ShouldBe("Men's league");
        }

        // The month decides the year: from July on it is the first year of the season, before that the second one.
        private static Match Match(MatchArena arena, int month, StatisticsLevel? statisticsLevel = null)
        {
            var year = month >= 7 ? arena.Season.StartYear : arena.Season.EndYear;

            return arena.Match(
                new DateTimeOffset(year, month, 1, 18, 0, 0, TimeSpan.Zero),
                sets: [(25, 20), (25, 20), (25, 20)],
                statisticsLevel: statisticsLevel ?? StatisticsLevel.Full);
        }

        private async Task Seed(MatchArena[] arenas, params Entity[] entities)
        {
            await SeedAsync(_men, _menSecond, _jan, _piotr);
            await SeedAsync(arenas.SelectMany(arena => arena.Entities).Concat(entities));
        }

        private async Task<PlayerSeasonStatisticsResponse> Handle()
        {
            var result = await HandleResult(_jan.Id);

            return result.ShouldBeSuccess();
        }

        private async Task<Result<PlayerSeasonStatisticsResponse>> HandleResult(Guid playerId)
        {
            return await ExecuteDbContextAsync(dbContext =>
                new GetPlayerSeasonStatisticsQueryHandler(dbContext).HandleAsync(
                    new GetPlayerSeasonStatisticsQuery(playerId),
                    TestContext.Current.CancellationToken));
        }
    }
}
