namespace FantasyVolleyballLeague.Importer.Records
{
    internal sealed record AwardFile
    {
        public int SchemaVersion { get; init; }

        public DateTime ScrapedAtUtc { get; init; }

        public string League { get; init; } = string.Empty;

        public SeasonFile Season { get; init; } = new(0, 0, null);

        public string Award { get; init; } = string.Empty;

        public IReadOnlyList<AceFile> Aces { get; init; } = [];
    }
}
