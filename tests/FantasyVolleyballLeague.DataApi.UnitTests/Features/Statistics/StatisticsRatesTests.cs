using System.Globalization;
using FantasyVolleyballLeague.DataApi.Features.Statistics;

namespace FantasyVolleyballLeague.DataApi.UnitTests.Features.Statistics
{
    public sealed class StatisticsRatesTests
    {
        [Theory]
        [InlineData(13, 43, "30.23")]
        [InlineData(1, 800, "0.13")]
        [InlineData(5, 5, "100")]
        [InlineData(0, 5, "0")]
        [InlineData(-3, 10, "-30")]
        public void Percent_Should_RoundToTwoDecimals(int part, int total, string expected)
        {
            StatisticsRates.Percent(part, total).ShouldBe(decimal.Parse(expected, CultureInfo.InvariantCulture));
        }

        [Fact]
        public void Percent_Should_BeNull_When_TheTotalIsZero()
        {
            StatisticsRates.Percent(0, 0).ShouldBeNull();
        }

        [Fact]
        public void PerMatch_Should_RoundToTwoDecimals()
        {
            StatisticsRates.PerMatch(50, 3).ShouldBe(16.67m);
        }

        [Fact]
        public void PerMatch_Should_BeNull_When_NoMatchWasPlayed()
        {
            StatisticsRates.PerMatch(0, 0).ShouldBeNull();
        }
    }
}
