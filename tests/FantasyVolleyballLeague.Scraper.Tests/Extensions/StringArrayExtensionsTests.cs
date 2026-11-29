using FantasyVolleyballLeague.Scraper.Extensions;

namespace FantasyVolleyballLeague.Scraper.Tests.Extensions
{
    public sealed class StringArrayExtensionsTests
    {
        private static readonly string[] Cells = ["12", " 7 ", "", "abc"];

        [Theory]
        [InlineData(0, 12)]
        [InlineData(1, 7)]
        [InlineData(2, null)]
        [InlineData(3, null)]
        [InlineData(4, null)]
        public void IntAt_Should_ReturnTheNumberOrNull(int index, int? expected)
        {
            Cells.IntAt(index).ShouldBe(expected);
        }

        [Theory]
        [InlineData(0, "12")]
        [InlineData(2, null)]
        [InlineData(3, "abc")]
        [InlineData(4, null)]
        public void TextAt_Should_ReturnTheTextOrNullWhenEmptyOrMissing(int index, string? expected)
        {
            Cells.TextAt(index).ShouldBe(expected);
        }
    }
}
