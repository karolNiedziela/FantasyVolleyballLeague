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

namespace FantasyVolleyballLeague.DataApi.IntegrationTests.Features.Statistics.GetMatchStatistics
{
    public sealed class GetMatchStatisticsEndpointTests : IntegrationTestBase
    {
        private readonly League _men = new League("Men's league", 1, Country.Poland.Id, LeagueGender.Men.Id);

        public GetMatchStatisticsEndpointTests(DataApiFactory factory)
            : base(factory)
        {
        }

        [Fact]
        public async Task GetMatchStatistics_Should_ReturnTheDocumentedJsonShape()
        {
            var arena = new MatchArena(_men);
            var match = arena.Match(sets: [(25, 20), (25, 20), (25, 20)], statisticsLevel: StatisticsLevel.Full);
            var player = NameSeeds.Player("Jan Kowalski");
            await SeedAsync(_men, player);
            await SeedAsync(arena.Entities.Concat([match, StatisticsSeeds.Line(match, arena.Home, player, shirtNumber: 7, pointsTotal: 18)]));

            var response = await Get(Url(match.Id));

            await response.ShouldHaveStatusCode(HttpStatusCode.OK);
            response.ShouldHaveMediaType(MediaTypeNames.Application.Json);
            var root = (await response.Content.ReadFromJsonAsync<JsonObject>(TestContext.Current.CancellationToken)).ShouldNotBeNull();
            PropertyNames(root).ShouldBe(["matchId", "statisticsLevel", "homeRoster", "awayRoster"], ignoreOrder: true);
            root["statisticsLevel"]!.GetValue<string>().ShouldBe("full");
            PropertyNames(root["homeRoster"]!.AsObject()).ShouldBe(["id", "name", "players"], ignoreOrder: true);
            root["awayRoster"]!["players"]!.AsArray().ShouldBeEmpty();
            var line = root["homeRoster"]!["players"]![0]!.AsObject();
            PropertyNames(line).ShouldBe(
                [
                    "player", "shirtNumber", "pointsTotal", "serveTotal", "serveErrors", "aces", "receptionTotal",
                    "receptionErrors", "receptionPositivePercent", "receptionPerfectPercent", "attackTotal", "attackErrors",
                    "attackBlocked", "attackPoints", "attackEfficiencyPercent", "blocks"
                ],
                ignoreOrder: true);
            PropertyNames(line["player"]!.AsObject()).ShouldBe(["id", "fullName"], ignoreOrder: true);
            line["pointsTotal"]!.GetValue<int>().ShouldBe(18);
            line["aces"].ShouldBeNull();
        }

        [Fact]
        public async Task GetMatchStatistics_Should_ReturnOk_When_TheMatchHasNoStatistics()
        {
            var arena = new MatchArena(_men);
            var match = arena.Match();
            await SeedAsync(_men);
            await SeedAsync(arena.Entities.Append(match));

            var response = await Get(Url(match.Id));

            await response.ShouldHaveStatusCode(HttpStatusCode.OK);
            var root = (await response.Content.ReadFromJsonAsync<JsonObject>(TestContext.Current.CancellationToken)).ShouldNotBeNull();
            root["statisticsLevel"]!.GetValue<string>().ShouldBe("none");
            root["homeRoster"]!["players"]!.AsArray().ShouldBeEmpty();
        }

        [Fact]
        public async Task GetMatchStatistics_Should_ReturnNotFoundAsProblemDetails_When_TheMatchDoesNotExist()
        {
            var response = await Get(Url(EntityId.New()));

            await response.ShouldHaveStatusCode(HttpStatusCode.NotFound);
            response.ShouldHaveMediaType(MediaTypeNames.Application.ProblemJson);
            var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(TestContext.Current.CancellationToken);
            problem.ShouldNotBeNull().Status.ShouldBe(StatusCodes.Status404NotFound);
        }

        [Theory]
        [InlineData("abc")]
        [InlineData("123")]
        public async Task GetMatchStatistics_Should_ReturnNotFound_When_TheMatchIdIsNotAGuid(string matchId)
        {
            var response = await Get($"/api/v1/matches/{matchId}/statistics");

            await response.ShouldHaveStatusCode(HttpStatusCode.NotFound);
        }

        private static string Url(Guid matchId)
        {
            return $"/api/v1/matches/{matchId}/statistics";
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
