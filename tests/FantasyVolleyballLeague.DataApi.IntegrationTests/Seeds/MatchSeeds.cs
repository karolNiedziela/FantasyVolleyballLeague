using FantasyVolleyballLeague.VolleyballData.Domain;
using FantasyVolleyballLeague.VolleyballData.Domain.Lookups;

namespace FantasyVolleyballLeague.DataApi.IntegrationTests.Seeds
{
    internal static class MatchSeeds
    {
        // A scheduled match; pass sets to make it a finished one (the status follows the sets).
        public static Match Match(
            League league,
            Season season,
            Round round,
            Roster home,
            Roster away,
            DateTimeOffset? date = null,
            string? matchNumber = null,
            (int Home, int Away)[]? sets = null,
            StatisticsLevel? statisticsLevel = null)
        {
            var match = new Match(
                externalId: null,
                league.Id,
                season.Id,
                round.Id,
                home.Id,
                away.Id,
                date,
                isTimeConfirmed: true);

            if (sets is not null)
            {
                match.UpdateDetails(
                    MatchStatus.Finished.Id,
                    matchNumber,
                    attendance: null,
                    new Venue(null, null),
                    new MatchOfficials(null, null, null));
                match.ReplaceSets(sets.Select(set => (set.Home, set.Away)));
            }
            else if (matchNumber is not null)
            {
                match.UpdateDetails(
                    MatchStatus.Scheduled.Id,
                    matchNumber,
                    attendance: null,
                    new Venue(null, null),
                    new MatchOfficials(null, null, null));
            }

            if (statisticsLevel is not null)
            {
                match.ReplacePlayerStatistics(statisticsLevel.Id, []);
            }

            return match;
        }
    }
}
