using FantasyVolleyballLeague.DataApi.Common.API.Paging;
using FantasyVolleyballLeague.DataApi.Common.API.Summaries;
using FantasyVolleyballLeague.DataApi.Features.Matches.GetMatches;
using FantasyVolleyballLeague.DataApi.Features.Matches.GetSeasonMatches;
using FantasyVolleyballLeague.DataApi.IntegrationTests.Fixtures;
using FantasyVolleyballLeague.DataApi.IntegrationTests.Seeds;
using FantasyVolleyballLeague.VolleyballData.Domain;
using FantasyVolleyballLeague.VolleyballData.Domain.Lookups;

namespace FantasyVolleyballLeague.DataApi.IntegrationTests.Features.Matches.GetSeasonMatches
{
    public sealed class GetSeasonMatchesQueryHandlerTests : IntegrationTestBase
    {
        private readonly League _men = new League("Men's league", 1, Country.Poland.Id, LeagueGender.Men.Id);

        public GetSeasonMatchesQueryHandlerTests(DataApiFactory factory)
            : base(factory)
        {
        }

        [Fact]
        public async Task HandleAsync_Should_ReturnNotFoundError_When_TheSeasonDoesNotExist()
        {
            var arena = new MatchArena(_men);
            await SeedAsync(_men);
            await SeedAsync(arena.Entities.Append(arena.Match()));

            var result = await HandleResult(new GetSeasonMatchesQuery(EntityId.New()));

            result.ShouldBeError(NotFoundErrors.Season);
        }

        [Fact]
        public async Task HandleAsync_Should_ReturnAnEmptyPage_When_TheSeasonHasNoMatches()
        {
            var arena = new MatchArena(_men);
            await SeedAsync(_men);
            await SeedAsync(arena.Entities);

            var page = await Handle(new GetSeasonMatchesQuery(arena.Season.Id));

            page.ShouldNotBeNull().Items.ShouldBeEmpty();
            page.TotalCount.ShouldBe(0);
        }

        [Fact]
        public async Task HandleAsync_Should_ReturnOnlyTheMatchesOfTheSeason_SortedByDate()
        {
            var arena = new MatchArena(_men, 2023);
            var otherSeason = new MatchArena(_men, 2022);
            var later = arena.Match(date: new DateTimeOffset(2023, 10, 2, 18, 0, 0, TimeSpan.Zero));
            var earlier = arena.Match(date: new DateTimeOffset(2023, 10, 1, 18, 0, 0, TimeSpan.Zero));
            await SeedAsync(_men);
            await SeedAsync(arena.Entities.Concat(otherSeason.Entities).Concat([later, earlier, otherSeason.Match()]));

            var page = await Handle(new GetSeasonMatchesQuery(arena.Season.Id));

            page.ShouldNotBeNull().Items.Select(match => match.Id).ShouldBe([earlier.Id, later.Id]);
            page.TotalCount.ShouldBe(2);
        }

        [Fact]
        public async Task HandleAsync_Should_FilterByRoundAndRoster()
        {
            var arena = new MatchArena(_men);
            var secondRound = SeasonSeeds.Round(arena.Phase, "Round 2", order: 2);
            var thirdClub = NameSeeds.Club(_men, "Rzeszów");
            var third = NameSeeds.Roster(_men, arena.Season, thirdClub, "Rzeszów");
            var firstRoundMatch = arena.Match();
            var secondRoundMatch = MatchSeeds.Match(_men, arena.Season, secondRound, arena.Home, third);
            await SeedAsync(_men);
            await SeedAsync(arena.Entities.Concat([secondRound, thirdClub, third, firstRoundMatch, secondRoundMatch]));

            var byRound = await Handle(new GetSeasonMatchesQuery(arena.Season.Id, RoundId: secondRound.Id));
            var byRoster = await Handle(new GetSeasonMatchesQuery(arena.Season.Id, RosterId: third.Id));
            var byBoth = await Handle(new GetSeasonMatchesQuery(arena.Season.Id, RoundId: arena.Round.Id, RosterId: third.Id));

            byRound.ShouldNotBeNull().Items.ShouldHaveSingleItem().Id.ShouldBe(secondRoundMatch.Id);
            byRoster.ShouldNotBeNull().Items.ShouldHaveSingleItem().Id.ShouldBe(secondRoundMatch.Id);
            byBoth.ShouldNotBeNull().Items.ShouldBeEmpty();
        }

