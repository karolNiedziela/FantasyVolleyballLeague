namespace FantasyVolleyballLeague.Scraper.DataProcessors.Awards
{
    internal interface IAwardsDataProcessor
    {
        Task AcquireAndSaveAsync(CancellationToken cancellationToken);
    }
}
