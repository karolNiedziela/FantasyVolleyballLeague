using FantasyVolleyballLeague.DataApi.Common.Extensions;
using FantasyVolleyballLeague.VolleyballData.Domain;

namespace FantasyVolleyballLeague.DataApi.Features.Statistics
{
    internal static class PlayerMatchStatisticsQueryExtensions
    {
        public static IQueryable<PlayerMatchStatistics> WherePlayer(this IQueryable<PlayerMatchStatistics> statistics, Guid playerId)
        {
            return statistics.Where(x => x.PlayerId == playerId);
        }

        public static IQueryable<PlayerMatchStatistics> WhereSeason(this IQueryable<PlayerMatchStatistics> statistics, Guid? seasonId)
        {
            if (!seasonId.HasValue)
            {
                return statistics;
            }

            return statistics.Where(x => x.Match.SeasonId == seasonId.Value);
        }

        public static IQueryable<PlayerMatchStatistics> WhereLeague(this IQueryable<PlayerMatchStatistics> statistics, Guid? leagueId)
        {
            if (!leagueId.HasValue)
            {
                return statistics;
            }

            return statistics.Where(x => x.Match.LeagueId == leagueId.Value);
        }

        public static IQueryable<PlayerMatchStatistics> WhereDateFrom(this IQueryable<PlayerMatchStatistics> statistics, DateOnly? dateFrom)
        {
            if (!dateFrom.HasValue)
            {
                return statistics;
            }

            var start = dateFrom.Value.ToStartOfUtcDay();

            return statistics.Where(x => x.Match.Date >= start);
        }

        public static IQueryable<PlayerMatchStatistics> WhereDateTo(this IQueryable<PlayerMatchStatistics> statistics, DateOnly? dateTo)
        {
            if (!dateTo.HasValue)
            {
                return statistics;
            }

            var endExclusive = dateTo.Value.AddDays(1).ToStartOfUtcDay();

            return statistics.Where(x => x.Match.Date < endExclusive);
        }
    }
}
