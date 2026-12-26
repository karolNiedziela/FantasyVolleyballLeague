namespace FantasyVolleyballLeague.Importer.Records
{
    internal sealed record AceFile
    {
        public int MatchId { get; init; }

        public PlayerReferenceFile Player { get; init; } = new(string.Empty, null);

        public int SpeedKmh { get; init; }
    }
}
