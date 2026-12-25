using FantasyVolleyballLeague.VolleyballData.Domain.Lookups;

namespace FantasyVolleyballLeague.VolleyballData.Domain
{
    internal sealed class Match : Entity
    {
        private readonly List<SetScore> _sets = [];
        private readonly List<PlayerMatchStatistics> _playerStatistics = [];
        private readonly List<MatchAward> _awards = [];

        public int? ExternalId { get; private set; }

        /// <summary>
        /// UTC. For scheduled matches the time may not be confirmed yet (see <see cref="IsTimeConfirmed"/>).
        /// </summary>
        public DateTimeOffset? Date { get; private set; }

        public bool IsTimeConfirmed { get; private set; }

        public int StatusId { get; private set; }

        public MatchStatus Status { get; private set; } = default!;

        public int StatisticsLevelId { get; private set; }

        public StatisticsLevel StatisticsLevel { get; private set; } = default!;

        public string? MatchNumber { get; private set; }

        public int? HomeSetsWon { get; private set; }

        public int? AwaySetsWon { get; private set; }

        public int? Attendance { get; private set; }

        public Venue Venue { get; private set; } = new(null, null);

        public MatchOfficials Officials { get; private set; } = new(null, null, null);

        /// <summary>
        /// Scrape time of the raw file this match was imported from; newer files update the match.
        /// </summary>
        public DateTimeOffset SourceScrapedAt { get; private set; }

        public Guid LeagueId { get; private set; }

        public League League { get; private set; } = default!;

        public Guid SeasonId { get; private set; }

        public Season Season { get; private set; } = default!;

        public Guid? MvpId { get; private set; }

        public Player? Mvp { get; private set; } = default!;

        public Guid HomeRosterId { get; private set; }

        public Roster HomeRoster { get; private set; } = default!;

        public Guid AwayRosterId { get; private set; }

        public Roster AwayRoster { get; private set; } = default!;

        public Guid RoundId { get; private set; }

        public Round Round { get; private set; } = default!;

        public IReadOnlyCollection<SetScore> Sets => _sets.AsReadOnly();

        public IReadOnlyCollection<PlayerMatchStatistics> PlayerStatistics => _playerStatistics.AsReadOnly();

        /// <summary>
        /// The awards won in this match. The MVP is not one of them (see <see cref="Mvp"/>).
        /// </summary>
        public IReadOnlyCollection<MatchAward> Awards => _awards.AsReadOnly();

        private Match() { }

        public Match(
            int? externalId,
            Guid leagueId,
            Guid seasonId,
            Guid roundId,
            Guid homeRosterId,
            Guid awayRosterId,
            DateTimeOffset? date,
            bool isTimeConfirmed)
        {
            ExternalId = externalId;
            LeagueId = leagueId;
            StatusId = MatchStatus.Scheduled.Id;
            StatisticsLevelId = StatisticsLevel.None.Id;
            Reschedule(seasonId, roundId, homeRosterId, awayRosterId, date, isTimeConfirmed);
        }

        public void Reschedule(Guid seasonId, Guid roundId, Guid homeRosterId, Guid awayRosterId, DateTimeOffset? date, bool isTimeConfirmed)
        {
            SeasonId = seasonId;
            RoundId = roundId;
            HomeRosterId = homeRosterId;
            AwayRosterId = awayRosterId;
            Date = date;
            IsTimeConfirmed = isTimeConfirmed;
        }

        public void UpdateDetails(int statusId, string? matchNumber, int? attendance, Venue venue, MatchOfficials officials)
        {
            StatusId = statusId;
            MatchNumber = matchNumber;
            Attendance = attendance;
            Venue = venue;
            Officials = officials;
        }

        public void ReplaceSets(IEnumerable<(int HomeScore, int AwayScore)> sets)
        {
            _sets.Clear();

            var setNumber = 1;
            foreach (var (homeScore, awayScore) in sets)
            {
                _sets.Add(new SetScore(setNumber++, homeScore, awayScore, Id));
            }

            HomeSetsWon = _sets.Count == 0 ? null : _sets.Count(set => set.HomeScore > set.AwayScore);
            AwaySetsWon = _sets.Count == 0 ? null : _sets.Count(set => set.AwayScore > set.HomeScore);
        }

        public void ReplacePlayerStatistics(int statisticsLevelId, IEnumerable<PlayerMatchStatistics> playerStatistics)
        {
            StatisticsLevelId = statisticsLevelId;
            _playerStatistics.Clear();
            _playerStatistics.AddRange(playerStatistics);
        }

        public void AssignMvp(Guid? playerId)
        {
            MvpId = playerId;
        }

        /// <summary>
        /// Replaces the winners of one award given for a serve; the other awards of the match stay. Players who tie
        /// all win it.
        /// </summary>
        public void ReplaceServeAward(int awardId, IEnumerable<(Guid PlayerId, int SpeedKmh)> winners)
        {
            _awards.RemoveAll(award => award.AwardId == awardId);

            foreach (var (playerId, speedKmh) in winners)
            {
                var award = new MatchAward(Id, awardId, playerId);
                award.AssignServe(speedKmh);
                _awards.Add(award);
            }
        }

        public void MarkSynced(DateTimeOffset scrapedAt)
        {
            SourceScrapedAt = scrapedAt;
        }
    }
}
