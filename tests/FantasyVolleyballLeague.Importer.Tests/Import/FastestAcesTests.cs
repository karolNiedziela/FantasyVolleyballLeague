using FantasyVolleyballLeague.Importer.Import;
using FantasyVolleyballLeague.Importer.Records;

namespace FantasyVolleyballLeague.Importer.Tests.Import
{
    public sealed class FastestAcesTests
    {
        private const int MatchId = 101;
        private const int OtherMatchId = 102;

        private static readonly PlayerReferenceFile Kowalski = new("Jan Kowalski", 7);
        private static readonly PlayerReferenceFile Nowak = new("Piotr Nowak", 8);

        [Fact]
        public void ByMatch_Should_ReturnTheFastestAce()
        {
            var fastest = FastestAces.ByMatch([Ace(MatchId, Nowak, 108), Ace(MatchId, Kowalski, 126), Ace(MatchId, Kowalski, 123)]);

            fastest[MatchId].ShouldBe([Ace(MatchId, Kowalski, 126)]);
        }

        [Fact]
        public void ByMatch_Should_ReturnEveryPlayer_When_TheyTie()
        {
            var fastest = FastestAces.ByMatch([Ace(MatchId, Kowalski, 120), Ace(MatchId, Nowak, 120)]);

            fastest[MatchId].ShouldBe([Ace(MatchId, Kowalski, 120), Ace(MatchId, Nowak, 120)], ignoreOrder: true);
        }

        [Fact]
        public void ByMatch_Should_ReturnAPlayerOnce_When_TheyRepeatTheTopSpeed()
        {
            var fastest = FastestAces.ByMatch([Ace(MatchId, Kowalski, 120), Ace(MatchId, Kowalski, 120)]);

            fastest[MatchId].ShouldBe([Ace(MatchId, Kowalski, 120)]);
        }

        [Fact]
        public void ByMatch_Should_CompareAcesOnlyWithinAMatch()
        {
            var fastest = FastestAces.ByMatch([Ace(MatchId, Kowalski, 130), Ace(OtherMatchId, Nowak, 101)]);

            fastest[OtherMatchId].ShouldBe([Ace(OtherMatchId, Nowak, 101)]);
        }

        private static AceFile Ace(int matchId, PlayerReferenceFile player, int speedKmh)
        {
            return new AceFile { MatchId = matchId, Player = player, SpeedKmh = speedKmh };
        }
    }
}
