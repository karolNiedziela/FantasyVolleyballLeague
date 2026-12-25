using FantasyVolleyballLeague.DataApi.Common.API.Summaries;
using FantasyVolleyballLeague.DataApi.Common.Extensions;
using FantasyVolleyballLeague.VolleyballData.Domain;

namespace FantasyVolleyballLeague.DataApi.Features.Rosters
{
    internal static class RosterQueryExtensions
    {
        public static IQueryable<Roster> WhereLeague(this IQueryable<Roster> rosters, Guid? leagueId)
        {
            return rosters.WhereIfProvided(leagueId, id => x => x.LeagueId == id);
        }

        public static IQueryable<Roster> WhereSeason(this IQueryable<Roster> rosters, Guid? seasonId)
        {
            return rosters.WhereIfProvided(seasonId, id => x => x.SeasonId == id);
        }

        public static IQueryable<RosterResponse> ProjectToResponse(this IQueryable<Roster> rosters)
        {
            return rosters.Select(x => new RosterResponse
            {
                Id = x.Id,
                Name = x.Name,
                LeagueId = x.LeagueId,
                Season = new SeasonSummaryResponse
                {
                    Id = x.Season.Id,
                    Name = x.Season.Name,
                    StartYear = x.Season.StartYear,
                    EndYear = x.Season.EndYear
                }
            });
        }
    }
}
