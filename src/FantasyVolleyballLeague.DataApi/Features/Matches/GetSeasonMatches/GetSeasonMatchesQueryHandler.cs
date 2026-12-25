using FantasyVolleyballLeague.DataApi.Common.API.Paging;
using FantasyVolleyballLeague.DataApi.Common.API.Sorting;
using FantasyVolleyballLeague.DataApi.Common.API.Summaries;
using FantasyVolleyballLeague.DataApi.Common.Handlers;
using FantasyVolleyballLeague.VolleyballData.Database;
using FantasyVolleyballLeague.VolleyballData.Domain;
using Microsoft.EntityFrameworkCore;

namespace FantasyVolleyballLeague.DataApi.Features.Matches.GetSeasonMatches
{
    internal sealed class GetSeasonMatchesQueryHandler : IQueryHandler<GetSeasonMatchesQuery, Result<PagedResponse<MatchSummaryResponse>>>
    {
        private readonly IDbContext _dbContext;

        public GetSeasonMatchesQueryHandler(IDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Result<PagedResponse<MatchSummaryResponse>>> HandleAsync(GetSeasonMatchesQuery query, CancellationToken cancellationToken)
        {
            var seasonExists = await _dbContext.Set<Season>()
                .AnyAsync(x => x.Id == query.SeasonId, cancellationToken);

            if (!seasonExists)
            {
                return NotFoundErrors.Season;
            }

            return await _dbContext.Set<Match>()
                .WhereSeason(query.SeasonId)
                .WhereRound(query.RoundId)
                .WhereRoster(query.RosterId)
                .WhereStatus(query.Status)
                .WhereDateFrom(query.DateFrom)
                .WhereDateTo(query.DateTo)
                .WhereHasStatistics(query.HasStatistics)
                .ApplySort(query)
                .ProjectToSummary()
                .ToPagedResponseAsync(query.Offset, query.Limit, cancellationToken);
        }
    }
}
