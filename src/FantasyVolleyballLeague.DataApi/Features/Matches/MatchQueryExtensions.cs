using FantasyVolleyballLeague.DataApi.Common.Extensions;
using FantasyVolleyballLeague.VolleyballData.Domain;
using FantasyVolleyballLeague.VolleyballData.Domain.Lookups;

namespace FantasyVolleyballLeague.DataApi.Features.Matches
{
    internal static class MatchQueryExtensions
    {
        public static IQueryable<Match> WhereLeague(this IQueryable<Match> matches, Guid? leagueId)
        {
            return matches.WhereIfProvided(leagueId, id => x => x.LeagueId == id);
        }

        public static IQueryable<Match> WhereSeason(this IQueryable<Match> matches, Guid? seasonId)
        {
            return matches.WhereIfProvided(seasonId, id => x => x.SeasonId == id);
        }

        public static IQueryable<Match> WhereRound(this IQueryable<Match> matches, Guid? roundId)
        {
            return matches.WhereIfProvided(roundId, id => x => x.RoundId == id);
        }

        public static IQueryable<Match> WhereRoster(this IQueryable<Match> matches, Guid? rosterId)
        {
            return matches.WhereIfProvided(rosterId, id => x => x.HomeRosterId == id || x.AwayRosterId == id);
        }

        public static IQueryable<Match> WhereStatus(this IQueryable<Match> matches, string? statusCode)
        {
            if (statusCode is null)
            {
                return matches;
            }

            var statusId = MatchStatus.FromCode(statusCode)?.Id;

            return matches.Where(x => x.StatusId == statusId);
        }

        public static IQueryable<Match> WhereGender(this IQueryable<Match> matches, string? genderCode)
        {
            if (genderCode is null)
            {
                return matches;
            }

            var genderId = LeagueGender.FromCode(genderCode)?.Id;

            return matches.Where(x => x.League.GenderId == genderId);
        }

        public static IQueryable<Match> WhereDateFrom(this IQueryable<Match> matches, DateOnly? dateFrom)
        {
            return matches.WhereIfProvided(dateFrom?.ToStartOfUtcDay(), start => x => x.Date >= start);
        }

        public static IQueryable<Match> WhereDateTo(this IQueryable<Match> matches, DateOnly? dateTo)
        {
            return matches.WhereIfProvided(dateTo?.ToStartOfNextUtcDay(), endExclusive => x => x.Date < endExclusive);
        }

        /// <summary>
        /// <c>true</c> keeps the matches with a statistics level other than none, <c>false</c> the ones with none.
        /// </summary>
        public static IQueryable<Match> WhereHasStatistics(this IQueryable<Match> matches, bool? hasStatistics)
        {
            if (!hasStatistics.HasValue)
            {
                return matches;
            }

            var none = StatisticsLevel.None.Id;

            return hasStatistics.Value
                ? matches.Where(x => x.StatisticsLevelId != none)
                : matches.Where(x => x.StatisticsLevelId == none);
        }
    }
}
