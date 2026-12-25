namespace FantasyVolleyballLeague.Scraper.Models
{
    internal sealed record AceRecord
    {
        public required int MatchId { get; init; }

        public required PlayerReference Player { get; init; }

        public required int SpeedKmh { get; init; }
    }
}
