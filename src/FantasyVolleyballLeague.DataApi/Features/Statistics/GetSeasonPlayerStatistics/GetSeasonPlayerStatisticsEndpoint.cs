using FantasyVolleyballLeague.DataApi.Common.API;
using FantasyVolleyballLeague.DataApi.Common.API.Lookups;
using FantasyVolleyballLeague.DataApi.Common.API.Paging;
using FantasyVolleyballLeague.DataApi.Common.API.Sorting;
using FantasyVolleyballLeague.DataApi.Common.Endpoints;
using FantasyVolleyballLeague.DataApi.Common.Handlers;
using FantasyVolleyballLeague.VolleyballData.Domain.Lookups;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FantasyVolleyballLeague.DataApi.Features.Statistics.GetSeasonPlayerStatistics
{
    internal sealed class GetSeasonPlayerStatisticsEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet(StatisticsRoutes.OfSeasonPlayers, GetSeasonPlayerStatistics)
                .WithName(nameof(GetSeasonPlayerStatistics))
                .WithSummary("List the season statistics of players")
                .WithDescription("Returns a page of the players of a season with their statistics summed over the season, one item per player also when the player changed clubs, best scorers first. Sort by -blocks, -aces or -receptionPositivePercent for the best blockers, servers or receivers. Seasons with the statistics level lineup_only have null statistics. Answers 404 when the season does not exist.")
                .WithTags(StatisticsRoutes.Tag)
                .WithParameterDescription(StatisticsQueryParameters.RosterId, "Id of a roster of the season. Counts only the matches played for that roster.")
                .WithCodeFilter(
                    StatisticsQueryParameters.Position,
                    "Position of the player on any roster of the season. Players without a known position never match.",
                    PlayerPosition.All.Select(position => position.Code))
                .WithParameterDescription(
                    StatisticsQueryParameters.MinReceptions,
                    "Keeps the players with at least this many receptions, for example 100 in a full season. Useful with sort=-receptionPositivePercent, where a player with one good reception has 100%. Without it every player is listed.")
                .WithSorting<GetSeasonPlayerStatisticsQuery, PlayerStatisticsTotals>()
                .WithPaging()
                .ProducesProblem(StatusCodes.Status404NotFound);
        }

        private static async Task<Results<PagedOk<SeasonPlayerStatisticsResponse>, ProblemHttpResult>> GetSeasonPlayerStatistics(
            [AsParameters] GetSeasonPlayerStatisticsQuery query,
            IQueryHandler<GetSeasonPlayerStatisticsQuery, PagedResponse<SeasonPlayerStatisticsResponse>?> handler,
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
