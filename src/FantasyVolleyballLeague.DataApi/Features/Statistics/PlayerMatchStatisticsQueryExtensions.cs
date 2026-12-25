using System.Linq.Expressions;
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
            return statistics.WhereIfProvided(seasonId, id => x => x.Match.SeasonId == id);
        }

        public static IQueryable<PlayerMatchStatistics> WhereLeague(this IQueryable<PlayerMatchStatistics> statistics, Guid? leagueId)
        {
            return statistics.WhereIfProvided(leagueId, id => x => x.Match.LeagueId == id);
        }

        public static IQueryable<PlayerMatchStatistics> WhereRoster(this IQueryable<PlayerMatchStatistics> statistics, Guid? rosterId)
        {
            return statistics.WhereIfProvided(rosterId, id => x => x.RosterId == id);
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
            return statistics.SumBy(x => x.PlayerId);
        }

        /// <summary>
        /// Expects the lines of one player (<see cref="WherePlayer"/>): it does not keep players apart.
        /// </summary>
        public static IQueryable<PlayerStatisticsTotals> SumBySeason(this IQueryable<PlayerMatchStatistics> statistics)
        {
            return statistics.SumBy(x => x.Match.SeasonId);
        }

        private static IQueryable<PlayerStatisticsTotals> SumBy(
            this IQueryable<PlayerMatchStatistics> statistics,
            Expression<Func<PlayerMatchStatistics, Guid>> playerOrSeasonId)
        {
            return statistics
                .GroupBy(playerOrSeasonId)
                .Select(lines => new PlayerStatisticsTotals
                {
                    PlayerOrSeasonId = lines.Key,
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
            return statistics.WhereIfProvided(dateFrom?.ToStartOfUtcDay(), start => x => x.Match.Date >= start);
        }

        public static IQueryable<PlayerMatchStatistics> WhereDateTo(this IQueryable<PlayerMatchStatistics> statistics, DateOnly? dateTo)
        {
            return statistics.WhereIfProvided(dateTo?.ToStartOfNextUtcDay(), endExclusive => x => x.Match.Date < endExclusive);
        }
    }
}
