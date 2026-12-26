using FantasyVolleyballLeague.DataApi.Common.API.Summaries;
using FantasyVolleyballLeague.DataApi.Common.Handlers;
using FantasyVolleyballLeague.VolleyballData.Database;
using FantasyVolleyballLeague.VolleyballData.Domain;
using Microsoft.EntityFrameworkCore;

namespace FantasyVolleyballLeague.DataApi.Features.Matches.GetMatchById
{
    internal sealed class GetMatchByIdQueryHandler : IQueryHandler<GetMatchByIdQuery, Result<GetMatchByIdResponse>>
    {
        private readonly IDbContext _dbContext;

        public GetMatchByIdQueryHandler(IDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Result<GetMatchByIdResponse>> HandleAsync(GetMatchByIdQuery query, CancellationToken cancellationToken)
        {
            var match = await _dbContext.Set<Match>()
                .Where(x => x.Id == query.Id)
                .Select(x => new GetMatchByIdResponse
                {
                    Id = x.Id,
                    ExternalId = x.ExternalId,
                    Date = x.Date,
                    IsTimeConfirmed = x.IsTimeConfirmed,
                    MatchNumber = x.MatchNumber,
                    Status = x.Status.Code,
                    StatisticsLevel = x.StatisticsLevel.Code,
                    Attendance = x.Attendance,
                    League = new LeagueSummaryResponse
                    {
                        Id = x.League.Id,
                        Name = x.League.Name,
                        DivisionNumber = x.League.DivisionNumber,
                        Country = x.League.Country.Code,
                        Gender = x.League.Gender.Code
                    },
                    Season = new SeasonSummaryResponse
                    {
                        Id = x.Season.Id,
                        Name = x.Season.Name,
                        StartYear = x.Season.StartYear,
                        EndYear = x.Season.EndYear
                    },
                    Round = new RoundSummaryResponse
                    {
                        Id = x.Round.Id,
                        Name = x.Round.Name,
                        Order = x.Round.Order,
                        Stage = x.Round.Stage == string.Empty
                            ? null
                            : new StageSummaryResponse { Name = x.Round.Stage, Order = x.Round.StageOrder },
                        Phase = new PhaseSummaryResponse
                        {
                            Id = x.Round.Phase.Id,
                            Name = x.Round.Phase.Name,
                            Type = x.Round.Phase.PhaseType.Code,
                            Order = x.Round.Phase.Order
                        }
                    },
                    HomeRoster = new RosterSummaryResponse { Id = x.HomeRoster.Id, Name = x.HomeRoster.Name },
                    AwayRoster = new RosterSummaryResponse { Id = x.AwayRoster.Id, Name = x.AwayRoster.Name },
                    HomeSetsWon = x.HomeSetsWon,
                    AwaySetsWon = x.AwaySetsWon,
                    Sets = x.Sets
                        .OrderBy(set => set.SetNumber)
                        .Select(set => new SetScoreResponse { HomePoints = set.HomeScore, AwayPoints = set.AwayScore })
                        .ToList(),
                    Venue = new VenueResponse { Name = x.Venue.Name, City = x.Venue.City },
                    Officials = new OfficialsResponse
                    {
                        FirstReferee = x.Officials.FirstReferee,
                        SecondReferee = x.Officials.SecondReferee,
                        Commissioner = x.Officials.Commissioner
                    },
                    Mvp = x.Mvp == null ? null : new PlayerSummaryResponse { Id = x.Mvp.Id, FullName = x.Mvp.FullName },
                    Awards = x.Awards
                        .OrderBy(matchAward => matchAward.AwardId)
                        .ThenBy(matchAward => matchAward.Player.FullName)
                        .ThenBy(matchAward => matchAward.Id)
                        .Select(matchAward => new MatchAwardResponse
                        {
                            Award = matchAward.Award.Code,
                            Player = new PlayerSummaryResponse { Id = matchAward.Player.Id, FullName = matchAward.Player.FullName },
                            Serve = matchAward.Serve == null ? null : new AwardedServeResponse { SpeedKmh = matchAward.Serve.SpeedKmh }
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (match is null)
            {
                return NotFoundErrors.Match;
            }

            return match;
        }
    }
}
