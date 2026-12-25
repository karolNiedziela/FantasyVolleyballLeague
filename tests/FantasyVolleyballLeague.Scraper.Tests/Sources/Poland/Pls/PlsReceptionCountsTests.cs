using FantasyVolleyballLeague.Scraper.Sources.Poland.Pls.Matches;

namespace FantasyVolleyballLeague.Scraper.Tests.Sources.Poland.Pls
{
    public sealed class PlsReceptionCountsTests
    {
        [Theory]
        [InlineData(7, "86%", 6)]
        [InlineData(24, "42%", 10)]
        [InlineData(14, "29%", 4)]
        [InlineData(8, "13%", 1)]
        [InlineData(5, "100%", 5)]
        [InlineData(5, "0%", 0)]
        public void FromRoundedPercent_Should_ReturnTheCountThatRoundsToThePercent(int total, string percent, int expected)
        {
            PlsReceptionCounts.FromRoundedPercent(total, percent).ShouldBe(expected);
        }

        [Theory]
        [InlineData(14, "28%", 4)]
        [InlineData(14, "64%", 9)]
        [InlineData(24, "42%", 10)]
        [InlineData(17, "28%", 5)]
        [InlineData(5, "100%", 5)]
        [InlineData(5, "0%", 0)]
        public void FromWidgetPercent_Should_ReturnTheCountThatTheWidgetShowsAsThePercent(int total, string percent, int expected)
        {
            PlsReceptionCounts.FromWidgetPercent(total, percent).ShouldBe(expected);
        }

        [Theory]
        [InlineData(24, "12%", 3)]
        [InlineData(16, "12%", 2)]
        [InlineData(40, "7%", 3)]
        [InlineData(40, "8%", 3)]
        public void FromWidgetPercent_Should_AcceptBothDirections_When_TheRatioIsHalfway(int total, string percent, int expected)
        {
            PlsReceptionCounts.FromWidgetPercent(total, percent).ShouldBe(expected);
        }

        [Theory]
        [InlineData("-")]
        [InlineData("-%")]
        [InlineData(null)]
        public void FromRoundedPercentAndFromWidgetPercent_Should_ReturnZero_When_ThereAreNoReceptions(string? percent)
        {
            PlsReceptionCounts.FromRoundedPercent(0, percent).ShouldBe(0);
            PlsReceptionCounts.FromWidgetPercent(0, percent).ShouldBe(0);
        }

        [Fact]
        public void FromRoundedPercentAndFromWidgetPercent_Should_ReturnNull_When_TheTotalIsUnknown()
        {
            PlsReceptionCounts.FromRoundedPercent(null, "50%").ShouldBeNull();
            PlsReceptionCounts.FromWidgetPercent(null, "50%").ShouldBeNull();
        }

        [Theory]
        [InlineData(10, "-")]
        [InlineData(10, "33.5%")]
        [InlineData(10, "150%")]
        [InlineData(10, "abc")]
        [InlineData(17, "28%")]
        public void FromRoundedPercent_Should_ReturnNull_When_NoCountReproducesThePercent(int total, string percent)
        {
            PlsReceptionCounts.FromRoundedPercent(total, percent).ShouldBeNull();
        }

        [Theory]
        [InlineData(10, "-")]
        [InlineData(10, "33.5%")]
        [InlineData(10, "150%")]
        [InlineData(10, "55%")]
        public void FromWidgetPercent_Should_ReturnNull_When_NoCountReproducesThePercent(int total, string percent)
        {
            PlsReceptionCounts.FromWidgetPercent(total, percent).ShouldBeNull();
        }

        [Fact]
        public void FromWidgetPercent_Should_ReturnNull_When_TwoCountsGiveThePercent()
        {
            // 16/58 is sent as 0.28 and 17/58 as 0.29; the widget shows both as 28.
            PlsReceptionCounts.FromWidgetPercent(58, "28%").ShouldBeNull();
        }
    }
}
