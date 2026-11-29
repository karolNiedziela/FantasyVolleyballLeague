using FantasyVolleyballLeague.DataApi.Common.API.Paging;
using FantasyVolleyballLeague.DataApi.Common.API.Sorting;
using FantasyVolleyballLeague.VolleyballData.Domain;
using Microsoft.AspNetCore.Mvc;

namespace FantasyVolleyballLeague.DataApi.Features.Matches.GetRoundMatches
{
    internal sealed record GetRoundMatchesQuery(
        Guid RoundId,
        [FromQuery(Name = MatchQueryParameters.Status)] string? Status = null,
        [FromQuery(Name = MatchQueryParameters.HasStatistics)] bool? HasStatistics = null,
        [FromQuery(Name = SortingQueryParameters.Sort)] string? Sort = null,
        [FromQuery(Name = PagingQueryParameters.Offset)] int Offset = PagingDefaults.DefaultOffset,
        [FromQuery(Name = PagingQueryParameters.Limit)] int Limit = PagingDefaults.DefaultLimit) : ISortableQuery<Match>, IPagedQuery
    {
        public static SortMap<Match> SortMap => MatchSortMaps.Default;
    }
}
