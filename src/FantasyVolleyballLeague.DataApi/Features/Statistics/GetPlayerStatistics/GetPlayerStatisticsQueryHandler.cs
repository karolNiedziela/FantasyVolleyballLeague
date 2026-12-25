using FantasyVolleyballLeague.DataApi.Common.API.Paging;
using FantasyVolleyballLeague.DataApi.Common.API.Sorting;
using FantasyVolleyballLeague.DataApi.Common.API.Summaries;
using FantasyVolleyballLeague.DataApi.Common.Handlers;
using FantasyVolleyballLeague.VolleyballData.Database;
using FantasyVolleyballLeague.VolleyballData.Domain;
using Microsoft.EntityFrameworkCore;

namespace FantasyVolleyballLeague.DataApi.Features.Statistics.GetPlayerStatistics
{
    internal sealed class GetPlayerStatisticsQueryHandler : IQueryHandler<GetPlayerStatisticsQuery, Result<PagedResponse<PlayerStatisticsResponse>>>
    {
        private readonly IDbContext _dbContext;

        public GetPlayerStatisticsQueryHandler(IDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Result<PagedResponse<PlayerStatisticsResponse>>> HandleAsync(GetPlayerStatisticsQuery query, CancellationToken cancellationToken)
        {
            var playerExists = await _dbContext.Set<Player>()
                .AnyAsync(x => x.Id == query.PlayerId, cancellationToken);

            if (!playerExists)
            {
                return NotFoundErrors.Player;
            }

            var page = await _dbContext.Set<PlayerMatchStatistics>()
                .WherePlayer(query.PlayerId)
                .WhereSeason(query.SeasonId)
                .WhereLeague(query.LeagueId)
                .WhereDateFrom(query.DateFrom)
                .WhereDateTo(query.DateTo)
                .ApplySort(query)
                .Select(x => new { Statistics = x, RosterName = x.Roster.Name })
                .ToPagedResponseAsync(query.Offset, query.Limit, cancellationToken);

            var matchIds = page.Items.Select(item => item.Statistics.MatchId).ToList();
            var matches = await _dbContext.Set<Match>()
                .Where(x => matchIds.Contains(x.Id))
                .ProjectToSummary()
                .ToDictionaryAsync(match => match.Id, cancellationToken);

            var items = page.Items
                .Select(item => ToResponse(item.Statistics, item.RosterName, matches[item.Statistics.MatchId]))
                .ToList();

            return new PagedResponse<PlayerStatisticsResponse>(items, page.Offset, page.Limit, page.TotalCount);
        }

        private static PlayerStatisticsResponse ToResponse(PlayerMatchStatistics statistics, string rosterName, MatchSummaryResponse match)
        {
            return new PlayerStatisticsResponse
            {
                Roster = new RosterSummaryResponse { Id = statistics.RosterId, Name = rosterName },
                Match = match,
                ShirtNumber = statistics.Number,
                PointsTotal = statistics.PointsTotal,
                ServeTotal = statistics.ServeTotal,
                ServeErrors = statistics.ServeErrors,
                Aces = statistics.Aces,
                ReceptionTotal = statistics.ReceptionTotal,
                ReceptionErrors = statistics.ReceptionErrors,
                ReceptionPositivePercent = statistics.ReceptionPositivePercent,
                ReceptionPerfectPercent = statistics.ReceptionPerfectPercent,
                AttackTotal = statistics.AttackTotal,
                AttackErrors = statistics.AttackErrors,
                AttackBlocked = statistics.AttackBlocked,
                AttackPoints = statistics.AttackPoints,
                AttackSuccessPercent = statistics.AttackSuccessPercent,
                Blocks = statistics.Blocks
            };
        }
    }
}
