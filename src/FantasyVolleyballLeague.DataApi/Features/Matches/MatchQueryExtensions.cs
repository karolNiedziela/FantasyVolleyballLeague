using FantasyVolleyballLeague.DataApi.Common.Extensions;
using FantasyVolleyballLeague.VolleyballData.Domain;
using FantasyVolleyballLeague.VolleyballData.Domain.Lookups;

namespace FantasyVolleyballLeague.DataApi.Features.Matches
{
    internal static class MatchQueryExtensions
    {
        public static IQueryable<Match> WhereLeague(this IQueryable<Match> matches, Guid? leagueId)
        {
            if (!leagueId.HasValue)
            {
                return matches;
            }

            return matches.Where(x => x.LeagueId == leagueId.Value);
        }

        public static IQueryable<Match> WhereSeason(this IQueryable<Match> matches, Guid? seasonId)
        {
            if (!seasonId.HasValue)
            {
                return matches;
            }

            return matches.Where(x => x.SeasonId == seasonId.Value);
        }

        public static IQueryable<Match> WhereRound(this IQueryable<Match> matches, Guid? roundId)
        {
            if (!roundId.HasValue)
            {
                return matches;
            }

            return matches.Where(x => x.RoundId == roundId.Value);
        }

        public static IQueryable<Match> WhereRoster(this IQueryable<Match> matches, Guid? rosterId)
        {
            if (!rosterId.HasValue)
            {
                return matches;
            }

            return matches.Where(x => x.HomeRosterId == rosterId.Value || x.AwayRosterId == rosterId.Value);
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
            if (!dateFrom.HasValue)
            {
                return matches;
            }

            var start = dateFrom.Value.ToStartOfUtcDay();

            return matches.Where(x => x.Date >= start);
        }

        public static IQueryable<Match> WhereDateTo(this IQueryable<Match> matches, DateOnly? dateTo)
        {
            if (!dateTo.HasValue)
            {
                return matches;
            }

            var endExclusive = dateTo.Value.AddDays(1).ToStartOfUtcDay();

            return matches.Where(x => x.Date < endExclusive);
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
