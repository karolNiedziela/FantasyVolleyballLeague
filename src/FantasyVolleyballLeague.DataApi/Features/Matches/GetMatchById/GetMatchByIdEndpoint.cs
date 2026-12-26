using FantasyVolleyballLeague.DataApi.Common.Endpoints;
using FantasyVolleyballLeague.DataApi.Common.Handlers;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FantasyVolleyballLeague.DataApi.Features.Matches.GetMatchById
{
    internal sealed class GetMatchByIdEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet(MatchesRoutes.ResourceById, GetMatchById)
                .WithName(nameof(GetMatchById))
                .WithSummary("Get match by ID")
                .WithDescription("Returns a match with its league, season and round (with phase and stage), the rosters, the sets won and the points of each set, the venue, the officials, the attendance, the most valuable player and the awards won in the match. The venue, officials, attendance, MVP and awards are empty for matches that have not been played or lack the data.")
                .WithTags(MatchesRoutes.Tag)
                .ProducesProblem(StatusCodes.Status404NotFound);
        }

        private static async Task<Results<Ok<GetMatchByIdResponse>, ProblemHttpResult>> GetMatchById(
            [AsParameters] GetMatchByIdQuery query,
            IQueryHandler<GetMatchByIdQuery, Result<GetMatchByIdResponse>> handler,
            CancellationToken cancellationToken)
        {
            var result = await handler.HandleAsync(query, cancellationToken);

            return result.ToOk();
        }
    }
}
