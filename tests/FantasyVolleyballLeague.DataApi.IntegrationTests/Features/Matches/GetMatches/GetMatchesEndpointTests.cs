using System.Net;
using System.Net.Http.Json;
using System.Net.Mime;
using System.Text.Json;
using FantasyVolleyballLeague.DataApi.IntegrationTests.Fixtures;
using FantasyVolleyballLeague.DataApi.IntegrationTests.Seeds;
using FantasyVolleyballLeague.VolleyballData.Domain;
using FantasyVolleyballLeague.VolleyballData.Domain.Lookups;
using Microsoft.AspNetCore.Http;

namespace FantasyVolleyballLeague.DataApi.IntegrationTests.Features.Matches.GetMatches
{
    public sealed class GetMatchesEndpointTests : IntegrationTestBase
    {
        private const string Matches = "/api/v1/matches";

        private readonly League _men = new League("Men's league", 1, Country.Poland.Id, LeagueGender.Men.Id);

        public GetMatchesEndpointTests(DataApiFactory factory)
            : base(factory)
        {
        }

        [Fact]
        public async Task GetMatches_Should_ReturnTheJsonShapeOfAMatch()
        {
            var arena = new MatchArena(_men);
            var match = arena.Match(
                date: new DateTimeOffset(2023, 10, 5, 17, 30, 0, TimeSpan.Zero),
                matchNumber: "12",
                sets: [(25, 20), (22, 25), (25, 23), (25, 19)],
                statisticsLevel: StatisticsLevel.Full);
            await SeedAsync(_men);
            await SeedAsync(arena.Entities.Append(match));

            var response = await Get(Matches);

            await response.ShouldHaveStatusCode(HttpStatusCode.OK);
            response.ShouldHaveMediaType(MediaTypeNames.Application.Json);
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
            var root = json.RootElement;
            root.GetProperty("offset").GetInt32().ShouldBe(0);
            root.GetProperty("limit").GetInt32().ShouldBe(25);
            root.GetProperty("totalCount").GetInt32().ShouldBe(1);
            var item = root.GetProperty("items")[0];
            item.EnumerateObject().Select(property => property.Name).ShouldBe(
                [
                    "id",
                    "date",
                    "isTimeConfirmed",
                    "matchNumber",
                    "status",
                    "statisticsLevel",
                    "homeRoster",
                    "awayRoster",
                    "homeSetsWon",
                    "awaySetsWon",
                    "sets"
                ],
                ignoreOrder: true);
            item.GetProperty("id").GetGuid().ShouldBe(match.Id);
            item.GetProperty("date").GetDateTimeOffset().ShouldBe(new DateTimeOffset(2023, 10, 5, 17, 30, 0, TimeSpan.Zero));
            item.GetProperty("status").GetString().ShouldBe("finished");
            item.GetProperty("statisticsLevel").GetString().ShouldBe("full");
            item.GetProperty("homeSetsWon").GetInt32().ShouldBe(3);
            item.GetProperty("awaySetsWon").GetInt32().ShouldBe(1);
            var homeRoster = item.GetProperty("homeRoster");
            homeRoster.EnumerateObject().Select(property => property.Name).ShouldBe(["id", "name"], ignoreOrder: true);
            homeRoster.GetProperty("id").GetGuid().ShouldBe(arena.Home.Id);
            var firstSet = item.GetProperty("sets")[0];
            firstSet.EnumerateObject().Select(property => property.Name).ShouldBe(["homePoints", "awayPoints"], ignoreOrder: true);
            firstSet.GetProperty("homePoints").GetInt32().ShouldBe(25);
            firstSet.GetProperty("awayPoints").GetInt32().ShouldBe(20);
        }

        [Fact]
        public async Task GetMatches_Should_ReturnNullSetsWon_When_TheMatchIsNotPlayed()
        {
            var arena = new MatchArena(_men);
            await SeedAsync(_men);
            await SeedAsync(arena.Entities.Append(arena.Match()));

            var response = await Get(Matches);

            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
            var item = json.RootElement.GetProperty("items")[0];
            item.GetProperty("homeSetsWon").ValueKind.ShouldBe(JsonValueKind.Null);
            item.GetProperty("awaySetsWon").ValueKind.ShouldBe(JsonValueKind.Null);
            item.GetProperty("sets").GetArrayLength().ShouldBe(0);
        }

        [Fact]
        public async Task GetMatches_Should_FilterByTheDateRangeFromTheQueryString()
        {
            var arena = new MatchArena(_men);
            var inRange = arena.Match(date: new DateTimeOffset(2023, 10, 15, 18, 0, 0, TimeSpan.Zero));
            var outside = arena.Match(date: new DateTimeOffset(2023, 12, 15, 18, 0, 0, TimeSpan.Zero));
            await SeedAsync(_men);
            await SeedAsync(arena.Entities.Concat([inRange, outside]));

            var response = await Get($"{Matches}?dateFrom=2023-10-01&dateTo=2023-10-31&status=scheduled&hasStatistics=false");

            await response.ShouldHaveStatusCode(HttpStatusCode.OK);
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
            var items = json.RootElement.GetProperty("items");
            items.GetArrayLength().ShouldBe(1);
            items[0].GetProperty("id").GetGuid().ShouldBe(inRange.Id);
        }

        [Theory]
        [InlineData("status", "played")]
        [InlineData("status", "Finished")]
        [InlineData("gender", "female")]
        [InlineData("gender", "Men")]
        public async Task GetMatches_Should_ReturnBadRequest_When_ALookupCodeIsUnknown(string parameter, string value)
        {
            var response = await Get($"{Matches}?{parameter}={value}");
            var problem = await ReadProblem(response);

            problem.Errors.Keys.ShouldBe([parameter]);
            problem.Errors[parameter].ShouldHaveSingleItem().ShouldContain($"'{value}'");
        }

        [Fact]
        public async Task GetMatches_Should_ReturnBadRequest_When_DateFromIsLaterThanDateTo()
        {
            var response = await Get($"{Matches}?dateFrom=2023-11-01&dateTo=2023-10-31");
            var problem = await ReadProblem(response);

            problem.Errors.Keys.ShouldBe(["dateFrom"]);
        }

        [Theory]
        [InlineData("dateFrom=yesterday")]
        [InlineData("dateTo=31.10.2023")]
        [InlineData("hasStatistics=maybe")]
        [InlineData("leagueId=abc")]
        [InlineData("seasonId=abc")]
        [InlineData("roundId=abc")]
        [InlineData("rosterId=abc")]
        [InlineData("sort=venue")]
        [InlineData("limit=101")]
        [InlineData("offset=-1")]
        public async Task GetMatches_Should_ReturnBadRequest_When_AParameterIsInvalid(string query)
        {
            var response = await Get($"{Matches}?{query}");

            await response.ShouldHaveStatusCode(HttpStatusCode.BadRequest);
            response.ShouldHaveMediaType(MediaTypeNames.Application.ProblemJson);
        }

        private async Task<HttpResponseMessage> Get(string pathAndQuery)
        {
            return await Client.GetAsync(new Uri(pathAndQuery, UriKind.Relative), TestContext.Current.CancellationToken);
        }

        private static async Task<HttpValidationProblemDetails> ReadProblem(HttpResponseMessage response)
        {
            await response.ShouldHaveStatusCode(HttpStatusCode.BadRequest);
            response.ShouldHaveMediaType(MediaTypeNames.Application.ProblemJson);
            var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(TestContext.Current.CancellationToken);

            return problem.ShouldNotBeNull();
        }
    }
}
