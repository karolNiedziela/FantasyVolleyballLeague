using FantasyVolleyballLeague.DataApi.Common.API.Paging;
using FantasyVolleyballLeague.DataApi.Common.API.Sorting;
using FantasyVolleyballLeague.DataApi.Common.API.Summaries;
using FantasyVolleyballLeague.DataApi.Common.Handlers;
using FantasyVolleyballLeague.VolleyballData.Database;
using FantasyVolleyballLeague.VolleyballData.Domain;

namespace FantasyVolleyballLeague.DataApi.Features.Matches.GetMatches
{
    internal sealed class GetMatchesQueryHandler : IQueryHandler<GetMatchesQuery, PagedResponse<MatchSummaryResponse>>
    {
        private readonly IDbContext _dbContext;

        public GetMatchesQueryHandler(IDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<PagedResponse<MatchSummaryResponse>> HandleAsync(GetMatchesQuery query, CancellationToken cancellationToken)
        {
            return await _dbContext.Set<Match>()
                .WhereLeague(query.LeagueId)
                .WhereSeason(query.SeasonId)
                .WhereRound(query.RoundId)
                .WhereRoster(query.RosterId)
                .WhereStatus(query.Status)
                .WhereGender(query.Gender)
                .WhereDateFrom(query.DateFrom)
                .WhereDateTo(query.DateTo)
                .WhereHasStatistics(query.HasStatistics)
                .ApplySort(query)
                .ProjectToSummary()
                .ToPagedResponseAsync(query.Offset, query.Limit, cancellationToken);
        }
    }
}
