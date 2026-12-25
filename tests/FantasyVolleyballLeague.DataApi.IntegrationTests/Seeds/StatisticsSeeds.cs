using FantasyVolleyballLeague.VolleyballData.Domain;

namespace FantasyVolleyballLeague.DataApi.IntegrationTests.Seeds
{
    internal static class StatisticsSeeds
    {
        // A lineup-only line by default; pass the statistics to make a full one.
        public static PlayerMatchStatistics Line(
            Match match,
            Roster roster,
            Player player,
            int? shirtNumber = null,
            int? pointsTotal = null,
            int? serveTotal = null,
            int? serveErrors = null,
            int? aces = null,
            int? receptionTotal = null,
            int? receptionErrors = null,
            decimal? receptionPositivePercent = null,
            decimal? receptionPerfectPercent = null,
            int? receptionPositiveCount = null,
            int? receptionPerfectCount = null,
            int? attackTotal = null,
            int? attackErrors = null,
            int? attackBlocked = null,
            int? attackPoints = null,
            decimal? attackEfficiencyPercent = null,
            int? blocks = null)
        {
            return new PlayerMatchStatistics(
                shirtNumber,
                pointsTotal,
                serveTotal,
                serveErrors,
                aces,
                receptionTotal,
                receptionErrors,
                receptionPositivePercent,
                receptionPerfectPercent,
                receptionPositiveCount,
                receptionPerfectCount,
                attackTotal,
                attackErrors,
                attackBlocked,
                attackPoints,
                attackEfficiencyPercent,
                blocks,
                match.Id,
                player.Id,
                roster.Id);
        }
    }
}
