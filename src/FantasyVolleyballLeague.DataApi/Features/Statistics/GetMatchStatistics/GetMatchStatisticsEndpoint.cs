using FantasyVolleyballLeague.DataApi.Common.Endpoints;
using FantasyVolleyballLeague.DataApi.Common.Handlers;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FantasyVolleyballLeague.DataApi.Features.Statistics.GetMatchStatistics
{
    internal sealed class GetMatchStatisticsEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet(StatisticsRoutes.OfMatch, GetMatchStatistics)
                .WithName(nameof(GetMatchStatistics))
                .WithSummary("Get the statistics of a match")
                .WithDescription("Returns the statistics level of a match and the stat lines of its players, grouped into the home and the away roster, each by shirt number. A match with the level lineup_only lists its players with null statistics, and a match with the level none (for example a scheduled one) has empty lists. Answers 404 when the match does not exist.")
                .WithTags(StatisticsRoutes.Tag)
                .ProducesProblem(StatusCodes.Status404NotFound);
        }

        private static async Task<Results<Ok<GetMatchStatisticsResponse>, ProblemHttpResult>> GetMatchStatistics(
            [AsParameters] GetMatchStatisticsQuery query,
            IQueryHandler<GetMatchStatisticsQuery, GetMatchStatisticsResponse?> handler,
            CancellationToken cancellationToken)
        {
            var result = await handler.HandleAsync(query, cancellationToken);

            if (result is null)
            {
                return TypedResults.Problem(statusCode: StatusCodes.Status404NotFound);
            }

            return TypedResults.Ok(result);
        }
    }
}
