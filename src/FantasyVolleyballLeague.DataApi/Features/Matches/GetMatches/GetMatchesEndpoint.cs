using FantasyVolleyballLeague.DataApi.Common.API.DateRange;
using FantasyVolleyballLeague.DataApi.Common.API.Paging;
using FantasyVolleyballLeague.DataApi.Common.API.Sorting;
using FantasyVolleyballLeague.DataApi.Common.API.Summaries;
using FantasyVolleyballLeague.DataApi.Common.Endpoints;
using FantasyVolleyballLeague.DataApi.Common.Handlers;
using FantasyVolleyballLeague.VolleyballData.Domain;

namespace FantasyVolleyballLeague.DataApi.Features.Matches.GetMatches
{
    internal sealed class GetMatchesEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet(MatchesRoutes.Resource, GetMatches)
                .WithName(nameof(GetMatches))
                .WithSummary("List matches")
                .WithDescription("Returns a page of matches with the rosters, the sets won and the points of each set, optionally filtered by league, season, round, roster (home or away), status, gender, date range and whether the match has statistics, sorted by date or match number.")
                .WithTags(MatchesRoutes.Tag)
                .WithLeagueFilter()
                .WithSeasonFilter()
                .WithRoundFilter()
                .WithRosterFilter()
                .WithStatusFilter()
                .WithGenderFilter()
                .WithDateRange("match date")
                .WithHasStatisticsFilter()
                .WithSorting<GetMatchesQuery, Match>()
                .WithPaging();
        }

        private static async Task<PagedOk<MatchSummaryResponse>> GetMatches(
            [AsParameters] GetMatchesQuery query,
            IQueryHandler<GetMatchesQuery, PagedResponse<MatchSummaryResponse>> handler,
            CancellationToken cancellationToken)
        {
            var result = await handler.HandleAsync(query, cancellationToken);

            return PagedResults.Ok(result);
        }
    }
}
