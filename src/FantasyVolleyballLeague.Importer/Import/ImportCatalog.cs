using FantasyVolleyballLeague.Importer.Records;
using FantasyVolleyballLeague.Shared.Text;
using FantasyVolleyballLeague.VolleyballData.Database;
using FantasyVolleyballLeague.VolleyballData.Domain;
using FantasyVolleyballLeague.VolleyballData.Domain.Lookups;
using Microsoft.EntityFrameworkCore;

namespace FantasyVolleyballLeague.Importer.Import
{
    /// <summary>
    /// Identifier cache with resolve-or-create logic shared by the import steps. It only keeps ids,
    /// so the change tracker can be cleared between batches. New entities are added to the context and
    /// persisted by the caller's <c>SaveChangesAsync</c>.
    /// </summary>
    internal sealed class ImportCatalog
    {
        private readonly FantasyVolleyballLeagueDbContext _dbContext;

        private Dictionary<(Guid LeagueId, int StartYear), Guid> _seasons = [];
        private Dictionary<(Guid SeasonId, string Name), Guid> _phases = [];
        private Dictionary<(Guid PhaseId, string Stage, string Name), Guid> _rounds = [];
        private Dictionary<(Guid SeasonId, int ExternalId), Guid> _rostersByExternalId = [];
        private Dictionary<(Guid SeasonId, string Name), Guid> _rostersByName = [];
        private Dictionary<(Guid LeagueId, int ExternalId), Guid> _clubsByExternalId = [];
        private Dictionary<(Guid LeagueId, string NormalizedName), Guid> _clubsByName = [];
        private Dictionary<Guid, int> _leagueGenders = [];
        private Dictionary<Guid, string> _leagueNames = [];
        private Dictionary<(int GenderId, int ExternalId), Guid> _playersByExternalId = [];
        private Dictionary<(int GenderId, string NameKey), Guid> _unresolvedPlayersByNameKey = [];
        private Dictionary<Guid, List<RosterMember>> _rosterMembers = [];
        private HashSet<(Guid RosterId, Guid PlayerId)> _rosterEntries = [];
        private Dictionary<Guid, (Guid LeagueId, int StartYear)> _seasonInfo = [];
        private Dictionary<Guid, Guid> _rosterSeasons = [];
        private Dictionary<string, Guid> _staffMembersByNormalizedName = [];
        private SeasonNameIndex _seasonNames = new();

