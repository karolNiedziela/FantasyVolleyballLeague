using FantasyVolleyballLeague.DataApi.Common.API.DateRange;
using FantasyVolleyballLeague.DataApi.Common.API.Paging;
using FantasyVolleyballLeague.DataApi.Common.API.Sorting;
using FantasyVolleyballLeague.VolleyballData.Domain;
using Microsoft.AspNetCore.Mvc;

namespace FantasyVolleyballLeague.DataApi.Features.Matches.GetMatches
{
    internal sealed record GetMatchesQuery(
        [FromQuery(Name = MatchQueryParameters.LeagueId)] Guid? LeagueId = null,
        [FromQuery(Name = MatchQueryParameters.SeasonId)] Guid? SeasonId = null,
        [FromQuery(Name = MatchQueryParameters.RoundId)] Guid? RoundId = null,
        [FromQuery(Name = MatchQueryParameters.RosterId)] Guid? RosterId = null,
        [FromQuery(Name = MatchQueryParameters.Status)] string? Status = null,
        [FromQuery(Name = MatchQueryParameters.Gender)] string? Gender = null,
        [FromQuery(Name = DateRangeQueryParameters.DateFrom)] DateOnly? DateFrom = null,
        [FromQuery(Name = DateRangeQueryParameters.DateTo)] DateOnly? DateTo = null,
        [FromQuery(Name = MatchQueryParameters.HasStatistics)] bool? HasStatistics = null,
        [FromQuery(Name = SortingQueryParameters.Sort)] string? Sort = null,
        [FromQuery(Name = PagingQueryParameters.Offset)] int Offset = PagingDefaults.DefaultOffset,
        [FromQuery(Name = PagingQueryParameters.Limit)] int Limit = PagingDefaults.DefaultLimit) : ISortableQuery<Match>, IPagedQuery
    {
        public static SortMap<Match> SortMap => MatchSortMaps.Default;
    }
}
