namespace FantasyVolleyballLeague.Scraper.Extensions
{
    internal static class StringArrayExtensions
    {
        /// <summary>
        /// The cell at <paramref name="index"/> as a number; <c>null</c> when the row is shorter or the cell is not a number.
        /// </summary>
        public static int? IntAt(this string[] cells, int index)
        {
            return index < cells.Length ? HtmlNodeExtensions.ParseIntOrNull(cells[index]) : null;
        }

        /// <summary>
        /// The cell at <paramref name="index"/>; <c>null</c> when the row is shorter or the cell is empty.
        /// </summary>
        public static string? TextAt(this string[] cells, int index)
        {
            return index < cells.Length && cells[index].Length > 0 ? cells[index] : null;
        }
    }
}
