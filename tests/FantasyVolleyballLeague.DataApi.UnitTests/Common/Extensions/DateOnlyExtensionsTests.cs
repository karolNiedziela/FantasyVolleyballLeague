using FantasyVolleyballLeague.DataApi.Common.Extensions;

namespace FantasyVolleyballLeague.DataApi.UnitTests.Common.Extensions
{
    public sealed class DateOnlyExtensionsTests
    {
        [Fact]
        public void ToStartOfUtcDay_Should_ReturnMidnightUtcOfTheDay()
        {
            var result = new DateOnly(2023, 10, 31).ToStartOfUtcDay();

            result.ShouldBe(new DateTimeOffset(2023, 10, 31, 0, 0, 0, TimeSpan.Zero));
            result.Offset.ShouldBe(TimeSpan.Zero);
        }

        [Fact]
        public void ToStartOfNextUtcDay_Should_ReturnMidnightUtcOfTheFollowingDay()
        {
            var result = new DateOnly(2023, 10, 31).ToStartOfNextUtcDay();

            result.ShouldBe(new DateTimeOffset(2023, 11, 1, 0, 0, 0, TimeSpan.Zero));
        }
    }
}
