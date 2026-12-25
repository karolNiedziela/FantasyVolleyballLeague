using FantasyVolleyballLeague.DataApi.Common.Endpoints;
using FantasyVolleyballLeague.DataApi.Common.Handlers;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FantasyVolleyballLeague.DataApi.Features.Statistics.GetPlayerSeasonStatistics
{
    internal sealed class GetPlayerSeasonStatisticsEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet(StatisticsRoutes.OfPlayerSeasons, GetPlayerSeasonStatistics)
                .WithName(nameof(GetPlayerSeasonStatistics))
                .WithSummary("Get the statistics of a player season by season")
                .WithDescription("Returns the statistics of a player summed per season of a league, newest season first, and summed over the career. The career can be incomplete: seasons with the statistics level lineup_only are listed with null statistics and are not part of it, and some matches of other seasons are missing from the source (mainly 2019/20 to 2021/22). Seasons in which the player was on a roster but has no match are not listed; see /players/{id}/rosters for them. Career is null when no season has statistics. Answers 404 when the player does not exist.")
                .WithTags(StatisticsRoutes.Tag)
                .ProducesProblem(StatusCodes.Status404NotFound);
        }

        private static async Task<Results<Ok<PlayerSeasonStatisticsResponse>, ProblemHttpResult>> GetPlayerSeasonStatistics(
            [AsParameters] GetPlayerSeasonStatisticsQuery query,
            IQueryHandler<GetPlayerSeasonStatisticsQuery, Result<PlayerSeasonStatisticsResponse>> handler,
            CancellationToken cancellationToken)
        {
            var result = await handler.HandleAsync(query, cancellationToken);

            return result.ToOk();
        }
    }
}
