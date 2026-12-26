using FantasyVolleyballLeague.DataApi.Features.Matches.GetMatchById;
using FantasyVolleyballLeague.DataApi.IntegrationTests.Fixtures;
using FantasyVolleyballLeague.DataApi.IntegrationTests.Seeds;
using FantasyVolleyballLeague.VolleyballData.Domain;
using FantasyVolleyballLeague.VolleyballData.Domain.Lookups;

namespace FantasyVolleyballLeague.DataApi.IntegrationTests.Features.Matches.GetMatchById
{
    public sealed class GetMatchByIdQueryHandlerTests : IntegrationTestBase
    {
        private readonly League _men = new League("Men's league", 1, Country.Poland.Id, LeagueGender.Men.Id);

        public GetMatchByIdQueryHandlerTests(DataApiFactory factory)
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
        public async Task HandleAsync_Should_ReturnEveryFieldOfAFinishedMatch()
        {
            var arena = new MatchArena(_men);
            var date = new DateTimeOffset(2023, 10, 1, 17, 30, 0, TimeSpan.Zero);
            var mvp = NameSeeds.Player("Jan Kowalski");
            var match = arena.Match(date: date, matchNumber: "17", sets: [(25, 20), (22, 25), (25, 23), (25, 18)], statisticsLevel: StatisticsLevel.Full);
            match.UpdateDetails(
                MatchStatus.Finished.Id,
                "17",
                attendance: 3500,
                new Venue("Hala Globus", "Lublin"),
                new MatchOfficials("Anna Nowak", "Piotr Zieliński", "Ewa Wiśniewska"));
            match.AssignMvp(mvp.Id);
            await SeedAsync(_men, mvp);
            await SeedAsync(arena.Entities.Append(match));

            var response = await Handle(match.Id);

            response.ShouldNotBeNull();
            response.Id.ShouldBe(match.Id);
            response.Date.ShouldBe(date);
            response.IsTimeConfirmed.ShouldBeTrue();
            response.MatchNumber.ShouldBe("17");
            response.Status.ShouldBe("finished");
            response.StatisticsLevel.ShouldBe("full");
            response.Attendance.ShouldBe(3500);
            response.League.Id.ShouldBe(_men.Id);
            response.League.Name.ShouldBe("Men's league");
            response.League.Country.ShouldBe("pl");
            response.League.Gender.ShouldBe("men");
            response.Season.Id.ShouldBe(arena.Season.Id);
            response.Season.StartYear.ShouldBe(2023);
            response.Round.Id.ShouldBe(arena.Round.Id);
            response.Round.Phase.Id.ShouldBe(arena.Phase.Id);
            response.Round.Phase.Type.ShouldBe("regular_season");
            response.Round.Stage.ShouldBeNull();
            response.HomeRoster.Id.ShouldBe(arena.Home.Id);
            response.AwayRoster.Id.ShouldBe(arena.Away.Id);
            response.HomeSetsWon.ShouldBe(3);
            response.AwaySetsWon.ShouldBe(1);
            response.Sets.Select(set => (set.HomePoints, set.AwayPoints)).ShouldBe([(25, 20), (22, 25), (25, 23), (25, 18)]);
            response.Venue.Name.ShouldBe("Hala Globus");
            response.Venue.City.ShouldBe("Lublin");
            response.Officials.FirstReferee.ShouldBe("Anna Nowak");
            response.Officials.SecondReferee.ShouldBe("Piotr Zieliński");
            response.Officials.Commissioner.ShouldBe("Ewa Wiśniewska");
            response.Mvp.ShouldNotBeNull().Id.ShouldBe(mvp.Id);
            response.Mvp.FullName.ShouldBe("Jan Kowalski");
        }

        [Fact]
        public async Task HandleAsync_Should_ReturnEmptyOptionalFields_When_TheMatchIsScheduled()
        {
            var arena = new MatchArena(_men);
            var match = arena.Match();
            await SeedAsync(_men);
            await SeedAsync(arena.Entities.Append(match));

            var response = await Handle(match.Id);

            response.ShouldNotBeNull();
            response.Date.ShouldBeNull();
            response.Status.ShouldBe("scheduled");
            response.StatisticsLevel.ShouldBe("none");
            response.Attendance.ShouldBeNull();
            response.HomeSetsWon.ShouldBeNull();
            response.AwaySetsWon.ShouldBeNull();
            response.Sets.ShouldBeEmpty();
            response.Venue.Name.ShouldBeNull();
            response.Venue.City.ShouldBeNull();
            response.Officials.FirstReferee.ShouldBeNull();
            response.Officials.SecondReferee.ShouldBeNull();
            response.Officials.Commissioner.ShouldBeNull();
            response.Mvp.ShouldBeNull();
            response.Awards.ShouldBeEmpty();
        }

