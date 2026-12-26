using System.Net;
using System.Net.Http.Json;
using System.Net.Mime;
using System.Text.Json.Nodes;
using FantasyVolleyballLeague.DataApi.IntegrationTests.Fixtures;
using FantasyVolleyballLeague.DataApi.IntegrationTests.Seeds;
using FantasyVolleyballLeague.VolleyballData.Domain;
using FantasyVolleyballLeague.VolleyballData.Domain.Lookups;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FantasyVolleyballLeague.DataApi.IntegrationTests.Features.Matches.GetMatchById
{
    public sealed class GetMatchByIdEndpointTests : IntegrationTestBase
    {
        private const string Matches = "/api/v1/matches";

        private readonly League _men = new League("Men's league", 1, Country.Poland.Id, LeagueGender.Men.Id);

        public GetMatchByIdEndpointTests(DataApiFactory factory)
            : base(factory)
        {
        }

        [Fact]
        public async Task GetMatchById_Should_ReturnTheDocumentedJsonShape()
        {
            var arena = new MatchArena(_men);
            var mvp = NameSeeds.Player("Jan Kowalski");
            var match = arena.Match(date: new DateTimeOffset(2023, 10, 1, 17, 30, 0, TimeSpan.Zero), sets: [(25, 20), (25, 20), (25, 20)], statisticsLevel: StatisticsLevel.Full);
            match.UpdateDetails(
                MatchStatus.Finished.Id,
                "17",
                attendance: 3500,
                new Venue("Hala Globus", "Lublin"),
                new MatchOfficials("Anna Nowak", null, null));
            match.AssignMvp(mvp.Id);
            match.ReplaceServeAward(Award.RedBullSuperAce.Id, [(mvp.Id, 126)]);
            await SeedAsync(_men, mvp);
            await SeedAsync(arena.Entities.Append(match));

            var response = await Get($"{Matches}/{match.Id}");

            await response.ShouldHaveStatusCode(HttpStatusCode.OK);
            response.ShouldHaveMediaType(MediaTypeNames.Application.Json);
            var root = (await response.Content.ReadFromJsonAsync<JsonObject>(TestContext.Current.CancellationToken)).ShouldNotBeNull();
            PropertyNames(root).ShouldBe(
                [
                    "id", "externalId", "date", "isTimeConfirmed", "matchNumber", "status", "statisticsLevel", "attendance",
                    "league", "season", "round", "homeRoster", "awayRoster", "homeSetsWon", "awaySetsWon", "sets",
                    "venue", "officials", "mvp", "awards"
                ],
                ignoreOrder: true);
            PropertyNames(root["league"]!.AsObject()).ShouldBe(["id", "name", "divisionNumber", "country", "gender"], ignoreOrder: true);
            PropertyNames(root["season"]!.AsObject()).ShouldBe(["id", "name", "startYear", "endYear"], ignoreOrder: true);
            PropertyNames(root["round"]!.AsObject()).ShouldBe(["id", "name", "order", "stage", "phase"], ignoreOrder: true);
            PropertyNames(root["round"]!["phase"]!.AsObject()).ShouldBe(["id", "name", "type", "order"], ignoreOrder: true);
            PropertyNames(root["homeRoster"]!.AsObject()).ShouldBe(["id", "name"], ignoreOrder: true);
            PropertyNames(root["sets"]![0]!.AsObject()).ShouldBe(["homePoints", "awayPoints"], ignoreOrder: true);
            PropertyNames(root["venue"]!.AsObject()).ShouldBe(["name", "city"], ignoreOrder: true);
            PropertyNames(root["officials"]!.AsObject()).ShouldBe(["firstReferee", "secondReferee", "commissioner"], ignoreOrder: true);
            PropertyNames(root["mvp"]!.AsObject()).ShouldBe(["id", "fullName"], ignoreOrder: true);
            PropertyNames(root["awards"]![0]!.AsObject()).ShouldBe(["award", "player", "serve"], ignoreOrder: true);
            PropertyNames(root["awards"]![0]!["player"]!.AsObject()).ShouldBe(["id", "fullName"], ignoreOrder: true);
            PropertyNames(root["awards"]![0]!["serve"]!.AsObject()).ShouldBe(["speedKmh"]);
            root["status"]!.GetValue<string>().ShouldBe("finished");
            root["statisticsLevel"]!.GetValue<string>().ShouldBe("full");
            root["officials"]!["secondReferee"].ShouldBeNull();
        }

        [Fact]
        public async Task GetMatchById_Should_ReturnNullMvpAndEmptySets_When_TheMatchIsScheduled()
        {
            var arena = new MatchArena(_men);
            var match = arena.Match();
            await SeedAsync(_men);
            await SeedAsync(arena.Entities.Append(match));

            var response = await Get($"{Matches}/{match.Id}");

            await response.ShouldHaveStatusCode(HttpStatusCode.OK);
            var root = (await response.Content.ReadFromJsonAsync<JsonObject>(TestContext.Current.CancellationToken)).ShouldNotBeNull();
            root["mvp"].ShouldBeNull();
            root["homeSetsWon"].ShouldBeNull();
            root["sets"]!.AsArray().ShouldBeEmpty();
            root["venue"]!["name"].ShouldBeNull();
        }

        [Fact]
        public async Task GetMatchById_Should_ReturnNotFoundAsProblemDetails_When_TheMatchDoesNotExist()
        {
            var response = await Get($"{Matches}/{EntityId.New()}");

            await response.ShouldHaveStatusCode(HttpStatusCode.NotFound);
            response.ShouldHaveMediaType(MediaTypeNames.Application.ProblemJson);
            var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(TestContext.Current.CancellationToken);
            problem.ShouldNotBeNull().Status.ShouldBe(StatusCodes.Status404NotFound);
        }

        [Theory]
        [InlineData("abc")]
        [InlineData("123")]
        public async Task GetMatchById_Should_ReturnNotFound_When_TheIdIsNotAGuid(string id)
        {
            var response = await Get($"{Matches}/{id}");

            await response.ShouldHaveStatusCode(HttpStatusCode.NotFound);
        }

        private static IEnumerable<string> PropertyNames(JsonObject node)
        {
            return node.Select(property => property.Key);
        }

        private async Task<HttpResponseMessage> Get(string pathAndQuery)
        {
            return await Client.GetAsync(new Uri(pathAndQuery, UriKind.Relative), TestContext.Current.CancellationToken);
        }
    }
}
