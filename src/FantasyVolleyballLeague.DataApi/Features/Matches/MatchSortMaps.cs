using FantasyVolleyballLeague.DataApi.Common.API.Sorting;
using FantasyVolleyballLeague.VolleyballData.Domain;

namespace FantasyVolleyballLeague.DataApi.Features.Matches
{
    internal static class MatchSortMaps
    {
        public static SortMap<Match> Default => new SortMap<Match>(x => x.Id)
            .Add(MatchSortFields.Date, x => x.Date)
            .Add(MatchSortFields.MatchNumber, x => x.MatchNumber)
            .WithDefault(MatchSortFields.Date);
    }
}
