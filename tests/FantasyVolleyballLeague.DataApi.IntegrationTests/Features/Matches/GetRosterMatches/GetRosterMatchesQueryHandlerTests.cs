using FantasyVolleyballLeague.DataApi.Common.API.Paging;
using FantasyVolleyballLeague.DataApi.Common.API.Summaries;
using FantasyVolleyballLeague.DataApi.Features.Matches.GetMatches;
using FantasyVolleyballLeague.DataApi.Features.Matches.GetRosterMatches;
using FantasyVolleyballLeague.DataApi.IntegrationTests.Fixtures;
using FantasyVolleyballLeague.DataApi.IntegrationTests.Seeds;
using FantasyVolleyballLeague.VolleyballData.Domain;
using FantasyVolleyballLeague.VolleyballData.Domain.Lookups;

namespace FantasyVolleyballLeague.DataApi.IntegrationTests.Features.Matches.GetRosterMatches
{
    public sealed class GetRosterMatchesQueryHandlerTests : IntegrationTestBase
    {
        private readonly League _men = new League("Men's league", 1, Country.Poland.Id, LeagueGender.Men.Id);

        public GetRosterMatchesQueryHandlerTests(DataApiFactory factory)
            : base(factory)
        {
        }

        [Fact]
        public async Task HandleAsync_Should_ReturnNotFoundError_When_TheRosterDoesNotExist()
        {
            var arena = new MatchArena(_men);
            await SeedAsync(_men);
            await SeedAsync(arena.Entities.Append(arena.Match()));

            var result = await HandleResult(new GetRosterMatchesQuery(EntityId.New()));

            result.ShouldBeError(NotFoundErrors.Roster);
        }

        [Fact]
        public async Task HandleAsync_Should_ReturnAnEmptyPage_When_TheRosterHasNoMatches()
        {
            var arena = new MatchArena(_men);
            await SeedAsync(_men);
            await SeedAsync(arena.Entities);

            var page = await Handle(new GetRosterMatchesQuery(arena.Home.Id));

            page.ShouldNotBeNull().Items.ShouldBeEmpty();
            page.TotalCount.ShouldBe(0);
        }

        [Fact]
        public async Task HandleAsync_Should_ReturnTheMatchesPlayedAtHomeAndAway_SortedByDate()
        {
            var arena = new MatchArena(_men);
            var thirdClub = NameSeeds.Club(_men, "Rzeszów");
            var third = NameSeeds.Roster(_men, arena.Season, thirdClub, "Rzeszów");
            var atHome = arena.MatchBetween(arena.Home, arena.Away, new DateTimeOffset(2023, 10, 2, 18, 0, 0, TimeSpan.Zero));
            var away = arena.MatchBetween(third, arena.Home, new DateTimeOffset(2023, 10, 1, 18, 0, 0, TimeSpan.Zero));
            var withoutIt = arena.MatchBetween(third, arena.Away);
            await SeedAsync(_men);
            await SeedAsync(arena.Entities.Concat([thirdClub, third, atHome, away, withoutIt]));

            var page = await Handle(new GetRosterMatchesQuery(arena.Home.Id));

            page.ShouldNotBeNull().Items.Select(match => match.Id).ShouldBe([away.Id, atHome.Id]);
            page.TotalCount.ShouldBe(2);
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
            var rosterId = arena.Home.Id;

            var byStatus = await Handle(new GetRosterMatchesQuery(rosterId, Status: "scheduled"));
            var byDates = await Handle(new GetRosterMatchesQuery(rosterId, DateFrom: new DateOnly(2023, 10, 1), DateTo: new DateOnly(2023, 10, 31)));
            var withStatistics = await Handle(new GetRosterMatchesQuery(rosterId, HasStatistics: true));

            byStatus.ShouldNotBeNull().Items.ShouldHaveSingleItem().Id.ShouldBe(scheduled.Id);
            byDates.ShouldNotBeNull().Items.Select(match => match.Id).ShouldBe([finishedInOctober.Id, scheduled.Id]);
            withStatistics.ShouldNotBeNull().Items.ShouldHaveSingleItem().Id.ShouldBe(finishedInOctober.Id);
        }

        [Fact]
        public async Task HandleAsync_Should_ReturnTheSameMatchesAsTheListFilteredByRoster()
        {
            var arena = new MatchArena(_men);
            var matches = Enumerable.Range(1, 4)
                .Select(day => arena.Match(date: new DateTimeOffset(2023, 10, day, 18, 0, 0, TimeSpan.Zero), sets: [(25, 20), (25, 22), (25, 18)]))
                .ToList();
            await SeedAsync(_men);
            await SeedAsync(arena.Entities.Concat(matches));

            var alias = await Handle(new GetRosterMatchesQuery(arena.Away.Id, Sort: "-date"));
            var list = await ExecuteDbContextAsync(dbContext =>
                new GetMatchesQueryHandler(dbContext).HandleAsync(new GetMatchesQuery(RosterId: arena.Away.Id, Sort: "-date"), TestContext.Current.CancellationToken));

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

            var page = await Handle(new GetRosterMatchesQuery(arena.Home.Id, Offset: 1, Limit: 2));

            page.ShouldNotBeNull().TotalCount.ShouldBe(5);
            page.Items.Select(match => match.Id).ShouldBe([matches[1].Id, matches[2].Id]);
        }

        private async Task<PagedResponse<MatchSummaryResponse>> Handle(GetRosterMatchesQuery query)
        {
            return (await HandleResult(query)).ShouldBeSuccess();
        }

        private Task<Result<PagedResponse<MatchSummaryResponse>>> HandleResult(GetRosterMatchesQuery query)
        {
            return ExecuteDbContextAsync(dbContext =>
                new GetRosterMatchesQueryHandler(dbContext).HandleAsync(query, TestContext.Current.CancellationToken));
        }
    }
}
