namespace FantasyVolleyballLeague.Importer.Steps
{
    internal sealed record ImportedMatch(Guid Id, DateTimeOffset SourceScrapedAt)
    {
        public bool ShouldSkip(DateTimeOffset scrapedAt, bool force)
        {
            return !force && scrapedAt <= SourceScrapedAt;
        }
    }
}
