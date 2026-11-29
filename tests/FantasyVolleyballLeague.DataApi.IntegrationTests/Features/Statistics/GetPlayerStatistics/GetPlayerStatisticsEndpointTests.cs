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

namespace FantasyVolleyballLeague.DataApi.IntegrationTests.Features.Statistics.GetPlayerStatistics
{
    public sealed class GetPlayerStatisticsEndpointTests : IntegrationTestBase
    {
        private readonly League _men = new League("Men's league", 1, Country.Poland.Id, LeagueGender.Men.Id);

        public GetPlayerStatisticsEndpointTests(DataApiFactory factory)
            : base(factory)
        {
        }

        [Fact]
        public async Task GetPlayerStatistics_Should_ReturnTheDocumentedJsonShapeWithDefaultPaging()
        {
            var arena = new MatchArena(_men);
            var match = arena.Match(sets: [(25, 20), (25, 20), (25, 20)], statisticsLevel: StatisticsLevel.Full);
            var player = NameSeeds.Player("Jan Kowalski");
            await SeedAsync(_men, player);
            await SeedAsync(arena.Entities.Concat([match, StatisticsSeeds.Line(match, arena.Home, player, shirtNumber: 7, pointsTotal: 18)]));

            var response = await Get(Url(player.Id));

            await response.ShouldHaveStatusCode(HttpStatusCode.OK);
            response.ShouldHaveMediaType(MediaTypeNames.Application.Json);
            var root = (await response.Content.ReadFromJsonAsync<JsonObject>(TestContext.Current.CancellationToken)).ShouldNotBeNull();
            PropertyNames(root).ShouldBe(["items", "offset", "limit", "totalCount", "links"], ignoreOrder: true);
            root["offset"]!.GetValue<int>().ShouldBe(0);
            root["limit"]!.GetValue<int>().ShouldBe(25);
            root["totalCount"]!.GetValue<int>().ShouldBe(1);
            var item = root["items"]![0]!.AsObject();
            PropertyNames(item).ShouldBe(
                [
                    "roster", "match", "shirtNumber", "pointsTotal", "serveTotal", "serveErrors", "aces", "receptionTotal",
                    "receptionErrors", "receptionPositivePercent", "receptionPerfectPercent", "attackTotal", "attackErrors",
                    "attackBlocked", "attackPoints", "attackEfficiencyPercent", "blocks"
                ],
                ignoreOrder: true);
            PropertyNames(item["roster"]!.AsObject()).ShouldBe(["id", "name"], ignoreOrder: true);
            item["match"]!["id"]!.GetValue<Guid>().ShouldBe(match.Id);
            item["match"]!["statisticsLevel"]!.GetValue<string>().ShouldBe("full");
            item["pointsTotal"]!.GetValue<int>().ShouldBe(18);
            item["aces"].ShouldBeNull();
        }

        [Fact]
        public async Task GetPlayerStatistics_Should_ReturnNotFoundAsProblemDetails_When_ThePlayerDoesNotExist()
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
        public async Task GetPlayerStatistics_Should_ReturnNotFound_When_ThePlayerIdIsNotAGuid(string playerId)
        {
            var response = await Get($"/api/v1/players/{playerId}/statistics");

            await response.ShouldHaveStatusCode(HttpStatusCode.NotFound);
        }

        [Theory]
        [InlineData("dateFrom=2023-11-01&dateTo=2023-10-31", "dateFrom")]
        [InlineData("sort=pointsTotal", "sort")]
        [InlineData("limit=101", "limit")]
        [InlineData("offset=-1", "offset")]
        public async Task GetPlayerStatistics_Should_ReturnBadRequest_When_AParameterIsInvalid(string query, string errorKey)
        {
            var player = NameSeeds.Player("Jan Kowalski");
            await SeedAsync(_men, player);

            var response = await Get($"{Url(player.Id)}?{query}");

            await response.ShouldHaveStatusCode(HttpStatusCode.BadRequest);
            response.ShouldHaveMediaType(MediaTypeNames.Application.ProblemJson);
            var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(TestContext.Current.CancellationToken);
            problem.ShouldNotBeNull().Errors.Keys.ShouldBe([errorKey]);
        }

        [Theory]
        [InlineData("dateFrom=yesterday")]
        [InlineData("dateTo=31.10.2023")]
        [InlineData("seasonId=abc")]
        [InlineData("leagueId=abc")]
        public async Task GetPlayerStatistics_Should_ReturnBadRequest_When_AParameterCannotBeParsed(string query)
        {
            var player = NameSeeds.Player("Jan Kowalski");
            await SeedAsync(_men, player);

            var response = await Get($"{Url(player.Id)}?{query}");

            await response.ShouldHaveStatusCode(HttpStatusCode.BadRequest);
            response.ShouldHaveMediaType(MediaTypeNames.Application.ProblemJson);
        }

        private static string Url(Guid playerId)
        {
            return $"/api/v1/players/{playerId}/statistics";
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
