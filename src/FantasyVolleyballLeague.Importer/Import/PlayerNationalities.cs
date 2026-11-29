using FantasyVolleyballLeague.Importer.Records;
using FantasyVolleyballLeague.VolleyballData.Domain.Lookups;
using System.Globalization;

namespace FantasyVolleyballLeague.Importer.Import
{
    /// <summary>
    /// <c>ManualData/nationalities.json</c> is the source of truth: a player it does not list has no nationality.
    /// A player is identified by gender and website id, because the website ids are unique per gender only.
    /// </summary>
    internal static class PlayerNationalities
    {
        public static IReadOnlyList<string> Validate(IReadOnlyList<NationalityFile> entries)
        {
            var errors = new List<string>();
            var listedPlayers = new HashSet<(string Gender, int ExternalId)>();
            foreach (var entry in entries)
            {
                var key = Key(entry);
                if (LeagueGender.FromCode(entry.Gender) is null)
                {
                    errors.Add($"{key}: unknown gender '{entry.Gender}' (men or women).");
                }

                if (entry.Nationality is null || Country.FromCode(entry.Nationality) is null)
                {
                    errors.Add($"{key}: '{entry.Nationality}' is not a lower-case ISO 3166-1 alpha-2 code.");
                }

                if (!listedPlayers.Add((entry.Gender, entry.ExternalId)))
                {
                    errors.Add($"{key}: listed more than once.");
                }
            }

            return errors;
        }

        /// <param name="entries">Entries that passed <see cref="Validate"/>.</param>
        public static NationalityChanges FindChanges(IReadOnlyCollection<NationalityPlayer> players, IReadOnlyList<NationalityFile> entries)
        {
            var entriesByPlayer = entries.ToDictionary(entry => (LeagueGender.FromCode(entry.Gender)!.Id, entry.ExternalId));
            var matchedEntries = new HashSet<NationalityFile>();
            var changes = new List<NationalityChange>();
            var warnings = new List<string>();

            foreach (var player in players)
            {
                NationalityFile? entry = null;
                if (player.ExternalId is { } externalId && entriesByPlayer.TryGetValue((player.GenderId, externalId), out var listed))
                {
                    entry = listed;
                    matchedEntries.Add(listed);
                    if (listed.Name is not null && PlayerNameKey.Create(listed.Name) != PlayerNameKey.Create(player.FullName))
                    {
                        warnings.Add($"{Key(listed)}: the name '{listed.Name}' does not match the player '{player.FullName}'.");
                    }
                }

                var nationalityId = entry is null ? null : Country.FromCode(entry.Nationality)?.Id;
                if (nationalityId != player.NationalityId)
                {
                    changes.Add(new NationalityChange(player.Id, nationalityId));
                }
            }

            var unknownEntries = entries.Where(entry => !matchedEntries.Contains(entry)).ToList();
            foreach (var entry in unknownEntries)
            {
                warnings.Add($"{Key(entry)}: no player with this id.");
            }

            return new NationalityChanges(changes, warnings);
        }

        private static string Key(NationalityFile entry)
        {
            return $"{entry.Gender}:{entry.ExternalId.ToString(CultureInfo.InvariantCulture)}";
        }
    }
}
