using FantasyVolleyballLeague.DataApi.Common.Extensions;
using FantasyVolleyballLeague.VolleyballData.Domain;
using FantasyVolleyballLeague.VolleyballData.Domain.Lookups;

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

        public static IQueryable<PlayerMatchStatistics> WhereRoster(this IQueryable<PlayerMatchStatistics> statistics, Guid? rosterId)
        {
            if (!rosterId.HasValue)
            {
                return statistics;
            }

            return statistics.Where(x => x.RosterId == rosterId.Value);
        }

        /// <summary>
        /// Keeps the players who have the position on any of <paramref name="rosterPlayers"/>. It selects players, not
        /// lines: a player who moved and has no position at one club keeps the matches of both clubs.
        /// </summary>
        public static IQueryable<PlayerMatchStatistics> WherePosition(
            this IQueryable<PlayerMatchStatistics> statistics,
            IQueryable<RosterPlayer> rosterPlayers,
            string? positionCode)
        {
            if (positionCode is null)
            {
                return statistics;
            }

            var positionId = PlayerPosition.FromCode(positionCode)?.Id ?? 0;

            return statistics.Where(x => rosterPlayers.Any(rosterPlayer =>
                rosterPlayer.PlayerId == x.PlayerId && rosterPlayer.PositionId == positionId));
        }

        public static IQueryable<PlayerStatisticsTotals> SumByPlayer(this IQueryable<PlayerMatchStatistics> statistics)
        {
            return statistics
                .GroupBy(x => x.PlayerId)
                .Select(lines => new PlayerStatisticsTotals
                {
                    PlayerId = lines.Key,
                    LinesWithStatistics = lines.Count(x => x.PointsTotal != null),
                    MatchesPlayed = lines.Count(x =>
                        x.PointsTotal > 0 || x.ServeTotal > 0 || x.ReceptionTotal > 0 || x.AttackTotal > 0 || x.Blocks > 0),
                    PointsTotal = lines.Sum(x => x.PointsTotal ?? 0),
                    ServeTotal = lines.Sum(x => x.ServeTotal ?? 0),
                    ServeErrors = lines.Sum(x => x.ServeErrors ?? 0),
                    Aces = lines.Sum(x => x.Aces ?? 0),
                    ReceptionTotal = lines.Sum(x => x.ReceptionTotal ?? 0),
                    ReceptionErrors = lines.Sum(x => x.ReceptionErrors ?? 0),
                    ReceptionPositiveCount = lines.Sum(x => x.ReceptionPositiveCount ?? 0),
                    ReceptionTotalWithPositiveCount = lines.Sum(x => x.ReceptionPositiveCount == null ? 0 : x.ReceptionTotal ?? 0),
                    ReceptionPerfectCount = lines.Sum(x => x.ReceptionPerfectCount ?? 0),
                    ReceptionTotalWithPerfectCount = lines.Sum(x => x.ReceptionPerfectCount == null ? 0 : x.ReceptionTotal ?? 0),
                    AttackTotal = lines.Sum(x => x.AttackTotal ?? 0),
                    AttackErrors = lines.Sum(x => x.AttackErrors ?? 0),
                    AttackBlocked = lines.Sum(x => x.AttackBlocked ?? 0),
                    AttackPoints = lines.Sum(x => x.AttackPoints ?? 0),
                    Blocks = lines.Sum(x => x.Blocks ?? 0)
                });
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
