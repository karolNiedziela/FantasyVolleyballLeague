using FantasyVolleyballLeague.Importer.Import;
using FantasyVolleyballLeague.Importer.Records;
using FantasyVolleyballLeague.VolleyballData.Database;
using FantasyVolleyballLeague.VolleyballData.Domain;
using Microsoft.EntityFrameworkCore;

namespace FantasyVolleyballLeague.Importer.Steps
{
    /// <summary>
    /// Sets the nationality of the players from <c>ManualData/nationalities.json</c> (<see cref="PlayerNationalities"/>).
    /// A file with errors is reported and the nationalities stay as they were.
    /// </summary>
    internal sealed class NationalitiesImportStep : IImportStep
    {
        private readonly FantasyVolleyballLeagueDbContext _dbContext;
        private readonly ManualDataReader _manualDataReader;
        private readonly ImportReport _report;

        public NationalitiesImportStep(FantasyVolleyballLeagueDbContext dbContext, ManualDataReader manualDataReader, ImportReport report)
        {
            _dbContext = dbContext;
            _manualDataReader = manualDataReader;
            _report = report;
        }

        public int Order => 5;

        public string Name => "Set the nationalities of the players";

        public async Task ExecuteAsync(CancellationToken cancellationToken = default)
        {
            var path = _manualDataReader.GetPath(ManualDataReader.NationalitiesFileName);
            var nationalities = await _manualDataReader.ReadValidatedAsync<NationalityFile>(
                ManualDataReader.NationalitiesFileName,
                PlayerNationalities.Validate,
                cancellationToken);
            foreach (var error in nationalities.Errors)
            {
                _report.FileErrors.Add(new FileError(path, error));
            }

            if (nationalities.Entries is null)
            {
                Console.WriteLine($"  {ManualDataReader.NationalitiesFileName} has errors; the nationalities were not changed");
                return;
            }

            var players = await _dbContext.Set<Player>()
                .AsNoTracking()
                .Select(player => new NationalityPlayer(player.Id, player.GenderId, player.ExternalId, player.FullName, player.NationalityId))
                .ToListAsync(cancellationToken);
            var result = PlayerNationalities.FindChanges(players, nationalities.Entries);
            foreach (var warning in result.Warnings)
            {
                _report.Warnings.Add(new FileError(path, warning));
            }

            var changesByNationality = result.Changes
                .GroupBy(change => change.NationalityId)
                .Select(group => (NationalityId: group.Key, PlayerIds: group.Select(change => change.PlayerId).ToList()))
                .ToList();
            foreach (var (nationalityId, playerIds) in changesByNationality)
            {
                await _dbContext.Set<Player>()
                    .Where(player => playerIds.Contains(player.Id))
                    .ExecuteUpdateAsync(setters => setters.SetProperty(player => player.NationalityId, nationalityId), cancellationToken);
            }

            _report.NationalitiesChanged = result.Changes.Count;
        }
    }
}
