using FantasyVolleyballLeague.DataApi.Common.API.Summaries;
using FantasyVolleyballLeague.DataApi.Common.Handlers;
using FantasyVolleyballLeague.VolleyballData.Database;
using FantasyVolleyballLeague.VolleyballData.Domain;
using Microsoft.EntityFrameworkCore;

namespace FantasyVolleyballLeague.DataApi.Features.Statistics.GetPlayerSeasonStatistics
{
    internal sealed class GetPlayerSeasonStatisticsQueryHandler : IQueryHandler<GetPlayerSeasonStatisticsQuery, Result<PlayerSeasonStatisticsResponse>>
    {
        private readonly IDbContext _dbContext;

        public GetPlayerSeasonStatisticsQueryHandler(IDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Result<PlayerSeasonStatisticsResponse>> HandleAsync(GetPlayerSeasonStatisticsQuery query, CancellationToken cancellationToken)
        {
            var playerExists = await _dbContext.Set<Player>()
                .AnyAsync(x => x.Id == query.PlayerId, cancellationToken);

            if (!playerExists)
            {
                return NotFoundErrors.Player;
            }

            var playerLines = _dbContext.Set<PlayerMatchStatistics>()
                .WherePlayer(query.PlayerId);

            var careerTotals = await playerLines
                .SumByPlayer()
                .SingleOrDefaultAsync(cancellationToken);

            return new PlayerSeasonStatisticsResponse
            {
                Seasons = await GetSeasonsAsync(playerLines, cancellationToken),
                Career = careerTotals is null || careerTotals.LinesWithStatistics == 0
                    ? null
                    : new CareerStatisticsResponse(careerTotals)
            };
        }

        private async Task<List<SeasonStatisticsResponse>> GetSeasonsAsync(
            IQueryable<PlayerMatchStatistics> playerLines,
            CancellationToken cancellationToken)
        {
            var seasonTotals = await playerLines
                .SumBySeason()
                .ToDictionaryAsync(totals => totals.PlayerOrSeasonId, cancellationToken);

            var seasonRosters = await playerLines
                .GroupBy(x => new { x.Match.SeasonId, x.RosterId, x.Roster.Name })
                .Select(lines => new
                {
                    lines.Key.SeasonId,
                    lines.Key.RosterId,
                    lines.Key.Name,
                    FirstMatch = lines.Min(x => x.Match.Date),
                    LastMatch = lines.Max(x => x.Match.Date)
                })
                .OrderBy(x => x.FirstMatch)
                .ThenBy(x => x.RosterId)
                .ToListAsync(cancellationToken);
            var rostersBySeason = seasonRosters.ToLookup(x => x.SeasonId);

            var seasonIds = seasonTotals.Keys.ToList();
            var seasons = await _dbContext.Set<Season>()
                .Where(x => seasonIds.Contains(x.Id))
                .Select(x => new
                {
                    x.LeagueName,
                    Season = new SeasonSummaryResponse
                    {
                        Id = x.Id,
                        Name = x.Name,
                        StartYear = x.StartYear,
                        EndYear = x.EndYear
                    },
                    League = new LeagueSummaryResponse
                    {
                        Id = x.League.Id,
                        Name = x.League.Name,
                        DivisionNumber = x.League.DivisionNumber,
                        Country = x.League.Country.Code,
                        Gender = x.League.Gender.Code
                    }
                })
                .ToListAsync(cancellationToken);

            // Two leagues in one year: the one the player played in last comes first.
            return seasons
                .OrderByDescending(x => x.Season.StartYear)
                .ThenByDescending(x => rostersBySeason[x.Season.Id].Max(roster => roster.LastMatch))
                .ThenBy(x => x.Season.Id)
                .Select(x => new SeasonStatisticsResponse(seasonTotals[x.Season.Id])
                {
                    Season = x.Season,
                    League = x.League,
                    LeagueName = x.LeagueName,
                    Rosters = rostersBySeason[x.Season.Id]
                        .Select(roster => new RosterSummaryResponse { Id = roster.RosterId, Name = roster.Name })
                        .ToList()
                })
                .ToList();
        }
    }
}
