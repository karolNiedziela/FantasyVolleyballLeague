using FantasyVolleyballLeague.VolleyballData.Domain;

namespace FantasyVolleyballLeague.DataApi.UnitTests.Domain
{
    public sealed class MatchTests
    {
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
