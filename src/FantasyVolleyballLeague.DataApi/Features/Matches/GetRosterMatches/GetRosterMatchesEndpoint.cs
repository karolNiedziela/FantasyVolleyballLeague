using FantasyVolleyballLeague.DataApi.Common.API.DateRange;
using FantasyVolleyballLeague.DataApi.Common.API.Paging;
using FantasyVolleyballLeague.DataApi.Common.API.Sorting;
using FantasyVolleyballLeague.DataApi.Common.API.Summaries;
using FantasyVolleyballLeague.DataApi.Common.Endpoints;
using FantasyVolleyballLeague.DataApi.Common.Handlers;
using FantasyVolleyballLeague.VolleyballData.Domain;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FantasyVolleyballLeague.DataApi.Features.Matches.GetRosterMatches
{
    internal sealed class GetRosterMatchesEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet(MatchesRoutes.ByRoster, GetRosterMatches)
                .WithName(nameof(GetRosterMatches))
                .WithSummary("List matches of a roster")
                .WithDescription("Returns a page of the matches a roster played at home or away, optionally filtered by status, date range and whether the match has statistics, sorted by date or match number. Same as listing matches with the rosterId filter, but answers 404 when the roster does not exist.")
                .WithTags(MatchesRoutes.Tag)
                .WithStatusFilter()
                .WithDateRange("match date")
                .WithHasStatisticsFilter()
                .WithSorting<GetRosterMatchesQuery, Match>()
                .WithPaging()
                .ProducesProblem(StatusCodes.Status404NotFound);
        }

        private static async Task<Results<PagedOk<MatchSummaryResponse>, ProblemHttpResult>> GetRosterMatches(
            [AsParameters] GetRosterMatchesQuery query,
            IQueryHandler<GetRosterMatchesQuery, PagedResponse<MatchSummaryResponse>?> handler,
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
