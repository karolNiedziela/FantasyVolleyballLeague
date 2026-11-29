using FantasyVolleyballLeague.DataApi.Common.API.Paging;
using FantasyVolleyballLeague.DataApi.Common.API.Summaries;
using FantasyVolleyballLeague.DataApi.Features.Matches.GetMatches;
using FantasyVolleyballLeague.DataApi.IntegrationTests.Fixtures;
using FantasyVolleyballLeague.DataApi.IntegrationTests.Seeds;
using FantasyVolleyballLeague.VolleyballData.Domain;
using FantasyVolleyballLeague.VolleyballData.Domain.Lookups;

namespace FantasyVolleyballLeague.DataApi.IntegrationTests.Features.Matches.GetMatches
{
    public sealed class GetMatchesQueryHandlerTests : IntegrationTestBase
    {
        private readonly League _men = new League("Men's league", 1, Country.Poland.Id, LeagueGender.Men.Id);
        private readonly League _women = new League("Women's league", 1, Country.Poland.Id, LeagueGender.Women.Id);

        public GetMatchesQueryHandlerTests(DataApiFactory factory)
            : base(factory)
        {
        }

        [Fact]
        public async Task HandleAsync_Should_ReturnAnEmptyPage_When_ThereAreNoMatches()
        {
            var page = await Handle(new GetMatchesQuery());

            page.Items.ShouldBeEmpty();
            page.TotalCount.ShouldBe(0);
        }

        [Fact]
        public async Task HandleAsync_Should_MapAFinishedMatch()
        {
            var arena = new MatchArena(_men);
            var match = arena.Match(
                date: new DateTimeOffset(2023, 10, 5, 17, 30, 0, TimeSpan.Zero),
                matchNumber: "12",
                sets: [(25, 20), (22, 25), (25, 23), (25, 19)],
                statisticsLevel: StatisticsLevel.Full);
            await SeedAsync(_men);
            await SeedAsync(arena.Entities.Append(match));

            var page = await Handle(new GetMatchesQuery());

            var item = page.Items.ShouldHaveSingleItem();
            item.ShouldSatisfyAllConditions(
                () => item.Id.ShouldBe(match.Id),
                () => item.Date.ShouldBe(new DateTimeOffset(2023, 10, 5, 17, 30, 0, TimeSpan.Zero)),
                () => item.IsTimeConfirmed.ShouldBeTrue(),
                () => item.MatchNumber.ShouldBe("12"),
                () => item.Status.ShouldBe("finished"),
                () => item.StatisticsLevel.ShouldBe("full"),
                () => item.HomeRoster.Id.ShouldBe(arena.Home.Id),
                () => item.HomeRoster.Name.ShouldBe("Lublin"),
                () => item.AwayRoster.Id.ShouldBe(arena.Away.Id),
                () => item.AwayRoster.Name.ShouldBe("Zawiercie"),
                () => item.HomeSetsWon.ShouldBe(3),
                () => item.AwaySetsWon.ShouldBe(1),
                () => item.Sets.Select(set => (set.HomePoints, set.AwayPoints)).ShouldBe([(25, 20), (22, 25), (25, 23), (25, 19)]));
        }

        [Fact]
        public async Task HandleAsync_Should_MapAScheduledMatchWithoutSets()
        {
            var arena = new MatchArena(_men);
            await SeedAsync(_men);
            await SeedAsync(arena.Entities.Append(arena.Match(date: new DateTimeOffset(2023, 10, 5, 17, 30, 0, TimeSpan.Zero))));

            var page = await Handle(new GetMatchesQuery());

            var item = page.Items.ShouldHaveSingleItem();
            item.ShouldSatisfyAllConditions(
                () => item.Status.ShouldBe("scheduled"),
                () => item.StatisticsLevel.ShouldBe("none"),
                () => item.MatchNumber.ShouldBeNull(),
                () => item.HomeSetsWon.ShouldBeNull(),
                () => item.AwaySetsWon.ShouldBeNull(),
                () => item.Sets.ShouldBeEmpty());
        }

