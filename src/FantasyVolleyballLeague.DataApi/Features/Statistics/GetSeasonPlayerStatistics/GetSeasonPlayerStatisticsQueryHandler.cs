using FantasyVolleyballLeague.DataApi.Common.API.Paging;
using FantasyVolleyballLeague.DataApi.Common.API.Sorting;
using FantasyVolleyballLeague.DataApi.Common.API.Summaries;
using FantasyVolleyballLeague.DataApi.Common.Handlers;
using FantasyVolleyballLeague.VolleyballData.Database;
using FantasyVolleyballLeague.VolleyballData.Domain;
using Microsoft.EntityFrameworkCore;

namespace FantasyVolleyballLeague.DataApi.Features.Statistics.GetSeasonPlayerStatistics
{
    internal sealed class GetSeasonPlayerStatisticsQueryHandler : IQueryHandler<GetSeasonPlayerStatisticsQuery, Result<PagedResponse<SeasonPlayerStatisticsResponse>>>
    {
        private readonly IDbContext _dbContext;

        public GetSeasonPlayerStatisticsQueryHandler(IDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Result<PagedResponse<SeasonPlayerStatisticsResponse>>> HandleAsync(GetSeasonPlayerStatisticsQuery query, CancellationToken cancellationToken)
        {
            var seasonExists = await _dbContext.Set<Season>()
                .AnyAsync(x => x.Id == query.SeasonId, cancellationToken);

            if (!seasonExists)
            {
                return NotFoundErrors.Season;
            }

            var seasonRosterPlayers = _dbContext.Set<RosterPlayer>()
                .Where(x => x.Roster.SeasonId == query.SeasonId);
            var seasonLines = _dbContext.Set<PlayerMatchStatistics>()
                .WhereSeason(query.SeasonId)
                .WhereRoster(query.RosterId);

            var totals = seasonLines
                .WherePosition(seasonRosterPlayers, query.Position)
                .SumByPlayer();

            if (query.MinReceptions.HasValue)
            {
                totals = totals.Where(x => x.ReceptionTotal >= query.MinReceptions.Value);
            }

            var page = await totals
                .ApplySort(query)
                .ToPagedResponseAsync(query.Offset, query.Limit, cancellationToken);

            var playerIds = page.Items.Select(item => item.PlayerId).ToList();
            var players = await _dbContext.Set<Player>()
                .Where(x => playerIds.Contains(x.Id))
                .Select(x => new PlayerSummaryResponse { Id = x.Id, FullName = x.FullName })
                .ToDictionaryAsync(player => player.Id, cancellationToken);
            var rosters = await GetRostersAsync(seasonLines, playerIds, cancellationToken);

            var items = page.Items
                .Select(item => ToResponse(item, players[item.PlayerId], rosters[item.PlayerId].ToList()))
                .ToList();

            return new PagedResponse<SeasonPlayerStatisticsResponse>(items, page.Offset, page.Limit, page.TotalCount);
        }

        private static async Task<ILookup<Guid, RosterSummaryResponse>> GetRostersAsync(
            IQueryable<PlayerMatchStatistics> seasonLines,
            List<Guid> playerIds,
            CancellationToken cancellationToken)
        {
            var playerRosters = await seasonLines
                .Where(x => playerIds.Contains(x.PlayerId))
                .GroupBy(x => new { x.PlayerId, x.RosterId, x.Roster.Name })
                .Select(lines => new { lines.Key.PlayerId, lines.Key.RosterId, lines.Key.Name, FirstMatch = lines.Min(x => x.Match.Date) })
                .OrderBy(x => x.FirstMatch)
                .ThenBy(x => x.RosterId)
                .ToListAsync(cancellationToken);

            return playerRosters.ToLookup(
                x => x.PlayerId,
                x => new RosterSummaryResponse { Id = x.RosterId, Name = x.Name });
        }

        private static SeasonPlayerStatisticsResponse ToResponse(
            PlayerStatisticsTotals totals,
            PlayerSummaryResponse player,
            IReadOnlyList<RosterSummaryResponse> rosters)
        {
            if (totals.LinesWithStatistics == 0)
            {
                return new SeasonPlayerStatisticsResponse { Player = player, Rosters = rosters };
            }

            return new SeasonPlayerStatisticsResponse
            {
                Player = player,
                Rosters = rosters,
                MatchesPlayed = totals.MatchesPlayed,
                PointsTotal = totals.PointsTotal,
                PointsPerMatch = StatisticsRates.PerMatch(totals.PointsTotal, totals.MatchesPlayed),
                ServeTotal = totals.ServeTotal,
                ServeErrors = totals.ServeErrors,
                Aces = totals.Aces,
                ReceptionTotal = totals.ReceptionTotal,
                ReceptionErrors = totals.ReceptionErrors,
                ReceptionPositivePercent = StatisticsRates.Percent(totals.ReceptionPositiveCount, totals.ReceptionTotalWithPositiveCount),
                ReceptionPerfectPercent = StatisticsRates.Percent(totals.ReceptionPerfectCount, totals.ReceptionTotalWithPerfectCount),
                AttackTotal = totals.AttackTotal,
                AttackErrors = totals.AttackErrors,
                AttackBlocked = totals.AttackBlocked,
                AttackPoints = totals.AttackPoints,
                AttackSuccessPercent = StatisticsRates.Percent(totals.AttackPoints, totals.AttackTotal),
                AttackEfficiencyPercent = StatisticsRates.Percent(
                    totals.AttackPoints - totals.AttackErrors - totals.AttackBlocked,
                    totals.AttackTotal),
                Blocks = totals.Blocks
            };
        }
    }
}