        [Fact]
        public async Task HandleAsync_Should_ReturnTheWinnerOfAnAward()
        {
            var arena = new MatchArena(_men);
            var winner = NameSeeds.Player("Jan Kowalski");
            var match = arena.Match(sets: [(25, 20), (25, 20), (25, 20)]);
            match.ReplaceServeAward(Award.RedBullSuperAce.Id, [(winner.Id, 126)]);
            await SeedAsync(_men, winner);
            await SeedAsync(arena.Entities.Append(match));

            var response = await Handle(match.Id);

            var award = response.Awards.ShouldHaveSingleItem();
            award.Award.ShouldBe("red_bull_super_ace");
            award.Player.Id.ShouldBe(winner.Id);
            award.Player.FullName.ShouldBe("Jan Kowalski");
            award.Serve.ShouldNotBeNull().SpeedKmh.ShouldBe(126);
        }

        [Fact]
        public async Task HandleAsync_Should_ReturnEveryWinnerByName_When_PlayersTie()
        {
            var arena = new MatchArena(_men);
            var zielinski = NameSeeds.Player("Piotr Zieliński");
            var kowalski = NameSeeds.Player("Jan Kowalski");
            var match = arena.Match(sets: [(25, 20), (25, 20), (25, 20)]);
            match.ReplaceServeAward(Award.RedBullSuperAce.Id, [(zielinski.Id, 113), (kowalski.Id, 113)]);
            await SeedAsync(_men, zielinski, kowalski);
            await SeedAsync(arena.Entities.Append(match));

            var response = await Handle(match.Id);

            response.Awards.Select(award => award.Player.FullName).ShouldBe(["Jan Kowalski", "Piotr Zieliński"]);
            response.Sets.Count.ShouldBe(3);
        }

        [Fact]
        public async Task HandleAsync_Should_ReturnNoServe_When_TheAwardIsNotGivenForAServe()
        {
            var arena = new MatchArena(_men);
            var winner = NameSeeds.Player("Jan Kowalski");
            var match = arena.Match();
            await SeedAsync(_men, winner);
            await SeedAsync(arena.Entities.Concat([match, new MatchAward(match.Id, Award.RedBullSuperAce.Id, winner.Id)]));

            var response = await Handle(match.Id);

            response.Awards.ShouldHaveSingleItem().Serve.ShouldBeNull();
        }

        [Fact]
        public async Task HandleAsync_Should_ReturnTheStageOfAPlayoffRound()
        {
            var arena = new MatchArena(_men);
            var playoff = SeasonSeeds.Phase(arena.Season, PhaseType.Playoff, order: 2);
            var round = SeasonSeeds.Round(playoff, "Para 1", order: 1, stage: "III Finał", stageOrder: 3);
            var match = MatchSeeds.Match(_men, arena.Season, round, arena.Home, arena.Away);
            await SeedAsync(_men);
            await SeedAsync(arena.Entities.Concat([playoff, round, match]));

            var response = await Handle(match.Id);

            response.ShouldNotBeNull();
            response.Round.Stage.ShouldNotBeNull().Name.ShouldBe("III Finał");
            response.Round.Stage.Order.ShouldBe(3);
            response.Round.Phase.Type.ShouldBe("playoff");
        }

        [Fact]
        public async Task HandleAsync_Should_ReturnTheMatchesOwnSets_NotTheSetsOfOtherMatches()
        {
            var arena = new MatchArena(_men);
            var match = arena.Match(sets: [(25, 20), (25, 20), (25, 20)]);
            var other = arena.Match(sets: [(20, 25), (20, 25), (25, 22), (21, 25)]);
            await SeedAsync(_men);
            await SeedAsync(arena.Entities.Concat([match, other]));

            var response = await Handle(match.Id);

            response.ShouldNotBeNull().Sets.Count.ShouldBe(3);
            response.AwaySetsWon.ShouldBe(0);
        }

        private async Task<GetMatchByIdResponse> Handle(Guid id)
        {
            return (await HandleResult(id)).ShouldBeSuccess();
        }

        private Task<Result<GetMatchByIdResponse>> HandleResult(Guid id)
        {
            return ExecuteDbContextAsync(dbContext =>
                new GetMatchByIdQueryHandler(dbContext).HandleAsync(new GetMatchByIdQuery(id), TestContext.Current.CancellationToken));
        }
    }
}
