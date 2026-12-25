using FantasyVolleyballLeague.DataApi.Common.API;
using FantasyVolleyballLeague.DataApi.Common.API.DateRange;
using FantasyVolleyballLeague.DataApi.Common.API.Paging;
using FantasyVolleyballLeague.DataApi.Common.API.Sorting;
using FantasyVolleyballLeague.DataApi.Common.Endpoints;
using FantasyVolleyballLeague.DataApi.Common.Handlers;
using FantasyVolleyballLeague.VolleyballData.Domain;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FantasyVolleyballLeague.DataApi.Features.Statistics.GetPlayerStatistics
{
    internal sealed class GetPlayerStatisticsEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet(StatisticsRoutes.OfPlayer, GetPlayerStatistics)
                .WithName(nameof(GetPlayerStatistics))
                .WithSummary("List the statistics of a player")
                .WithDescription("Returns a page of the match statistics of a player, one item per match with the match (rosters, sets won and the points of each set) and the roster the player played for, newest match first. Optionally filtered by season, league and date range. Matches with the statistics level lineup_only have null statistics. Answers 404 when the player does not exist.")
                .WithTags(StatisticsRoutes.Tag)
                .WithParameterDescription(StatisticsQueryParameters.SeasonId, "Id of the season.")
                .WithParameterDescription(StatisticsQueryParameters.LeagueId, "Id of the league.")
                .WithDateRange("match date")
                .WithSorting<GetPlayerStatisticsQuery, PlayerMatchStatistics>()
                .WithPaging()
                .ProducesProblem(StatusCodes.Status404NotFound);
        }

        private static async Task<Results<PagedOk<PlayerStatisticsResponse>, ProblemHttpResult>> GetPlayerStatistics(
            [AsParameters] GetPlayerStatisticsQuery query,
            IQueryHandler<GetPlayerStatisticsQuery, PagedResponse<PlayerStatisticsResponse>?> handler,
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
