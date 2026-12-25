using FantasyVolleyballLeague.DataApi.Common.API.DateRange;
using FantasyVolleyballLeague.DataApi.Common.API.Paging;
using FantasyVolleyballLeague.DataApi.Common.API.Sorting;
using FantasyVolleyballLeague.DataApi.Common.API.Summaries;
using FantasyVolleyballLeague.DataApi.Common.Endpoints;
using FantasyVolleyballLeague.DataApi.Common.Handlers;
using FantasyVolleyballLeague.VolleyballData.Domain;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FantasyVolleyballLeague.DataApi.Features.Matches.GetSeasonMatches
{
    internal sealed class GetSeasonMatchesEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet(MatchesRoutes.BySeason, GetSeasonMatches)
                .WithName(nameof(GetSeasonMatches))
                .WithSummary("List matches of a season")
                .WithDescription("Returns a page of the matches of one season, optionally filtered by round, roster (home or away), status, date range and whether the match has statistics, sorted by date or match number. Same as listing matches with the seasonId filter, but answers 404 when the season does not exist.")
                .WithTags(MatchesRoutes.Tag)
                .WithRoundFilter()
                .WithRosterFilter()
                .WithStatusFilter()
                .WithDateRange("match date")
                .WithHasStatisticsFilter()
                .WithSorting<GetSeasonMatchesQuery, Match>()
                .WithPaging()
                .ProducesProblem(StatusCodes.Status404NotFound);
        }

        private static async Task<Results<PagedOk<MatchSummaryResponse>, ProblemHttpResult>> GetSeasonMatches(
            [AsParameters] GetSeasonMatchesQuery query,
            IQueryHandler<GetSeasonMatchesQuery, PagedResponse<MatchSummaryResponse>?> handler,
            CancellationToken cancellationToken)
        {
            var result = await handler.HandleAsync(query, cancellationToken);

            if (result is null)
            {
                return TypedResults.Problem(statusCode: StatusCodes.Status404NotFound);
            }

            return PagedResults.Ok(result);
        }
    }
}
