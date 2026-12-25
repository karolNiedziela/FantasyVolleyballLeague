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

namespace FantasyVolleyballLeague.DataApi.IntegrationTests.Features.Statistics.GetSeasonPlayerStatistics
{
    public sealed class GetSeasonPlayerStatisticsEndpointTests : IntegrationTestBase
    {
        private readonly League _men = new League("Men's league", 1, Country.Poland.Id, LeagueGender.Men.Id);

        public GetSeasonPlayerStatisticsEndpointTests(DataApiFactory factory)
            : base(factory)
        {
        }

        [Fact]
        public async Task GetSeasonPlayerStatistics_Should_ReturnTheDocumentedJsonShapeWithDefaultPaging()
        {
            var arena = new MatchArena(_men);
            var match = arena.Match(sets: [(25, 20), (25, 20), (25, 20)], statisticsLevel: StatisticsLevel.Full);
            var player = NameSeeds.Player("Jan Kowalski");
            await SeedAsync(_men, player);
            await SeedAsync(arena.Entities.Concat([match, StatisticsSeeds.Line(match, arena.Home, player, pointsTotal: 18)]));

            var response = await Get(Url(arena.Season.Id));

            await response.ShouldHaveStatusCode(HttpStatusCode.OK);
            response.ShouldHaveMediaType(MediaTypeNames.Application.Json);
            var root = (await response.Content.ReadFromJsonAsync<JsonObject>(TestContext.Current.CancellationToken)).ShouldNotBeNull();
            PropertyNames(root).ShouldBe(["items", "offset", "limit", "totalCount", "links"], ignoreOrder: true);
            root["limit"]!.GetValue<int>().ShouldBe(25);
            var item = root["items"]![0]!.AsObject();
            PropertyNames(item).ShouldBe(
                [
                    "player", "rosters", "matchesPlayed", "pointsTotal", "pointsPerMatch", "serveTotal", "serveErrors", "aces",
                    "receptionTotal", "receptionErrors", "receptionPositivePercent", "receptionPerfectPercent", "attackTotal",
                    "attackErrors", "attackBlocked", "attackPoints", "attackSuccessPercent", "attackEfficiencyPercent", "blocks"
                ],
                ignoreOrder: true);
            PropertyNames(item["player"]!.AsObject()).ShouldBe(["id", "fullName"], ignoreOrder: true);
            PropertyNames(item["rosters"]![0]!.AsObject()).ShouldBe(["id", "name"], ignoreOrder: true);
            item["pointsTotal"]!.GetValue<int>().ShouldBe(18);
            item["attackSuccessPercent"].ShouldBeNull();
        }

        [Fact]
        public async Task GetSeasonPlayerStatistics_Should_ReturnNotFoundAsProblemDetails_When_TheSeasonDoesNotExist()
        {
            var response = await Get(Url(EntityId.New()));

            await response.ShouldHaveStatusCode(HttpStatusCode.NotFound);
            response.ShouldHaveMediaType(MediaTypeNames.Application.ProblemJson);
            var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(TestContext.Current.CancellationToken);
            problem.ShouldNotBeNull().Status.ShouldBe(StatusCodes.Status404NotFound);
        }

        [Theory]
        [InlineData("sort=height", "sort")]
        [InlineData("position=goalkeeper", "position")]
        [InlineData("limit=101", "limit")]
        [InlineData("offset=-1", "offset")]
        public async Task GetSeasonPlayerStatistics_Should_ReturnBadRequest_When_AParameterIsInvalid(string query, string errorKey)
        {
            var response = await Get($"{Url(EntityId.New())}?{query}");

            await response.ShouldHaveStatusCode(HttpStatusCode.BadRequest);
            response.ShouldHaveMediaType(MediaTypeNames.Application.ProblemJson);
            var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(TestContext.Current.CancellationToken);
            problem.ShouldNotBeNull().Errors.Keys.ShouldBe([errorKey]);
        }

        [Theory]
        [InlineData("rosterId=abc")]
        [InlineData("minReceptions=many")]
        public async Task GetSeasonPlayerStatistics_Should_ReturnBadRequest_When_AParameterCannotBeParsed(string query)
        {
            var response = await Get($"{Url(EntityId.New())}?{query}");

            await response.ShouldHaveStatusCode(HttpStatusCode.BadRequest);
            response.ShouldHaveMediaType(MediaTypeNames.Application.ProblemJson);
        }

        private static string Url(Guid seasonId)
        {
            return $"/api/v1/seasons/{seasonId}/player-statistics";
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