        public ImportCatalog(FantasyVolleyballLeagueDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task LoadAsync(CancellationToken cancellationToken)
        {
            _seasons = await _dbContext.Set<Season>().AsNoTracking()
                .ToDictionaryAsync(s => (s.LeagueId, s.StartYear), s => s.Id, cancellationToken);
            _seasonInfo = _seasons.ToDictionary(s => s.Value, s => (s.Key.LeagueId, s.Key.StartYear));

            _phases = await _dbContext.Set<Phase>().AsNoTracking()
                .ToDictionaryAsync(p => (p.SeasonId, p.Name), p => p.Id, cancellationToken);

            _rounds = await _dbContext.Set<Round>().AsNoTracking()
                .ToDictionaryAsync(r => (r.PhaseId, r.Stage, r.Name), r => r.Id, cancellationToken);

            var rosters = await _dbContext.Set<Roster>().AsNoTracking()
                .Select(t => new { t.Id, t.LeagueId, t.SeasonId, t.ClubId, t.Name, t.NormalizedName, t.ExternalId })
                .ToListAsync(cancellationToken);
            var staleRosterIds = rosters
                .Where(t => t.NormalizedName != NameNormalizer.Normalize(t.Name))
                .Select(t => t.Id)
                .ToList();
            _rostersByExternalId = rosters
                .Where(t => t.ExternalId is not null)
                .ToDictionary(t => (t.SeasonId, t.ExternalId!.Value), t => t.Id);
            _rostersByName = rosters.ToDictionary(t => (t.SeasonId, t.Name), t => t.Id);
            _rosterSeasons = rosters.ToDictionary(t => t.Id, t => t.SeasonId);
            _clubsByExternalId = [];
            _clubsByName = [];
            foreach (var roster in rosters)
            {
                if (roster.ExternalId is not null)
                {
                    _clubsByExternalId.TryAdd((roster.LeagueId, roster.ExternalId.Value), roster.ClubId);
                }
                else
                {
                    _clubsByName.TryAdd((roster.LeagueId, NameNormalizer.Normalize(roster.Name)), roster.ClubId);
                }
            }

            var leagues = await _dbContext.Set<League>().AsNoTracking()
                .Select(l => new { l.Id, l.GenderId, l.Name })
                .ToListAsync(cancellationToken);
            _leagueGenders = leagues.ToDictionary(l => l.Id, l => l.GenderId);
            _leagueNames = leagues.ToDictionary(l => l.Id, l => l.Name);

            var players = await _dbContext.Set<Player>().AsNoTracking()
                .Select(p => new { p.Id, p.GenderId, p.ExternalId, p.FullName, p.NormalizedName })
                .ToListAsync(cancellationToken);
            var stalePlayerIds = players
                .Where(p => p.NormalizedName != NameNormalizer.Normalize(p.FullName))
                .Select(p => p.Id)
                .ToList();
            _playersByExternalId = players
                .Where(p => p.ExternalId is not null)
                .ToDictionary(p => (p.GenderId, p.ExternalId!.Value), p => p.Id);
            _unresolvedPlayersByNameKey = players
                .Where(p => p.ExternalId is null)
                .GroupBy(p => (p.GenderId, NameKey: PlayerNameKey.Create(p.FullName)))
                .ToDictionary(g => g.Key, g => g.First().Id);
            var playerNames = players.ToDictionary(p => p.Id, p => p.FullName);

            var rosterEntries = await _dbContext.Set<RosterPlayer>().AsNoTracking()
                .Select(rosterEntry => new { rosterEntry.RosterId, rosterEntry.PlayerId, rosterEntry.ShirtNumber, rosterEntry.MemberFrom, rosterEntry.MemberTo })
                .ToListAsync(cancellationToken);
            _rosterEntries = [.. rosterEntries.Select(rosterEntry => (rosterEntry.RosterId, rosterEntry.PlayerId))];
            _seasonNames = new SeasonNameIndex();
            _rosterMembers = [];
            foreach (var rosterEntry in rosterEntries)
            {
                AddRosterMember(
                    rosterEntry.RosterId,
                    new RosterMember(
                        rosterEntry.PlayerId,
                        rosterEntry.ShirtNumber,
                        PlayerNameKey.Create(playerNames[rosterEntry.PlayerId]),
                        rosterEntry.MemberFrom,
                        rosterEntry.MemberTo));
            }

            _staffMembersByNormalizedName = await _dbContext.Set<StaffMember>().AsNoTracking()
                .ToDictionaryAsync(s => s.NormalizedName, s => s.Id, cancellationToken);

            await RefreshSearchNamesAsync(staleRosterIds, stalePlayerIds, cancellationToken);
        }

        /// <summary>
        /// Brings <c>NormalizedName</c> up to date for rows where it differs from the current normalization of the name:
        /// rows stored before the column existed, and every row after the rules change. It runs for every row the
        /// catalog loads, so a row is repaired even when no file of the import touches it (for example a player that
        /// only appears in matches that are skipped).
        /// </summary>
        private async Task RefreshSearchNamesAsync(List<Guid> rosterIds, List<Guid> playerIds, CancellationToken cancellationToken)
        {
            if (rosterIds.Count == 0 && playerIds.Count == 0)
            {
                return;
            }

            var rosters = await _dbContext.Set<Roster>()
                .Where(r => rosterIds.Contains(r.Id))
                .ToListAsync(cancellationToken);
            foreach (var roster in rosters)
            {
                roster.RefreshNormalizedName();
            }

            var players = await _dbContext.Set<Player>()
                .Where(p => playerIds.Contains(p.Id))
                .ToListAsync(cancellationToken);
            foreach (var player in players)
            {
                player.RefreshNormalizedName();
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            _dbContext.ChangeTracker.Clear();
            Console.WriteLine($"  Search names refreshed: {rosters.Count} rosters, {players.Count} players");
        }

        /// <summary>
        /// Finds the league by country, gender and division (the name changes with sponsors) and keeps its name current.
        /// </summary>
        public async Task<Guid> EnsureLeagueAsync(LeagueImportOptions options, CancellationToken cancellationToken)
        {
            var countryId = options.ResolveCountry().Id;
            var genderId = options.ResolveGender().Id;
            var league = await _dbContext.Set<League>()
                .SingleOrDefaultAsync(
                    l => l.CountryId == countryId && l.GenderId == genderId && l.DivisionNumber == options.DivisionNumber,
                    cancellationToken);

            if (league is null)
            {
                league = new League(options.Name, options.DivisionNumber, countryId, genderId);
                _dbContext.Set<League>().Add(league);
            }
            else if (league.Name != options.Name)
            {
                league.Rename(options.Name);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            _leagueGenders[league.Id] = genderId;
            _leagueNames[league.Id] = league.Name;
            return league.Id;
        }

        /// <summary>
        /// The configured leagues by their database id. The database does not store the configuration key
        /// (<c>PlusLiga</c>), which the manual data files use.
        /// </summary>
        public async Task<IReadOnlyDictionary<Guid, LeagueImportOptions>> EnsureLeaguesAsync(
            IEnumerable<LeagueImportOptions> leagues,
            CancellationToken cancellationToken)
        {
            var leaguesById = new Dictionary<Guid, LeagueImportOptions>();
            foreach (var league in leagues)
            {
                var leagueId = await EnsureLeagueAsync(league, cancellationToken);
                leaguesById[leagueId] = league;
            }

            return leaguesById;
        }

        public Guid ResolveSeason(Guid leagueId, SeasonFile season)
        {
            var key = (leagueId, season.StartYear);
            if (_seasons.TryGetValue(key, out var id))
            {
                return id;
            }

            var entity = new Season(season.StartYear, season.EndYear, leagueId, _leagueNames[leagueId], season.ExternalId);
            _dbContext.Set<Season>().Add(entity);
            _seasons[key] = entity.Id;
            _seasonInfo[entity.Id] = (leagueId, season.StartYear);
            return entity.Id;
        }

        public Guid ResolvePhase(Guid seasonId, NamedOrderFile phase, PhaseType phaseType)
        {
            var key = (seasonId, phase.Name);
            if (_phases.TryGetValue(key, out var id))
            {
                return id;
            }

            var entity = new Phase(phase.Name, phase.Order, seasonId, phaseType.Id);
            _dbContext.Set<Phase>().Add(entity);
            _phases[key] = entity.Id;
            return entity.Id;
        }

        public Guid ResolveRound(Guid phaseId, NamedOrderFile stage, NamedOrderFile round)
        {
            var key = (phaseId, stage.Name, round.Name);
            if (_rounds.TryGetValue(key, out var id))
            {
                return id;
            }

            var entity = new Round(phaseId, stage.Name, stage.Order, round.Name, round.Order);
            _dbContext.Set<Round>().Add(entity);
            _rounds[key] = entity.Id;
            return entity.Id;
        }

        public Guid ResolveRoster(Guid leagueId, Guid seasonId, string name, int? externalId)
        {
            if (externalId is not null && _rostersByExternalId.TryGetValue((seasonId, externalId.Value), out var id))
            {
                return id;
            }

            if (_rostersByName.TryGetValue((seasonId, name), out id))
            {
                return id;
            }

            var clubId = ResolveClub(leagueId, name, externalId);
            var entity = new Roster(name, leagueId, seasonId, clubId, externalId);
            _dbContext.Set<Roster>().Add(entity);
            _rostersByName[(seasonId, name)] = entity.Id;
            _rosterSeasons[entity.Id] = seasonId;
            if (externalId is not null)
            {
                _rostersByExternalId[(seasonId, externalId.Value)] = entity.Id;
            }

            return entity.Id;
        }

        private Guid ResolveClub(Guid leagueId, string name, int? externalId)
        {
            if (externalId is not null)
            {
                if (_clubsByExternalId.TryGetValue((leagueId, externalId.Value), out var clubId))
                {
                    return clubId;
                }

                var club = AddClub(leagueId, name);
                _clubsByExternalId[(leagueId, externalId.Value)] = club.Id;
                return club.Id;
            }

            var nameKey = (leagueId, NameNormalizer.Normalize(name));
            if (_clubsByName.TryGetValue(nameKey, out var clubIdByName))
            {
                return clubIdByName;
            }

            var clubByName = AddClub(leagueId, name);
            _clubsByName[nameKey] = clubByName.Id;
            return clubByName.Id;
        }

        private Club AddClub(Guid leagueId, string name)
        {
            var club = new Club(name, _leagueGenders[leagueId]);
            _dbContext.Set<Club>().Add(club);
            return club;
        }

        public Guid? FindRoster(Guid seasonId, int clubExternalId)
        {
            return _rostersByExternalId.TryGetValue((seasonId, clubExternalId), out var id) ? id : null;
        }

        /// <summary>
        /// The only player of that name on any roster of the same gender and season, in any division.
        /// </summary>
        public Guid? FindPlayerInSeason(Guid leagueId, int startYear, string fullName)
        {
            return _seasonNames.Find(GetGenderId(leagueId), startYear, PlayerNameKey.Create(fullName));
        }

        public Guid? FindPlayer(Guid leagueId, int externalId)
        {
            return _playersByExternalId.TryGetValue((GetGenderId(leagueId), externalId), out var id) ? id : null;
        }

        public Guid ResolvePlayer(Guid leagueId, int externalId, string fullName)
        {
            var genderId = GetGenderId(leagueId);
            if (_playersByExternalId.TryGetValue((genderId, externalId), out var id))
            {
                return id;
            }

            var entity = new Player(genderId, fullName, externalId);
            _dbContext.Set<Player>().Add(entity);
            _playersByExternalId[(genderId, externalId)] = entity.Id;
            return entity.Id;
        }

        public void RegisterPlayer(Guid leagueId, int externalId, Guid playerId)
        {
            _playersByExternalId[(GetGenderId(leagueId), externalId)] = playerId;
        }

        public Guid? FindStaffMember(string fullName)
        {
            return _staffMembersByNormalizedName.TryGetValue(NameNormalizer.Normalize(fullName), out var id) ? id : null;
        }

        public void RegisterStaffMember(StaffMember staffMember)
        {
            _staffMembersByNormalizedName[staffMember.NormalizedName] = staffMember.Id;
        }

        /// <summary>
        /// A player without a website id (could not be matched to a roster). Reuses an earlier one of the same gender with the same name.
        /// </summary>
        public Guid ResolveUnresolvedPlayer(Guid leagueId, string fullName)
        {
            var genderId = GetGenderId(leagueId);
            var key = (genderId, PlayerNameKey.Create(fullName));
            if (_unresolvedPlayersByNameKey.TryGetValue(key, out var id))
            {
                return id;
            }

            var entity = new Player(genderId, fullName, null);
            _dbContext.Set<Player>().Add(entity);
            _unresolvedPlayersByNameKey[key] = entity.Id;
            return entity.Id;
        }

        /// <summary>
        /// Gender of a league that went through <see cref="EnsureLeagueAsync"/> (player ids are scoped by it).
        /// </summary>
        public int GetGenderId(Guid leagueId)
        {
            return _leagueGenders.TryGetValue(leagueId, out var genderId)
                ? genderId
                : throw new InvalidOperationException($"League {leagueId} was not ensured before resolving players.");
        }

        public IReadOnlyList<RosterMember> GetRosterMembers(Guid rosterId)
        {
            return _rosterMembers.TryGetValue(rosterId, out var members) ? members : [];
        }

        /// <summary>
        /// Adds the player to the team's roster when not listed yet (e.g. a player missing from the scraped roster).
        /// </summary>
        public void EnsureRosterEntry(Guid rosterId, Guid playerId, int? shirtNumber, string fullName)
        {
            if (!_rosterEntries.Add((rosterId, playerId)))
            {
                return;
            }

            _dbContext.Set<RosterPlayer>().Add(new RosterPlayer(rosterId, playerId, shirtNumber, null, null, null));
            AddRosterMember(rosterId, new RosterMember(playerId, shirtNumber, PlayerNameKey.Create(fullName), null, null));
        }

        public bool HasRosterEntry(Guid rosterId, Guid playerId)
        {
            return _rosterEntries.Contains((rosterId, playerId));
        }

        public void RegisterRosterEntry(Guid rosterId, Guid playerId, int? shirtNumber, string fullName, DateOnly? from, DateOnly? to)
        {
            if (_rosterEntries.Add((rosterId, playerId)))
            {
                AddRosterMember(rosterId, new RosterMember(playerId, shirtNumber, PlayerNameKey.Create(fullName), from, to));
            }
        }

        private void AddRosterMember(Guid rosterId, RosterMember member)
        {
            if (!_rosterMembers.TryGetValue(rosterId, out var members))
            {
                members = [];
                _rosterMembers[rosterId] = members;
            }

            members.Add(member);

            if (_rosterSeasons.TryGetValue(rosterId, out var seasonId) && _seasonInfo.TryGetValue(seasonId, out var season))
            {
                _seasonNames.Add(GetGenderId(season.LeagueId), season.StartYear, member.NameKey, member.PlayerId);
            }
        }
    }
}
