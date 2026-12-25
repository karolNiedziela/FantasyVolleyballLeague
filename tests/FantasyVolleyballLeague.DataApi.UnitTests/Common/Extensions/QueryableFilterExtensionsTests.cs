using FantasyVolleyballLeague.DataApi.Common.Extensions;

namespace FantasyVolleyballLeague.DataApi.UnitTests.Common.Extensions
{
    public sealed class QueryableFilterExtensionsTests
    {
        private static readonly int[] Numbers = [0, 1, 2];

        [Fact]
        public void WhereIfProvided_Should_KeepEverything_When_ThereIsNoValue()
        {
            int? minimum = null;

            var result = Numbers.AsQueryable().WhereIfProvided(minimum, value => number => number >= value);

            result.ShouldBe([0, 1, 2]);
        }

        [Theory]
        [InlineData(0, new[] { 0 })]
        [InlineData(2, new[] { 2 })]
        public void WhereIfProvided_Should_ApplyTheFilter_When_ThereIsAValue(int? expectedNumber, int[] expected)
        {
            var result = Numbers.AsQueryable().WhereIfProvided(expectedNumber, value => number => number == value);

            result.ShouldBe(expected);
        }
    }
}
