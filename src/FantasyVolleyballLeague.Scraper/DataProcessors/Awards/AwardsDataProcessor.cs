using FantasyVolleyballLeague.Scraper.Models;
using FantasyVolleyballLeague.Scraper.Sources;
using FantasyVolleyballLeague.Scraper.Storage;
using Microsoft.Extensions.Options;
using Microsoft.Playwright;

namespace FantasyVolleyballLeague.Scraper.DataProcessors.Awards
{
    /// <summary>
    /// Scrapes the awards of the leagues with <see cref="LeagueOptions.HasAwards"/>: after the matches in
    /// <c>--job Matches</c>, or alone in <c>--job Awards</c>. Past seasons are skipped when they have stored awards
    /// (unless <c>--force</c>); the latest season is always refreshed. A failure leaves the stored files unchanged.
    /// </summary>
    internal sealed class AwardsDataProcessor : IAwardsDataProcessor
    {
        private readonly LeagueSourceResolver _sourceResolver;
        private readonly PlaywrightFactory _playwrightFactory;
        private readonly RawDataStore _store;
        private readonly IReadOnlyList<LeagueOptions> _leagues;
        private readonly JobOptions _jobOptions;

        public AwardsDataProcessor(
            LeagueSourceResolver sourceResolver,
            PlaywrightFactory playwrightFactory,
            RawDataStore store,
            IReadOnlyList<LeagueOptions> leagues,
            IOptions<JobOptions> jobOptions)
        {
            _sourceResolver = sourceResolver;
            _playwrightFactory = playwrightFactory;
            _store = store;
            _leagues = leagues;
            _jobOptions = jobOptions.Value;
        }

        public async Task AcquireAndSaveAsync(CancellationToken cancellationToken)
        {
            var leaguesToProcess = _leagues.Where(league => league.HasAwards && _jobOptions.IncludesLeague(league.Key)).ToList();
            if (leaguesToProcess.Count == 0)
            {
                return;
            }

            await using var session = await _playwrightFactory.SetupBrowserContextAsync();

            foreach (var league in leaguesToProcess)
            {
                Console.WriteLine($"[{league.Key}] Loading awards (source: {league.Source})");
                var source = _sourceResolver.Resolve(league);
                var seasons = await source.GetMatchSeasonsAsync(league, session);
                if (seasons.Count == 0)
                {
                    Console.WriteLine($"[{league.Key}] No seasons found. Skipping league.");
                    continue;
                }

                var latestStartYear = seasons.Max(s => s.StartYear);
                var seasonsToProcess = _jobOptions.SelectSeasons(seasons);
                foreach (var season in seasonsToProcess)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    var isLatestSeason = season.StartYear == latestStartYear;
                    if (_jobOptions.Force || isLatestSeason || !_store.AwardsExist(league.Key, season.Reference))
                    {
                        await ProcessSeasonAsync(league, source, season, session, cancellationToken);
                    }
                }
            }
        }

        private async Task ProcessSeasonAsync(
            LeagueOptions league, ILeagueSource source, Season season, PlaywrightSession session, CancellationToken cancellationToken)
        {
            var label = $"[{league.Key} {season.Reference.FolderName}]";
            try
            {
                var awards = await source.GetAwardsAsync(league, season, session);
                foreach (var award in awards)
                {
                    await _store.WriteAwardAsync(award, cancellationToken);

                    var matchCount = award.Aces.Select(ace => ace.MatchId).Distinct().Count();
                    Console.WriteLine($"{label} {award.Award}: {award.Aces.Count} aces from {matchCount} matches.");
                }
            }
            catch (Exception ex) when (ex is PlaywrightException or TimeoutException or InvalidOperationException)
            {
                Console.WriteLine($"{label} Awards failed, the stored files were not changed: {ex.Message}");
            }
        }
    }
}
