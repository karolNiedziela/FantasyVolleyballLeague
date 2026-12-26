namespace FantasyVolleyballLeague.Scraper.Models
{
    /// <summary>
    /// Raw file of one award in a season (<c>data/raw/awards/{League}/{YYYY-YYYY}/{award code}.json</c>). It lists
    /// every ace that counts for the award, not only the winners: the Importer picks the fastest one of each match.
    /// </summary>
    internal sealed record AwardRecord
    {
        public const int CurrentSchemaVersion = 1;

        public int SchemaVersion { get; init; } = CurrentSchemaVersion;

        public required DateTime ScrapedAtUtc { get; init; }

        public required string League { get; init; }

        public required SeasonReference Season { get; init; }

        /// <summary>
        /// One of <see cref="Shared.Constants.AwardCodes"/>.
        /// </summary>
        public required string Award { get; init; }

        public required IReadOnlyList<AceRecord> Aces { get; init; }
    }
}