        [Fact]
        public async Task HandleAsync_Should_FilterByLeagueSeasonAndRound()
        {
            var arena = new MatchArena(_men, 2023);
            var otherSeason = new MatchArena(_men, 2022);
            var women = new MatchArena(_women, 2023);
            var secondRound = SeasonSeeds.Round(arena.Phase, "Round 2", order: 2);
            var wanted = arena.Match();
            var inOtherRound = MatchSeeds.Match(_men, arena.Season, secondRound, arena.Home, arena.Away);
            await SeedAsync(_men, _women);
            await SeedAsync(arena.Entities.Concat(otherSeason.Entities).Concat(women.Entities).Concat(
                [secondRound, wanted, inOtherRound, otherSeason.Match(), women.Match()]));

            var byLeague = await Handle(new GetMatchesQuery(LeagueId: _men.Id));
            var bySeason = await Handle(new GetMatchesQuery(SeasonId: arena.Season.Id));
            var byRound = await Handle(new GetMatchesQuery(RoundId: arena.Round.Id));

            byLeague.TotalCount.ShouldBe(3);
            bySeason.Items.Select(match => match.Id).ShouldBe([wanted.Id, inOtherRound.Id], ignoreOrder: true);
            byRound.Items.ShouldHaveSingleItem().Id.ShouldBe(wanted.Id);
        }

        [Fact]
        public async Task HandleAsync_Should_FilterByARosterThatPlayedAtHomeOrAway()
        {
            var arena = new MatchArena(_men);
            var thirdClub = NameSeeds.Club(_men, "Rzeszów");
            var third = NameSeeds.Roster(_men, arena.Season, thirdClub, "Rzeszów");
            var homeMatch = arena.Match();
            var awayMatch = arena.MatchBetween(third, arena.Home);
            var withoutIt = arena.MatchBetween(third, arena.Away);
            await SeedAsync(_men);
            await SeedAsync(arena.Entities.Concat([thirdClub, third, homeMatch, awayMatch, withoutIt]));

            var page = await Handle(new GetMatchesQuery(RosterId: arena.Home.Id));

            page.Items.Select(match => match.Id).ShouldBe([homeMatch.Id, awayMatch.Id], ignoreOrder: true);
            page.TotalCount.ShouldBe(2);
        }

        [Fact]
        public async Task HandleAsync_Should_FilterByStatus()
        {
            var arena = new MatchArena(_men);
            var scheduled = arena.Match();
            var finished = arena.Match(sets: [(25, 20), (25, 20), (25, 20)]);
            await SeedAsync(_men);
            await SeedAsync(arena.Entities.Concat([scheduled, finished]));

            var onlyFinished = await Handle(new GetMatchesQuery(Status: "finished"));
            var onlyScheduled = await Handle(new GetMatchesQuery(Status: "scheduled"));

            onlyFinished.Items.ShouldHaveSingleItem().Id.ShouldBe(finished.Id);
            onlyScheduled.Items.ShouldHaveSingleItem().Id.ShouldBe(scheduled.Id);
        }

        [Fact]
        public async Task HandleAsync_Should_FilterByTheGenderOfTheLeague()
        {
            var men = new MatchArena(_men);
            var women = new MatchArena(_women);
            var womenMatch = women.Match();
            await SeedAsync(_men, _women);
            await SeedAsync(men.Entities.Concat(women.Entities).Concat([men.Match(), womenMatch]));

            var page = await Handle(new GetMatchesQuery(Gender: "women"));

            page.Items.ShouldHaveSingleItem().Id.ShouldBe(womenMatch.Id);
        }

