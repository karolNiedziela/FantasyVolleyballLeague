namespace FantasyVolleyballLeague.DataApi.Features.Statistics
{
    internal static class StatisticsRates
    {
        private const int Decimals = 2;

        /// <summary>
        /// <paramref name="part"/> as a percentage of <paramref name="total"/>; <c>null</c> when the total is 0.
        /// Negative for an attack efficiency with more errors than points.
        /// </summary>
        public static decimal? Percent(int part, int total)
        {
            return Divide(100m * part, total);
        }

        public static decimal? PerMatch(int value, int matches)
        {
            return Divide(value, matches);
        }

        private static decimal? Divide(decimal value, int divisor)
        {
            if (divisor == 0)
            {
                return null;
            }

            return Math.Round(value / divisor, Decimals, MidpointRounding.AwayFromZero);
        }
    }
}
