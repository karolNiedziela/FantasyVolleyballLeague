using FantasyVolleyballLeague.Scraper.Extensions;

namespace FantasyVolleyballLeague.Scraper.Tests.Extensions
{
    public sealed class StringExtensionsTests
    {
        [Theory]
        [InlineData("one line", "one line")]
        [InlineData("first\nsecond", "first")]
        [InlineData("  padded  \nsecond", "padded")]
        [InlineData("", "")]
        public void FirstLine_Should_ReturnTheTrimmedFirstLine(string message, string expected)
        {
            message.FirstLine().ShouldBe(expected);
        }
    }
}
