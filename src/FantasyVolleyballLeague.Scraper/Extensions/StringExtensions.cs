namespace FantasyVolleyballLeague.Scraper.Extensions
{
    internal static class StringExtensions
    {
        public static string FirstLine(this string message)
        {
            return message.Split('\n')[0].Trim();
        }
    }
}
