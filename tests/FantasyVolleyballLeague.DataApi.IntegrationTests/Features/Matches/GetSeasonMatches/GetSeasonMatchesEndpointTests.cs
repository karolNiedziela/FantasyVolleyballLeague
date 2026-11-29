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

namespace FantasyVolleyballLeague.DataApi.IntegrationTests.Features.Matches.GetSeasonMatches
{
    public sealed class GetSeasonMatchesEndpointTests : IntegrationTestBase
    {
        private readonly League _men = new League("Men's league", 1, Country.Poland.Id, LeagueGender.Men.Id);

        public GetSeasonMatchesEndpointTests(DataApiFactory factory)
            : base(factory)
        {
        }

        [Fact]
        public async Task GetSeasonMatches_Should_ReturnTheMatchesOfTheSeasonByDateWithDefaultPaging()
        {
            var arena = new MatchArena(_men);
            var later = arena.Match(date: new DateTimeOffset(2023, 10, 2, 18, 0, 0, TimeSpan.Zero));
            var earlier = arena.Match(date: new DateTimeOffset(2023, 10, 1, 18, 0, 0, TimeSpan.Zero));
            await SeedAsync(_men);
            await SeedAsync(arena.Entities.Concat([later, earlier]));

            var response = await Get(Url(arena.Season.Id));
            var page = await ReadPage(response);

            response.ShouldHaveMediaType(MediaTypeNames.Application.Json);
            page.Offset.ShouldBe(0);
            page.Limit.ShouldBe(25);
            page.TotalCount.ShouldBe(2);
            page.Items.Select(match => match.Id).ShouldBe([earlier.Id, later.Id]);
        }

        [Fact]
        public async Task GetSeasonMatches_Should_ReturnNotFoundAsProblemDetails_When_TheSeasonDoesNotExist()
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
        public async Task GetSeasonMatches_Should_ReturnNotFound_When_TheSeasonIdIsNotAGuid(string seasonId)
        {
            var response = await Get($"/api/v1/seasons/{seasonId}/matches");

            await response.ShouldHaveStatusCode(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task GetSeasonMatches_Should_FilterByTheDateRangeAndStatus()
        {
            var arena = new MatchArena(_men);
            var inRange = arena.Match(date: new DateTimeOffset(2023, 10, 15, 18, 0, 0, TimeSpan.Zero));
            var outside = arena.Match(date: new DateTimeOffset(2023, 12, 15, 18, 0, 0, TimeSpan.Zero));
            await SeedAsync(_men);
            await SeedAsync(arena.Entities.Concat([inRange, outside]));

            var page = await ReadPage(await Get($"{Url(arena.Season.Id)}?dateFrom=2023-10-01&dateTo=2023-10-31&status=scheduled"));

            page.Items.ShouldHaveSingleItem().Id.ShouldBe(inRange.Id);
        }

        [Fact]
        public async Task GetSeasonMatches_Should_ReturnBadRequest_When_DateFromIsLaterThanDateTo()
        {
            var arena = new MatchArena(_men);
            await SeedAsync(_men);
            await SeedAsync(arena.Entities);

            var problem = await ReadProblem(await Get($"{Url(arena.Season.Id)}?dateFrom=2023-11-01&dateTo=2023-10-31"));

            problem.Errors.Keys.ShouldBe(["dateFrom"]);
        }

        [Theory]
        [InlineData("status", "played")]
        [InlineData("status", "Finished")]
        public async Task GetSeasonMatches_Should_ReturnBadRequest_When_ALookupCodeIsUnknown(string parameter, string value)
        {
            var arena = new MatchArena(_men);
            await SeedAsync(_men);
            await SeedAsync(arena.Entities);

            var problem = await ReadProblem(await Get($"{Url(arena.Season.Id)}?{parameter}={value}"));

            problem.Errors.Keys.ShouldBe([parameter]);
        }

        [Theory]
        [InlineData("sort=venue", "sort")]
        [InlineData("limit=101", "limit")]
        [InlineData("offset=-1", "offset")]
        public async Task GetSeasonMatches_Should_ReturnBadRequest_When_SortOrPagingIsInvalid(string query, string errorKey)
        {
            var arena = new MatchArena(_men);
            await SeedAsync(_men);
            await SeedAsync(arena.Entities);

            var problem = await ReadProblem(await Get($"{Url(arena.Season.Id)}?{query}"));

            problem.Errors.Keys.ShouldBe([errorKey]);
        }

        private static string Url(Guid seasonId)
        {
            return $"/api/v1/seasons/{seasonId}/matches";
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

        private static async Task<HttpValidationProblemDetails> ReadProblem(HttpResponseMessage response)
        {
            await response.ShouldHaveStatusCode(HttpStatusCode.BadRequest);
            response.ShouldHaveMediaType(MediaTypeNames.Application.ProblemJson);
            var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(TestContext.Current.CancellationToken);

            return problem.ShouldNotBeNull();
        }
    }
}
