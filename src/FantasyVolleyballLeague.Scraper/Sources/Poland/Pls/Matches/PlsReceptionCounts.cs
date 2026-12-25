using System.Globalization;

namespace FantasyVolleyballLeague.Scraper.Sources.Poland.Pls.Matches
{
    /// <summary>
    /// The PLS pages show the positive and perfect receptions only as a whole percentage of all receptions. Each page
    /// format rounds differently; with the rule of the format the percentage gives back the count (checked on every
    /// line scraped so far: one line out of 77,355 had two candidates). The count is <c>null</c> when no count
    /// reproduces the percentage (a value outside the expected format) or when more than one does.
    /// </summary>
    internal static class PlsReceptionCounts
    {
        /// <summary>
        /// Table era (2008/09–2018/19): the page shows <c>round(100 * count / total)</c>.
        /// </summary>
        public static int? FromRoundedPercent(int? total, string? percent)
        {
            return FindCount(total, percent, RoundedPercents);
        }

        /// <summary>
        /// Widget era (2019/20+): the volleystation server sends <c>count / total</c> rounded to two decimals, and the
        /// widget shows <c>Math.floor(100 * ratio)</c> in doubles, so 0.29 is shown as 28. A ratio exactly halfway
        /// between two hundredths (0.125, or 0.075, which is 0.07499... as a double) can go either way.
        /// </summary>
        public static int? FromWidgetPercent(int? total, string? percent)
        {
            return FindCount(total, percent, WidgetPercents);
        }

        private static int? FindCount(int? total, string? percent, Func<int, int, IEnumerable<int>> shownPercents)
        {
            if (total is null)
            {
                return null;
            }

            if (total == 0)
            {
                return 0;
            }

            var shown = ParseWholePercent(percent);
            if (shown is null)
            {
                return null;
            }

            int? matchingCount = null;
            for (var count = 0; count <= total; count++)
            {
                if (!shownPercents(count, total.Value).Contains(shown.Value))
                {
                    continue;
                }

                if (matchingCount is not null)
                {
                    return null;
                }

                matchingCount = count;
            }

            return matchingCount;
        }

        private static IEnumerable<int> RoundedPercents(int count, int total)
        {
            yield return RoundHalfUp(count, total);
        }

        private static IEnumerable<int> WidgetPercents(int count, int total)
        {
            var isHalfway = 1000 * count % total == 0 && 1000 * count / total % 10 == 5;

            if (isHalfway)
            {
                var hundredthsBelow = 100 * count / total;
                yield return FloorOfHundredths(hundredthsBelow);
                yield return FloorOfHundredths(hundredthsBelow + 1);
            }
            else
            {
                yield return FloorOfHundredths(RoundHalfUp(count, total));
            }
        }

        private static int RoundHalfUp(int count, int total)
        {
            return ((200 * count) + total) / (2 * total);
        }

        private static int FloorOfHundredths(int hundredths)
        {
            var ratio = hundredths / 100.0;

            return (int)Math.Floor(100 * ratio);
        }

        private static int? ParseWholePercent(string? percent)
        {
            var value = percent?.Trim().TrimEnd('%');

            return int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var parsed) && parsed <= 100
                ? parsed
                : null;
        }
    }
}
