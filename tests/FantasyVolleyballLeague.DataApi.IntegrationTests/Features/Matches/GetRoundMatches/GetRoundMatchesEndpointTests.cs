using System.Net;
using System.Net.Http.Json;
using System.Net.Mime;
using FantasyVolleyballLeague.DataApi.Common.API.Paging;
using FantasyVolleyballLeague.DataApi.Common.API.Summaries;
using FantasyVolleyballLeague.DataApi.IntegrationTests.Fixtures;
using FantasyVolleyballLeague.DataApi.IntegrationTests.Seeds;
using FantasyVolleyballLeague.VolleyballData.Domain;
using FantasyVolleyballLeague.VolleyballData.Domain.Lookups;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FantasyVolleyballLeague.DataApi.IntegrationTests.Features.Matches.GetRoundMatches
{
    public sealed class GetRoundMatchesEndpointTests : IntegrationTestBase
    {
        private readonly League _men = new League("Men's league", 1, Country.Poland.Id, LeagueGender.Men.Id);

        public GetRoundMatchesEndpointTests(DataApiFactory factory)
            : base(factory)
        {
        }

        [Fact]
        public async Task GetRoundMatches_Should_ReturnTheMatchesOfTheRoundByDateWithDefaultPaging()
        {
            var arena = new MatchArena(_men);
            var later = arena.Match(date: new DateTimeOffset(2023, 10, 2, 18, 0, 0, TimeSpan.Zero));
            var earlier = arena.Match(date: new DateTimeOffset(2023, 10, 1, 18, 0, 0, TimeSpan.Zero));
            await SeedAsync(_men);
            await SeedAsync(arena.Entities.Concat([later, earlier]));

            var response = await Get(Url(arena.Round.Id));
            var page = await ReadPage(response);

            response.ShouldHaveMediaType(MediaTypeNames.Application.Json);
            page.Offset.ShouldBe(0);
            page.Limit.ShouldBe(25);
            page.TotalCount.ShouldBe(2);
            page.Items.Select(match => match.Id).ShouldBe([earlier.Id, later.Id]);
        }

        [Fact]
        public async Task GetRoundMatches_Should_ReturnNotFoundAsProblemDetails_When_TheRoundDoesNotExist()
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
        public async Task GetRoundMatches_Should_ReturnNotFound_When_TheRoundIdIsNotAGuid(string roundId)
        {
            var response = await Get($"/api/v1/rounds/{roundId}/matches");

            await response.ShouldHaveStatusCode(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task GetRoundMatches_Should_FilterByStatus()
        {
            var arena = new MatchArena(_men);
            var scheduled = arena.Match();
            var finished = arena.Match(sets: [(25, 20), (25, 20), (25, 20)]);
            await SeedAsync(_men);
            await SeedAsync(arena.Entities.Concat([scheduled, finished]));

            var page = await ReadPage(await Get($"{Url(arena.Round.Id)}?status=finished"));

            page.Items.ShouldHaveSingleItem().Id.ShouldBe(finished.Id);
        }

        [Theory]
        [InlineData("status=played", "status")]
        [InlineData("sort=venue", "sort")]
        [InlineData("limit=101", "limit")]
        [InlineData("offset=-1", "offset")]
        public async Task GetRoundMatches_Should_ReturnBadRequest_When_AParameterIsInvalid(string query, string errorKey)
        {
            var arena = new MatchArena(_men);
            await SeedAsync(_men);
            await SeedAsync(arena.Entities);

            var response = await Get($"{Url(arena.Round.Id)}?{query}");

            await response.ShouldHaveStatusCode(HttpStatusCode.BadRequest);
            response.ShouldHaveMediaType(MediaTypeNames.Application.ProblemJson);
            var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(TestContext.Current.CancellationToken);
            problem.ShouldNotBeNull().Errors.Keys.ShouldBe([errorKey]);
        }

        private static string Url(Guid roundId)
        {
            return $"/api/v1/rounds/{roundId}/matches";
        }

        private async Task<HttpResponseMessage> Get(string pathAndQuery)
        {
            return await Client.GetAsync(new Uri(pathAndQuery, UriKind.Relative), TestContext.Current.CancellationToken);
        }

        private static async Task<PagedResponse<MatchSummaryResponse>> ReadPage(HttpResponseMessage response)
        {
            await response.ShouldHaveStatusCode(HttpStatusCode.OK);
            var page = await response.Content.ReadFromJsonAsync<PagedResponse<MatchSummaryResponse>>(TestContext.Current.CancellationToken);

            return page.ShouldNotBeNull();
        }
    }
}
