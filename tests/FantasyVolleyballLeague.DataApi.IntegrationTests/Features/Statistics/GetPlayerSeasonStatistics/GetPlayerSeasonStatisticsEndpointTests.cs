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

namespace FantasyVolleyballLeague.DataApi.IntegrationTests.Features.Statistics.GetPlayerSeasonStatistics
{
    public sealed class GetPlayerSeasonStatisticsEndpointTests : IntegrationTestBase
    {
        private static readonly string[] StatisticsProperties =
        [
            "matchesPlayed", "pointsTotal", "pointsPerMatch", "serveTotal", "serveErrors", "aces", "receptionTotal",
            "receptionErrors", "receptionPositivePercent", "receptionPerfectPercent", "attackTotal", "attackErrors",
            "attackBlocked", "attackPoints", "attackSuccessPercent", "attackEfficiencyPercent", "blocks"
        ];

        private readonly League _men = new League("Men's league", 1, Country.Poland.Id, LeagueGender.Men.Id);

        public GetPlayerSeasonStatisticsEndpointTests(DataApiFactory factory)
            : base(factory)
        {
        }

        [Fact]
        public async Task GetPlayerSeasonStatistics_Should_ReturnTheDocumentedJsonShape()
        {
            var arena = new MatchArena(_men);
            var match = arena.Match(sets: [(25, 20), (25, 20), (25, 20)], statisticsLevel: StatisticsLevel.Full);
            var player = NameSeeds.Player("Jan Kowalski");
            await SeedAsync(_men, player);
            await SeedAsync(arena.Entities.Concat([match, StatisticsSeeds.Line(match, arena.Home, player, pointsTotal: 18)]));

            var response = await Get(player.Id);

            await response.ShouldHaveStatusCode(HttpStatusCode.OK);
            response.ShouldHaveMediaType(MediaTypeNames.Application.Json);
            var root = (await response.Content.ReadFromJsonAsync<JsonObject>(TestContext.Current.CancellationToken)).ShouldNotBeNull();
            PropertyNames(root).ShouldBe(["seasons", "career"], ignoreOrder: true);
            var season = root["seasons"]!.AsArray().ShouldHaveSingleItem()!.AsObject();
            PropertyNames(season).ShouldBe(["season", "league", "leagueName", "rosters", .. StatisticsProperties], ignoreOrder: true);
            PropertyNames(season["season"]!.AsObject()).ShouldBe(["id", "name", "startYear", "endYear"], ignoreOrder: true);
            PropertyNames(season["league"]!.AsObject()).ShouldBe(["id", "name", "divisionNumber", "country", "gender"], ignoreOrder: true);
            PropertyNames(season["rosters"]![0]!.AsObject()).ShouldBe(["id", "name"], ignoreOrder: true);
            season["pointsTotal"]!.GetValue<int>().ShouldBe(18);
            var career = root["career"]!.AsObject();
            PropertyNames(career).ShouldBe(StatisticsProperties, ignoreOrder: true);
            career["pointsTotal"]!.GetValue<int>().ShouldBe(18);
        }

        [Fact]
        public async Task GetPlayerSeasonStatistics_Should_ReturnNotFoundAsProblemDetails_When_ThePlayerDoesNotExist()
        {
            var response = await Get(EntityId.New());

            await response.ShouldHaveStatusCode(HttpStatusCode.NotFound);
            response.ShouldHaveMediaType(MediaTypeNames.Application.ProblemJson);
            var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(TestContext.Current.CancellationToken);
            problem.ShouldNotBeNull().Status.ShouldBe(StatusCodes.Status404NotFound);
        }

        private static IEnumerable<string> PropertyNames(JsonObject node)
        {
            return node.Select(property => property.Key);
        }

        private async Task<HttpResponseMessage> Get(Guid playerId)
        {
            var uri = new Uri($"/api/v1/players/{playerId}/season-statistics", UriKind.Relative);

            return await Client.GetAsync(uri, TestContext.Current.CancellationToken);
        }
    }
}
