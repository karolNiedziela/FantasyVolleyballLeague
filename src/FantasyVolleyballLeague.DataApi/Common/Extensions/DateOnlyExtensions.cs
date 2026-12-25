namespace FantasyVolleyballLeague.DataApi.Common.Extensions
{
    internal static class DateOnlyExtensions
    {
        public static DateTimeOffset ToStartOfUtcDay(this DateOnly date)
        {
            return new DateTimeOffset(date.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
        }

        public static DateTimeOffset ToStartOfNextUtcDay(this DateOnly date)
        {
            return date.AddDays(1).ToStartOfUtcDay();
        }
    }
}
