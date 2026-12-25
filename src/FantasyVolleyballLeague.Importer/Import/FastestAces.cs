using FantasyVolleyballLeague.Importer.Records;

namespace FantasyVolleyballLeague.Importer.Import
{
    internal static class FastestAces
    {
        /// <summary>
        /// The fastest aces of each match, by website match id. Players who tie are all returned, each of them once.
        /// </summary>
        public static IReadOnlyDictionary<int, IReadOnlyList<AceFile>> ByMatch(IEnumerable<AceFile> aces)
        {
            return aces
                .GroupBy(ace => ace.MatchId)
                .ToDictionary(match => match.Key, match => SelectFastest([.. match]));
        }

        private static IReadOnlyList<AceFile> SelectFastest(IReadOnlyList<AceFile> aces)
        {
            var topSpeed = aces.Max(ace => ace.SpeedKmh);
            return [.. aces.Where(ace => ace.SpeedKmh == topSpeed).DistinctBy(ace => ace.Player.ExternalId)];
        }
    }
}
