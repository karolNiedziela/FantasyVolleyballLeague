using FantasyVolleyballLeague.VolleyballData.Domain;
using FantasyVolleyballLeague.VolleyballData.Domain.Lookups;

namespace FantasyVolleyballLeague.DataApi.IntegrationTests.Seeds
{
    // Everything a match needs in one season of a league: a phase, a round and two rosters.
    // The league is not part of Entities, so several arenas can share it.
    internal sealed class MatchArena
    {
        public MatchArena(League league, int startYear = 2023, string homeName = "Lublin", string awayName = "Zawiercie")
        {
            League = league;
            Season = SeasonSeeds.Season(league, startYear);
            Phase = SeasonSeeds.Phase(Season, PhaseType.RegularSeason, order: 1);
            Round = SeasonSeeds.Round(Phase, "Round 1", order: 1);
            HomeClub = NameSeeds.Club(league, homeName);
            AwayClub = NameSeeds.Club(league, awayName);
            Home = NameSeeds.Roster(league, Season, HomeClub, homeName);
            Away = NameSeeds.Roster(league, Season, AwayClub, awayName);
        }

        public League League { get; }

        public Season Season { get; }

        public Phase Phase { get; }

        public Round Round { get; }

        public Club HomeClub { get; }

        public Club AwayClub { get; }

        public Roster Home { get; }

        public Roster Away { get; }

        public IEnumerable<Entity> Entities => [Season, Phase, Round, HomeClub, AwayClub, Home, Away];

        public Match Match(
            DateTimeOffset? date = null,
            string? matchNumber = null,
            (int Home, int Away)[]? sets = null,
            StatisticsLevel? statisticsLevel = null)
        {
            return MatchSeeds.Match(League, Season, Round, Home, Away, date, matchNumber, sets, statisticsLevel);
        }

        public Match MatchBetween(Roster home, Roster away, DateTimeOffset? date = null)
        {
            return MatchSeeds.Match(League, Season, Round, home, away, date);
        }
    }
}
