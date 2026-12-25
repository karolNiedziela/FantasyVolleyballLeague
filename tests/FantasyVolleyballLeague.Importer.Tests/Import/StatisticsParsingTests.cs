using FantasyVolleyballLeague.Importer.Import;
using FantasyVolleyballLeague.Importer.Records;

namespace FantasyVolleyballLeague.Importer.Tests.Import
{
    public sealed class StatisticsParsingTests
    {
        [Theory]
        [InlineData("41%", 41)]
        [InlineData("41.5%", 41.5)]
        [InlineData("41,5%", 41.5)]
        [InlineData("0", 0)]
        [InlineData("-12%", -12)]
        [InlineData(" 41% ", 41)]
        public void ParsePercent_Should_ReadTheWebsiteFormats(string value, double expected)
        {
            StatisticsParsing.ParsePercent(value).ShouldBe((decimal)expected);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("-")]
        [InlineData("   ")]
        [InlineData("abc")]
        [InlineData("%")]
        public void ParsePercent_Should_ReturnNull_When_ThereIsNoNumber(string? value)
        {
            StatisticsParsing.ParsePercent(value).ShouldBeNull();
        }

        [Theory]
        [InlineData(68, null, 21, true)]
        [InlineData(68, 38, null, true)]
        [InlineData(68, 38, 21, false)]
        [InlineData(5, 0, 0, false)]
        [InlineData(0, null, null, false)]
        [InlineData(null, null, null, false)]
        public void IsReceptionCountMissing_Should_FindReceptionsWithoutACount(int? total, int? positiveCount, int? perfectCount, bool expected)
        {
            var playerStatistics = new PlayerStatisticsFile
            {
                ReceptionTotal = total,
                ReceptionPositiveCount = positiveCount,
                ReceptionPerfectCount = perfectCount,
            };

            StatisticsParsing.IsReceptionCountMissing(playerStatistics).ShouldBe(expected);
        }

        [Fact]
        public void ToUtcOffsetHasZeroOffset()
        {
            var offset = StatisticsParsing.ToUtcOffset(new DateTime(2026, 10, 16, 15, 30, 0, DateTimeKind.Unspecified));

            offset.Offset.ShouldBe(TimeSpan.Zero);
            offset.UtcDateTime.ShouldBe(new DateTime(2026, 10, 16, 15, 30, 0, DateTimeKind.Utc));
        }

        [Fact]
        public void ToUtcOffset_Should_TruncateToWholeMicroseconds()
        {
            var withTwoAndAHalfMicroseconds = new DateTime(2026, 10, 16, 15, 30, 0, DateTimeKind.Utc).AddTicks(25);

            var offset = StatisticsParsing.ToUtcOffset(withTwoAndAHalfMicroseconds);

            offset.UtcDateTime.ShouldBe(new DateTime(2026, 10, 16, 15, 30, 0, DateTimeKind.Utc).AddTicks(20));
        }
    }
}
