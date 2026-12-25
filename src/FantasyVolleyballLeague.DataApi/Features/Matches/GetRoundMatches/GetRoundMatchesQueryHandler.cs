using FantasyVolleyballLeague.DataApi.Common.API.Paging;
using FantasyVolleyballLeague.DataApi.Common.API.Sorting;
using FantasyVolleyballLeague.DataApi.Common.API.Summaries;
using FantasyVolleyballLeague.DataApi.Common.Handlers;
using FantasyVolleyballLeague.VolleyballData.Database;
using FantasyVolleyballLeague.VolleyballData.Domain;
using Microsoft.EntityFrameworkCore;

namespace FantasyVolleyballLeague.DataApi.Features.Matches.GetRoundMatches
{
    internal sealed class GetRoundMatchesQueryHandler : IQueryHandler<GetRoundMatchesQuery, Result<PagedResponse<MatchSummaryResponse>>>
    {
        private readonly IDbContext _dbContext;

        public GetRoundMatchesQueryHandler(IDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Result<PagedResponse<MatchSummaryResponse>>> HandleAsync(GetRoundMatchesQuery query, CancellationToken cancellationToken)
        {
            var roundExists = await _dbContext.Set<Round>()
                .AnyAsync(x => x.Id == query.RoundId, cancellationToken);

            if (!roundExists)
            {
                return NotFoundErrors.Round;
            }

            return await _dbContext.Set<Match>()
                .WhereRound(query.RoundId)
                .WhereStatus(query.Status)
                .WhereHasStatistics(query.HasStatistics)
                .ApplySort(query)
                .ProjectToSummary()
                .ToPagedResponseAsync(query.Offset, query.Limit, cancellationToken);
        }
    }
}
