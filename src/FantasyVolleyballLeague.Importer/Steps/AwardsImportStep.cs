using System.Text.Json;
using FantasyVolleyballLeague.Importer.Import;
using FantasyVolleyballLeague.Importer.Records;
using FantasyVolleyballLeague.VolleyballData.Database;
using FantasyVolleyballLeague.VolleyballData.Domain;
using FantasyVolleyballLeague.VolleyballData.Domain.Lookups;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace FantasyVolleyballLeague.Importer.Steps
{
    /// <summary>
    /// Gives the award of each file to the players with the fastest ace of a match (<see cref="FastestAces"/>). A file
    /// covers a whole season, so a match it no longer lists loses the award. When a winner is not in the database, the
    /// award of that match stays as it was. Runs after the matches and the players exist.
    /// </summary>
    internal sealed class AwardsImportStep : IImportStep
    {
        private readonly FantasyVolleyballLeagueDbContext _dbContext;
        private readonly ImportCatalog _catalog;
        private readonly RawDataReader _reader;
        private readonly ImportReport _report;
        private readonly ImporterOptions _options;

        public AwardsImportStep(
            FantasyVolleyballLeagueDbContext dbContext,
            ImportCatalog catalog,
            RawDataReader reader,
            ImportReport report,
            IOptions<ImporterOptions> options)
        {
            _dbContext = dbContext;
            _catalog = catalog;
            _reader = reader;
            _report = report;
            _options = options.Value;
        }

        public int Order => 3;

        public string Name => "Import awards";

        public async Task ExecuteAsync(CancellationToken cancellationToken = default)
        {
            foreach (var league in _options.Leagues)
            {
                var leagueId = await _catalog.EnsureLeagueAsync(league, cancellationToken);
                var files = _reader.GetFiles("awards", league.Key);
                Console.WriteLine($"  [{league.Key}] {files.Count} award files");

                foreach (var path in files)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    try
                    {
                        var file = await RawDataReader.ReadAsync<AwardFile>(path, award => award.SchemaVersion, cancellationToken);
                        await ImportAwardAsync(leagueId, file, path, cancellationToken);
                    }
                    catch (Exception ex) when (ex is JsonException or InvalidDataException)
                    {
                        _report.FileErrors.Add(new FileError(path, ex.Message));
                    }
                }
            }
        }

        private async Task ImportAwardAsync(Guid leagueId, AwardFile file, string path, CancellationToken cancellationToken)
        {
            var award = Award.FromCode(file.Award) ?? throw new InvalidDataException($"Unknown award '{file.Award}'.");
            if (file.Aces.Count == 0 || file.Aces.Any(ace => ace.SpeedKmh <= 0))
            {
                throw new InvalidDataException("The award has no aces or an ace without a speed.");
            }

            await EnsureLeagueAwardAsync(leagueId, award.Id, cancellationToken);

            var winnersByMatch = FastestAces.ByMatch(file.Aces);
            var matches = await _dbContext.Set<Match>()
                .Include(match => match.Awards)
                .ThenInclude(matchAward => matchAward.Serve)
                .Where(match => match.LeagueId == leagueId
                    && match.Season.StartYear == file.Season.StartYear
                    && match.ExternalId != null)
                .ToListAsync(cancellationToken);

            var missingMatchIds = winnersByMatch.Keys.Except(matches.Select(match => match.ExternalId!.Value)).ToList();
            foreach (var matchId in missingMatchIds)
            {
                _report.Warnings.Add(new FileError(path, $"Match {matchId} is not in the database; its award was not imported."));
            }

            foreach (var match in matches)
            {
                var winners = winnersByMatch.GetValueOrDefault(match.ExternalId!.Value, []);
                UpdateWinners(match, award.Id, winners, path);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            _dbContext.ChangeTracker.Clear();
        }

        private async Task EnsureLeagueAwardAsync(Guid leagueId, int awardId, CancellationToken cancellationToken)
        {
            var exists = await _dbContext.Set<LeagueAward>()
                .AnyAsync(leagueAward => leagueAward.LeagueId == leagueId && leagueAward.AwardId == awardId, cancellationToken);
            if (!exists)
            {
                _dbContext.Set<LeagueAward>().Add(new LeagueAward(leagueId, awardId));
            }
        }

        private void UpdateWinners(Match match, int awardId, IReadOnlyList<AceFile> fastestAces, string path)
        {
            var winners = new HashSet<(Guid PlayerId, int SpeedKmh)>();
            foreach (var ace in fastestAces)
            {
                var playerId = ace.Player.ExternalId is null ? null : _catalog.FindPlayer(match.LeagueId, ace.Player.ExternalId.Value);
                if (playerId is null)
                {
                    _report.Warnings.Add(new FileError(
                        path,
                        $"Player '{ace.Player.Name}' (id {ace.Player.ExternalId}) is not in the database; the award of match {match.ExternalId} was not changed."));
                    return;
                }

                winners.Add((playerId.Value, ace.SpeedKmh));
            }

            var storedWinners = match.Awards
                .Where(matchAward => matchAward.AwardId == awardId)
                .Select(matchAward => (matchAward.PlayerId, matchAward.Serve?.SpeedKmh ?? 0));
            if (winners.SetEquals(storedWinners))
            {
                return;
            }

            match.ReplaceServeAward(awardId, winners);
            _report.MatchAwardsChanged++;
        }
    }
}
