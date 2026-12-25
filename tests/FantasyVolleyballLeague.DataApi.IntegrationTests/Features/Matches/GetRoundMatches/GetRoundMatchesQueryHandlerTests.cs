using FantasyVolleyballLeague.DataApi.Common.API.Paging;
using FantasyVolleyballLeague.DataApi.Common.API.Summaries;
using FantasyVolleyballLeague.DataApi.Features.Matches.GetMatches;
using FantasyVolleyballLeague.DataApi.Features.Matches.GetRoundMatches;
using FantasyVolleyballLeague.DataApi.IntegrationTests.Fixtures;
using FantasyVolleyballLeague.DataApi.IntegrationTests.Seeds;
using FantasyVolleyballLeague.VolleyballData.Domain;
using FantasyVolleyballLeague.VolleyballData.Domain.Lookups;

namespace FantasyVolleyballLeague.DataApi.IntegrationTests.Features.Matches.GetRoundMatches
{
    public sealed class GetRoundMatchesQueryHandlerTests : IntegrationTestBase
    {
        private readonly League _men = new League("Men's league", 1, Country.Poland.Id, LeagueGender.Men.Id);

        public GetRoundMatchesQueryHandlerTests(DataApiFactory factory)
            : base(factory)
        {
        }

        [Fact]
        public async Task HandleAsync_Should_ReturnNotFoundError_When_TheRoundDoesNotExist()
        {
            var arena = new MatchArena(_men);
            await SeedAsync(_men);
            await SeedAsync(arena.Entities.Append(arena.Match()));

            var result = await HandleResult(new GetRoundMatchesQuery(EntityId.New()));

            result.ShouldBeError(NotFoundErrors.Round);
        }

        [Fact]
        public async Task HandleAsync_Should_ReturnAnEmptyPage_When_TheRoundHasNoMatches()
        {
            var arena = new MatchArena(_men);
            await SeedAsync(_men);
            await SeedAsync(arena.Entities);

            var page = await Handle(new GetRoundMatchesQuery(arena.Round.Id));

            page.ShouldNotBeNull().Items.ShouldBeEmpty();
            page.TotalCount.ShouldBe(0);
        }

        [Fact]
        public async Task HandleAsync_Should_ReturnOnlyTheMatchesOfTheRound_SortedByDate()
        {
            var arena = new MatchArena(_men);
            var otherRound = SeasonSeeds.Round(arena.Phase, "Round 2", order: 2);
            var later = arena.Match(date: new DateTimeOffset(2023, 10, 2, 18, 0, 0, TimeSpan.Zero));
            var earlier = arena.Match(date: new DateTimeOffset(2023, 10, 1, 18, 0, 0, TimeSpan.Zero));
            var inOtherRound = MatchSeeds.Match(_men, arena.Season, otherRound, arena.Home, arena.Away);
            await SeedAsync(_men);
            await SeedAsync(arena.Entities.Concat([otherRound, later, earlier, inOtherRound]));

            var page = await Handle(new GetRoundMatchesQuery(arena.Round.Id));

            page.ShouldNotBeNull().Items.Select(match => match.Id).ShouldBe([earlier.Id, later.Id]);
            page.TotalCount.ShouldBe(2);
        }

        [Fact]
        public async Task HandleAsync_Should_FilterByStatusAndStatistics()
        {
            var arena = new MatchArena(_men);
            var scheduled = arena.Match();
            var finished = arena.Match(sets: [(25, 20), (25, 20), (25, 20)], statisticsLevel: StatisticsLevel.Full);
            await SeedAsync(_men);
            await SeedAsync(arena.Entities.Concat([scheduled, finished]));
            var roundId = arena.Round.Id;

            var byStatus = await Handle(new GetRoundMatchesQuery(roundId, Status: "finished"));
            var withoutStatistics = await Handle(new GetRoundMatchesQuery(roundId, HasStatistics: false));

            byStatus.ShouldNotBeNull().Items.ShouldHaveSingleItem().Id.ShouldBe(finished.Id);
            withoutStatistics.ShouldNotBeNull().Items.ShouldHaveSingleItem().Id.ShouldBe(scheduled.Id);
        }

        [Fact]
        public async Task HandleAsync_Should_ReturnTheSameMatchesAsTheListFilteredByRound()
        {
            var arena = new MatchArena(_men);
            var matches = Enumerable.Range(1, 3)
                .Select(day => arena.Match(date: new DateTimeOffset(2023, 10, day, 18, 0, 0, TimeSpan.Zero), sets: [(25, 20), (25, 22), (25, 18)]))
                .ToList();
            await SeedAsync(_men);
            await SeedAsync(arena.Entities.Concat(matches));

            var alias = await Handle(new GetRoundMatchesQuery(arena.Round.Id, Sort: "-date"));
            var list = await ExecuteDbContextAsync(dbContext =>
                new GetMatchesQueryHandler(dbContext).HandleAsync(new GetMatchesQuery(RoundId: arena.Round.Id, Sort: "-date"), TestContext.Current.CancellationToken));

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

            var page = await Handle(new GetRoundMatchesQuery(arena.Round.Id, Offset: 1, Limit: 2));

            page.ShouldNotBeNull().TotalCount.ShouldBe(5);
            page.Items.Select(match => match.Id).ShouldBe([matches[1].Id, matches[2].Id]);
        }

        private async Task<PagedResponse<MatchSummaryResponse>> Handle(GetRoundMatchesQuery query)
        {
            return (await HandleResult(query)).ShouldBeSuccess();
        }

        private Task<Result<PagedResponse<MatchSummaryResponse>>> HandleResult(GetRoundMatchesQuery query)
        {
            return ExecuteDbContextAsync(dbContext =>
                new GetRoundMatchesQueryHandler(dbContext).HandleAsync(query, TestContext.Current.CancellationToken));
        }
    }
}
