using FantasyVolleyballLeague.DataApi.Common.API.DateRange;
using FantasyVolleyballLeague.DataApi.Common.API.Paging;
using FantasyVolleyballLeague.DataApi.Common.API.Sorting;
using FantasyVolleyballLeague.VolleyballData.Domain;
using Microsoft.AspNetCore.Mvc;

namespace FantasyVolleyballLeague.DataApi.Features.Statistics.GetPlayerStatistics
{
    internal sealed record GetPlayerStatisticsQuery(
        Guid PlayerId,
        [FromQuery(Name = StatisticsQueryParameters.SeasonId)] Guid? SeasonId = null,
        [FromQuery(Name = StatisticsQueryParameters.LeagueId)] Guid? LeagueId = null,
        [FromQuery(Name = DateRangeQueryParameters.DateFrom)] DateOnly? DateFrom = null,
        [FromQuery(Name = DateRangeQueryParameters.DateTo)] DateOnly? DateTo = null,
        [FromQuery(Name = SortingQueryParameters.Sort)] string? Sort = null,
        [FromQuery(Name = PagingQueryParameters.Offset)] int Offset = PagingDefaults.DefaultOffset,
        [FromQuery(Name = PagingQueryParameters.Limit)] int Limit = PagingDefaults.DefaultLimit) : ISortableQuery<PlayerMatchStatistics>, IPagedQuery
    {
        public static SortMap<PlayerMatchStatistics> SortMap { get; } = new SortMap<PlayerMatchStatistics>(x => x.Id)
            .Add(StatisticsSortFields.Date, x => x.Match.Date)
            .WithDefault($"-{StatisticsSortFields.Date}");
    }
}