        [Fact]
        public async Task HandleAsync_Should_FilterByStatusDateRangeAndStatistics()
        {
            var arena = new MatchArena(_men);
            var sets = new[] { (25, 20), (25, 20), (25, 20) };
            var scheduled = arena.Match(date: new DateTimeOffset(2023, 10, 10, 18, 0, 0, TimeSpan.Zero));
            var finishedInOctober = arena.Match(date: new DateTimeOffset(2023, 10, 5, 18, 0, 0, TimeSpan.Zero), sets: sets, statisticsLevel: StatisticsLevel.Full);
            var finishedInNovember = arena.Match(date: new DateTimeOffset(2023, 11, 5, 18, 0, 0, TimeSpan.Zero), sets: sets);
            await SeedAsync(_men);
            await SeedAsync(arena.Entities.Concat([scheduled, finishedInOctober, finishedInNovember]));
            var seasonId = arena.Season.Id;

            var byStatus = await Handle(new GetSeasonMatchesQuery(seasonId, Status: "scheduled"));
            var byDates = await Handle(new GetSeasonMatchesQuery(seasonId, DateFrom: new DateOnly(2023, 10, 1), DateTo: new DateOnly(2023, 10, 31)));
            var withStatistics = await Handle(new GetSeasonMatchesQuery(seasonId, HasStatistics: true));

            byStatus.ShouldNotBeNull().Items.ShouldHaveSingleItem().Id.ShouldBe(scheduled.Id);
            byDates.ShouldNotBeNull().Items.Select(match => match.Id).ShouldBe([finishedInOctober.Id, scheduled.Id]);
            withStatistics.ShouldNotBeNull().Items.ShouldHaveSingleItem().Id.ShouldBe(finishedInOctober.Id);
        }

        [Fact]
        public async Task HandleAsync_Should_ReturnTheSameMatchesAsTheListFilteredBySeason()
        {
            var arena = new MatchArena(_men);
            var matches = Enumerable.Range(1, 4)
                .Select(day => arena.Match(date: new DateTimeOffset(2023, 10, day, 18, 0, 0, TimeSpan.Zero), sets: [(25, 20), (25, 22), (25, 18)]))
                .ToList();
            await SeedAsync(_men);
            await SeedAsync(arena.Entities.Concat(matches));

            var alias = await Handle(new GetSeasonMatchesQuery(arena.Season.Id, Sort: "-date"));
            var list = await ExecuteDbContextAsync(dbContext =>
                new GetMatchesQueryHandler(dbContext).HandleAsync(new GetMatchesQuery(SeasonId: arena.Season.Id, Sort: "-date"), TestContext.Current.CancellationToken));

            alias.ShouldNotBeNull().TotalCount.ShouldBe(list.TotalCount);
            alias.Items.Select(match => match.Id).ShouldBe(list.Items.Select(match => match.Id));
        }

        [Fact]
        public async Task HandleAsync_Should_ReturnTheRequestedPageAndTheTotalCount()
        {
            var arena = new MatchArena(_men);
            var matches = Enumerable.Range(1, 5)
                .Select(day => arena.Match(date: new DateTimeOffset(2023, 10, day, 18, 0, 0, TimeSpan.Zero)))
                .ToList();
            await SeedAsync(_men);
            await SeedAsync(arena.Entities.Concat(matches));

            var page = await Handle(new GetSeasonMatchesQuery(arena.Season.Id, Offset: 1, Limit: 2));

            page.ShouldNotBeNull().TotalCount.ShouldBe(5);
            page.Items.Select(match => match.Id).ShouldBe([matches[1].Id, matches[2].Id]);
        }

        private async Task<PagedResponse<MatchSummaryResponse>> Handle(GetSeasonMatchesQuery query)
        {
            return (await HandleResult(query)).ShouldBeSuccess();
        }

        private Task<Result<PagedResponse<MatchSummaryResponse>>> HandleResult(GetSeasonMatchesQuery query)
        {
            return ExecuteDbContextAsync(dbContext =>
                new GetSeasonMatchesQueryHandler(dbContext).HandleAsync(query, TestContext.Current.CancellationToken));
        }
    }
}
