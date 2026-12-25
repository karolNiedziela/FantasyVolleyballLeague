using FantasyVolleyballLeague.Scraper.Models;
using FantasyVolleyballLeague.Scraper.Sources.Poland.Pls.Awards;

namespace FantasyVolleyballLeague.Scraper.Tests.Sources.Poland.Pls
{
    public sealed class PlsSuperAceScrapperTests
    {
        [Fact]
        public void ToAces_Should_ReturnTheAcesInTheOrderOfTheRanking()
        {
            var aces = PlsSuperAceScrapper.ToAces([Row(position: 1, speedKmh: 126), Row(position: 2, speedKmh: 121)]);

            aces.Select(ace => ace.SpeedKmh).ShouldBe([126, 121]);
        }

        [Theory]
        [InlineData(1, 3)]
        [InlineData(2, 3)]
        [InlineData(1, 1)]
        public void ToAces_Should_Throw_When_ThePositionsAreNotConsecutive(int firstPosition, int secondPosition)
        {
            Should.Throw<InvalidOperationException>(
                () => PlsSuperAceScrapper.ToAces([Row(firstPosition, speedKmh: 126), Row(secondPosition, speedKmh: 121)]));
        }

        private static PlsSuperAceRow Row(int position, int speedKmh)
        {
            return new PlsSuperAceRow(position, new AceRecord
            {
                MatchId = 1,
                Player = new PlayerReference("Jan Kowalski", 77),
                SpeedKmh = speedKmh,
            });
        }
    }
}
