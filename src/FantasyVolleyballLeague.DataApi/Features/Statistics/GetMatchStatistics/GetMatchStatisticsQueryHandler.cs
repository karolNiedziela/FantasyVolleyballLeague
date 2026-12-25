using FantasyVolleyballLeague.DataApi.Common.API.Summaries;
using FantasyVolleyballLeague.DataApi.Common.Handlers;
using FantasyVolleyballLeague.VolleyballData.Database;
using FantasyVolleyballLeague.VolleyballData.Domain;
using Microsoft.EntityFrameworkCore;

namespace FantasyVolleyballLeague.DataApi.Features.Statistics.GetMatchStatistics
{
    internal sealed class GetMatchStatisticsQueryHandler : IQueryHandler<GetMatchStatisticsQuery, Result<GetMatchStatisticsResponse>>
    {
        private readonly IDbContext _dbContext;

        public GetMatchStatisticsQueryHandler(IDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Result<GetMatchStatisticsResponse>> HandleAsync(GetMatchStatisticsQuery query, CancellationToken cancellationToken)
        {
            var match = await _dbContext.Set<Match>()
                .Where(x => x.Id == query.MatchId)
                .Select(x => new
                {
                    StatisticsLevel = x.StatisticsLevel.Code,
                    HomeRoster = new RosterSummaryResponse { Id = x.HomeRoster.Id, Name = x.HomeRoster.Name },
                    AwayRoster = new RosterSummaryResponse { Id = x.AwayRoster.Id, Name = x.AwayRoster.Name }
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (match is null)
            {
                return NotFoundErrors.Match;
            }

            var lines = await _dbContext.Set<PlayerMatchStatistics>()
                .Where(x => x.MatchId == query.MatchId)
                .OrderBy(x => x.Number == null)
                .ThenBy(x => x.Number)
                .ThenBy(x => x.Player.FullName)
                .ThenBy(x => x.Id)
                .Select(x => new
                {
                    x.RosterId,
                    Line = new MatchPlayerStatisticsResponse
                    {
                        Player = new PlayerSummaryResponse { Id = x.Player.Id, FullName = x.Player.FullName },
                        ShirtNumber = x.Number,
                        PointsTotal = x.PointsTotal,
                        ServeTotal = x.ServeTotal,
                        ServeErrors = x.ServeErrors,
                        Aces = x.Aces,
                        ReceptionTotal = x.ReceptionTotal,
                        ReceptionErrors = x.ReceptionErrors,
                        ReceptionPositivePercent = x.ReceptionPositivePercent,
                        ReceptionPerfectPercent = x.ReceptionPerfectPercent,
                        AttackTotal = x.AttackTotal,
                        AttackErrors = x.AttackErrors,
                        AttackBlocked = x.AttackBlocked,
                        AttackPoints = x.AttackPoints,
                        AttackSuccessPercent = x.AttackSuccessPercent,
                        Blocks = x.Blocks
                    }
                })
                .ToListAsync(cancellationToken);

            return new GetMatchStatisticsResponse
            {
                MatchId = query.MatchId,
                StatisticsLevel = match.StatisticsLevel,
                HomeRoster = new RosterStatisticsResponse
                {
                    Id = match.HomeRoster.Id,
                    Name = match.HomeRoster.Name,
                    Players = lines.Where(line => line.RosterId == match.HomeRoster.Id).Select(line => line.Line).ToList()
                },
                AwayRoster = new RosterStatisticsResponse
                {
                    Id = match.AwayRoster.Id,
                    Name = match.AwayRoster.Name,
                    Players = lines.Where(line => line.RosterId == match.AwayRoster.Id).Select(line => line.Line).ToList()
                }
            };
        }
    }
}
