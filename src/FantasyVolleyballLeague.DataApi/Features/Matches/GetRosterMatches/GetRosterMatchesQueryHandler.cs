using FantasyVolleyballLeague.DataApi.Common.API.Paging;
using FantasyVolleyballLeague.DataApi.Common.API.Sorting;
using FantasyVolleyballLeague.DataApi.Common.API.Summaries;
using FantasyVolleyballLeague.DataApi.Common.Handlers;
using FantasyVolleyballLeague.VolleyballData.Database;
using FantasyVolleyballLeague.VolleyballData.Domain;
using Microsoft.EntityFrameworkCore;

namespace FantasyVolleyballLeague.DataApi.Features.Matches.GetRosterMatches
{
    internal sealed class GetRosterMatchesQueryHandler : IQueryHandler<GetRosterMatchesQuery, Result<PagedResponse<MatchSummaryResponse>>>
    {
        private readonly IDbContext _dbContext;

        public GetRosterMatchesQueryHandler(IDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Result<PagedResponse<MatchSummaryResponse>>> HandleAsync(GetRosterMatchesQuery query, CancellationToken cancellationToken)
        {
            var rosterExists = await _dbContext.Set<Roster>()
                .AnyAsync(x => x.Id == query.RosterId, cancellationToken);

            if (!rosterExists)
            {
                return NotFoundErrors.Roster;
            }

            return await _dbContext.Set<Match>()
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
