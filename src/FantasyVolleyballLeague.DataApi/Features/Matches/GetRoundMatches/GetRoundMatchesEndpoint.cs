using FantasyVolleyballLeague.DataApi.Common.API.Paging;
using FantasyVolleyballLeague.DataApi.Common.API.Sorting;
using FantasyVolleyballLeague.DataApi.Common.API.Summaries;
using FantasyVolleyballLeague.DataApi.Common.Endpoints;
using FantasyVolleyballLeague.DataApi.Common.Handlers;
using FantasyVolleyballLeague.VolleyballData.Domain;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FantasyVolleyballLeague.DataApi.Features.Matches.GetRoundMatches
{
    internal sealed class GetRoundMatchesEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet(MatchesRoutes.ByRound, GetRoundMatches)
                .WithName(nameof(GetRoundMatches))
                .WithSummary("List matches of a round")
                .WithDescription("Returns a page of the matches of one round, optionally filtered by status and whether the match has statistics, sorted by date or match number. Same as listing matches with the roundId filter, but answers 404 when the round does not exist.")
                .WithTags(MatchesRoutes.Tag)
                .WithStatusFilter()
                .WithHasStatisticsFilter()
                .WithSorting<GetRoundMatchesQuery, Match>()
                .WithPaging()
                .ProducesProblem(StatusCodes.Status404NotFound);
        }

        private static async Task<Results<PagedOk<MatchSummaryResponse>, ProblemHttpResult>> GetRoundMatches(
            [AsParameters] GetRoundMatchesQuery query,
            IQueryHandler<GetRoundMatchesQuery, PagedResponse<MatchSummaryResponse>?> handler,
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