        [Fact]
        public async Task HandleAsync_Should_FilterByTheDateRange_IncludingBothUtcDays()
        {
            var arena = new MatchArena(_men);
            var beforeRange = arena.Match(date: new DateTimeOffset(2023, 9, 30, 23, 59, 0, TimeSpan.Zero));
            var firstDay = arena.Match(date: new DateTimeOffset(2023, 10, 1, 0, 0, 0, TimeSpan.Zero));
            var lastDay = arena.Match(date: new DateTimeOffset(2023, 10, 31, 23, 59, 0, TimeSpan.Zero));
            var afterRange = arena.Match(date: new DateTimeOffset(2023, 11, 1, 0, 0, 0, TimeSpan.Zero));
            var withoutDate = arena.Match(date: null);
            await SeedAsync(_men);
            await SeedAsync(arena.Entities.Concat([beforeRange, firstDay, lastDay, afterRange, withoutDate]));

            var inRange = await Handle(new GetMatchesQuery(DateFrom: new DateOnly(2023, 10, 1), DateTo: new DateOnly(2023, 10, 31)));
            var fromOnly = await Handle(new GetMatchesQuery(DateFrom: new DateOnly(2023, 11, 1)));
            var toOnly = await Handle(new GetMatchesQuery(DateTo: new DateOnly(2023, 9, 30)));

            inRange.Items.Select(match => match.Id).ShouldBe([firstDay.Id, lastDay.Id], ignoreOrder: true);
            fromOnly.Items.ShouldHaveSingleItem().Id.ShouldBe(afterRange.Id);
            toOnly.Items.ShouldHaveSingleItem().Id.ShouldBe(beforeRange.Id);
        }

        [Fact]
        public async Task HandleAsync_Should_FilterByWhetherTheMatchHasStatistics()
        {
            var arena = new MatchArena(_men);
            var none = arena.Match();
            var lineupOnly = arena.Match(sets: [(25, 20), (25, 20), (25, 20)], statisticsLevel: StatisticsLevel.LineupOnly);
            var full = arena.Match(sets: [(25, 20), (25, 20), (25, 20)], statisticsLevel: StatisticsLevel.Full);
            await SeedAsync(_men);
            await SeedAsync(arena.Entities.Concat([none, lineupOnly, full]));

            var with = await Handle(new GetMatchesQuery(HasStatistics: true));
            var without = await Handle(new GetMatchesQuery(HasStatistics: false));

            with.Items.Select(match => match.Id).ShouldBe([lineupOnly.Id, full.Id], ignoreOrder: true);
            without.Items.ShouldHaveSingleItem().Id.ShouldBe(none.Id);
        }

        [Fact]
        public async Task HandleAsync_Should_SortByDateAscendingByDefaultAndDescendingOnRequest()
        {
            var arena = new MatchArena(_men);
            var first = arena.Match(date: new DateTimeOffset(2023, 10, 1, 18, 0, 0, TimeSpan.Zero));
            var second = arena.Match(date: new DateTimeOffset(2023, 10, 2, 18, 0, 0, TimeSpan.Zero));
            var third = arena.Match(date: new DateTimeOffset(2023, 10, 3, 18, 0, 0, TimeSpan.Zero));
            await SeedAsync(_men);
            await SeedAsync(arena.Entities.Concat([second, third, first]));

            var ascending = await Handle(new GetMatchesQuery());
            var descending = await Handle(new GetMatchesQuery(Sort: "-date"));

            ascending.Items.Select(match => match.Id).ShouldBe([first.Id, second.Id, third.Id]);
            descending.Items.Select(match => match.Id).ShouldBe([third.Id, second.Id, first.Id]);
        }

        [Fact]
        public async Task HandleAsync_Should_SortByMatchNumber()
        {
            var arena = new MatchArena(_men);
            var one = arena.Match(matchNumber: "1");
            var two = arena.Match(matchNumber: "2");
            await SeedAsync(_men);
            await SeedAsync(arena.Entities.Concat([two, one]));

            var page = await Handle(new GetMatchesQuery(Sort: "matchNumber"));

            page.Items.Select(match => match.Id).ShouldBe([one.Id, two.Id]);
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

            var page = await Handle(new GetMatchesQuery(Offset: 1, Limit: 2));

            page.TotalCount.ShouldBe(5);
            page.Items.Select(match => match.Id).ShouldBe([matches[1].Id, matches[2].Id]);
        }

        private Task<PagedResponse<MatchSummaryResponse>> Handle(GetMatchesQuery query)
        {
            return ExecuteDbContextAsync(dbContext =>
                new GetMatchesQueryHandler(dbContext).HandleAsync(query, TestContext.Current.CancellationToken));
        }
    }
}
