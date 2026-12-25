using FantasyVolleyballLeague.DataApi.Common.API.Paging;
using FantasyVolleyballLeague.DataApi.Common.API.Sorting;
using Microsoft.AspNetCore.Mvc;

namespace FantasyVolleyballLeague.DataApi.Features.Statistics.GetSeasonPlayerStatistics
{
    internal sealed record GetSeasonPlayerStatisticsQuery(
        Guid SeasonId,
        [FromQuery(Name = StatisticsQueryParameters.RosterId)] Guid? RosterId = null,
        [FromQuery(Name = StatisticsQueryParameters.Position)] string? Position = null,
        [FromQuery(Name = StatisticsQueryParameters.MinReceptions)] int? MinReceptions = null,
        [FromQuery(Name = SortingQueryParameters.Sort)] string? Sort = null,
        [FromQuery(Name = PagingQueryParameters.Offset)] int Offset = PagingDefaults.DefaultOffset,
        [FromQuery(Name = PagingQueryParameters.Limit)] int Limit = PagingDefaults.DefaultLimit) : ISortableQuery<PlayerStatisticsTotals>, IPagedQuery
    {
        public static SortMap<PlayerStatisticsTotals> SortMap { get; } = new SortMap<PlayerStatisticsTotals>(x => x.PlayerOrSeasonId)
            .Add(StatisticsSortFields.Points, x => x.PointsTotal)
            .AddWithNullsLast(
                StatisticsSortFields.PointsPerMatch,
                x => x.MatchesPlayed == 0 ? null : (decimal?)x.PointsTotal / x.MatchesPlayed)
            .Add(StatisticsSortFields.MatchesPlayed, x => x.MatchesPlayed)
            .Add(StatisticsSortFields.Aces, x => x.Aces)
            .Add(StatisticsSortFields.Blocks, x => x.Blocks)
            .AddWithNullsLast(
                StatisticsSortFields.ReceptionPositivePercent,
                x => x.ReceptionTotalWithPositiveCount == 0 ? null : (decimal?)x.ReceptionPositiveCount / x.ReceptionTotalWithPositiveCount)
            .WithDefault($"-{StatisticsSortFields.Points}");
    }
}
