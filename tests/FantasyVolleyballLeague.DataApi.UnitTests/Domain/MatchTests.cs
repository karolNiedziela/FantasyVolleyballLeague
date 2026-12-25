using FantasyVolleyballLeague.VolleyballData.Domain;

namespace FantasyVolleyballLeague.DataApi.UnitTests.Domain
{
    public sealed class MatchTests
    {
        private const int AwardId = 1;
        private const int OtherAwardId = 2;

        [Fact]
        public void ReplaceSets_Should_CountTheSetsWonByEachRoster()
        {
            var match = CreateMatch();

            match.ReplaceSets([(25, 20), (22, 25), (25, 23), (25, 19)]);

            match.HomeSetsWon.ShouldBe(3);
            match.AwaySetsWon.ShouldBe(1);
        }

        [Fact]
        public void ReplaceSets_Should_LeaveTheSetsWonNull_When_ThereAreNoSets()
        {
            var match = CreateMatch();

            match.ReplaceSets([]);

            match.HomeSetsWon.ShouldBeNull();
            match.AwaySetsWon.ShouldBeNull();
        }

        [Fact]
        public void ReplaceSets_Should_RecountTheSetsWon_When_TheSetsChange()
        {
            var match = CreateMatch();
            match.ReplaceSets([(25, 20), (25, 20), (25, 20)]);

            match.ReplaceSets([(20, 25), (20, 25), (20, 25)]);

            match.HomeSetsWon.ShouldBe(0);
            match.AwaySetsWon.ShouldBe(3);
        }

        [Fact]
        public void ReplaceServeAward_Should_AwardEveryTiedPlayer()
        {
            var match = CreateMatch();
            var firstPlayerId = EntityId.New();
            var secondPlayerId = EntityId.New();

            match.ReplaceServeAward(AwardId, [(firstPlayerId, 121), (secondPlayerId, 121)]);

            match.Awards.Select(award => (award.PlayerId, award.Serve?.SpeedKmh))
                .ShouldBe([(firstPlayerId, 121), (secondPlayerId, 121)]);
        }

        [Fact]
        public void ReplaceServeAward_Should_ReplaceOnlyTheWinnersOfThatAward()
        {
            var match = CreateMatch();
            var newWinnerId = EntityId.New();
            var otherWinnerId = EntityId.New();
            match.ReplaceServeAward(AwardId, [(EntityId.New(), 110)]);
            match.ReplaceServeAward(OtherAwardId, [(otherWinnerId, 105)]);

            match.ReplaceServeAward(AwardId, [(newWinnerId, 126)]);

            match.Awards.Select(award => (award.AwardId, award.PlayerId))
                .ShouldBe([(AwardId, newWinnerId), (OtherAwardId, otherWinnerId)], ignoreOrder: true);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void ReplaceServeAward_Should_RejectASpeedThatIsNotPositive(int speedKmh)
        {
            var match = CreateMatch();

            Should.Throw<ArgumentOutOfRangeException>(
                () => match.ReplaceServeAward(AwardId, [(EntityId.New(), speedKmh)]));
        }

        private static Match CreateMatch()
        {
            return new Match(
                externalId: null,
                EntityId.New(),
                EntityId.New(),
                EntityId.New(),
                EntityId.New(),
                EntityId.New(),
                date: null,
                isTimeConfirmed: false);
        }
    }
}
