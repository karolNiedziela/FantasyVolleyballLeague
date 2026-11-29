using FantasyVolleyballLeague.Importer.Import;
using FantasyVolleyballLeague.Importer.Records;

namespace FantasyVolleyballLeague.Importer.Tests.Import
{
    public sealed class PlayerNationalitiesTests
    {
        private const int MenId = 1;
        private const int WomenId = 2;
        private const int PlayerExternalId = 2433;
        private const int FranceId = 250;

        private static readonly Guid Louati = new("00000000-0000-0000-0000-000000000001");
        private static readonly Guid Namesake = new("00000000-0000-0000-0000-000000000002");

        [Fact]
        public void Validate_Should_AcceptValidEntries()
        {
            var errors = PlayerNationalities.Validate(
            [
                Entry("men", PlayerExternalId, "fr"),
                Entry("women", PlayerExternalId, "pl"),
            ]);

            errors.ShouldBeEmpty();
        }

        [Fact]
        public void Validate_Should_RejectAnUnknownGender()
        {
            var errors = PlayerNationalities.Validate([Entry("mixed", PlayerExternalId, "fr")]);

            errors.ShouldHaveSingleItem().ShouldContain("unknown gender");
        }

        [Theory]
        [InlineData("FR")]
        [InlineData("fra")]
        [InlineData("f")]
        [InlineData("xx")]
        [InlineData("")]
        public void Validate_Should_RejectANationalityThatIsNotALowerCaseIsoCode(string nationality)
        {
            var errors = PlayerNationalities.Validate([Entry("men", PlayerExternalId, nationality)]);

            errors.ShouldHaveSingleItem().ShouldContain("ISO 3166-1 alpha-2");
        }

        [Fact]
        public void Validate_Should_RejectAPlayerListedTwice()
        {
            var errors = PlayerNationalities.Validate(
            [
                Entry("men", PlayerExternalId, "fr"),
                Entry("men", PlayerExternalId, "pl"),
            ]);

            errors.ShouldHaveSingleItem().ShouldContain("more than once");
        }

        [Fact]
        public async Task Validate_Should_AcceptTheShippedFile()
        {
            var reader = new ManualDataReader(Path.Combine(AppContext.BaseDirectory, "ManualData"));

            var result = await reader.ReadValidatedAsync<NationalityFile>(
                ManualDataReader.NationalitiesFileName,
                PlayerNationalities.Validate,
                TestContext.Current.CancellationToken);

            result.Errors.ShouldBeEmpty();
        }

        [Fact]
        public void FindChanges_Should_SetTheNationalityOfAListedPlayer()
        {
            var changes = PlayerNationalities.FindChanges(
                [Player(Louati, MenId, nationalityId: null)],
                [Entry("men", PlayerExternalId, "fr")]);

            changes.Changes.ShouldBe([new NationalityChange(Louati, FranceId)]);
        }

        [Fact]
        public void FindChanges_Should_ClearTheNationalityOfAPlayerWhoIsNotListed()
        {
            var changes = PlayerNationalities.FindChanges([Player(Louati, MenId, nationalityId: FranceId)], []);

            changes.Changes.ShouldBe([new NationalityChange(Louati, null)]);
        }

        [Fact]
        public void FindChanges_Should_ChangeNothing_When_TheNationalityIsTheSame()
        {
            var changes = PlayerNationalities.FindChanges(
                [Player(Louati, MenId, nationalityId: FranceId)],
                [Entry("men", PlayerExternalId, "fr")]);

            changes.Changes.ShouldBeEmpty();
        }

        [Fact]
        public void FindChanges_Should_MatchOnlyThePlayerOfTheEntryGender()
        {
            var changes = PlayerNationalities.FindChanges(
                [Player(Louati, MenId, nationalityId: null), Player(Namesake, WomenId, nationalityId: null)],
                [Entry("men", PlayerExternalId, "fr")]);

            changes.Changes.ShouldBe([new NationalityChange(Louati, FranceId)]);
        }

        [Fact]
        public void FindChanges_Should_WarnAboutAnEntryWithoutAPlayer()
        {
            var changes = PlayerNationalities.FindChanges([], [Entry("men", PlayerExternalId, "fr")]);

            changes.Warnings.ShouldHaveSingleItem().ShouldContain("no player");
        }

        [Fact]
        public void FindChanges_Should_WarnAboutANameThatDoesNotMatchThePlayer()
        {
            var changes = PlayerNationalities.FindChanges(
                [Player(Louati, MenId, nationalityId: null)],
                [Entry("men", PlayerExternalId, "fr", name: "Jan Kowalski")]);

            changes.Warnings.ShouldHaveSingleItem().ShouldContain("does not match");
        }

        [Fact]
        public void FindChanges_Should_AcceptTheNameInAnyOrder()
        {
            var changes = PlayerNationalities.FindChanges(
                [Player(Louati, MenId, nationalityId: null)],
                [Entry("men", PlayerExternalId, "fr", name: "Louati Yacine")]);

            changes.Warnings.ShouldBeEmpty();
        }

        private static NationalityFile Entry(string gender, int externalId, string nationality, string? name = null)
        {
            return new NationalityFile(gender, externalId, name, nationality);
        }

        private static NationalityPlayer Player(Guid id, int genderId, int? nationalityId)
        {
            return new NationalityPlayer(id, genderId, PlayerExternalId, "Yacine Louati", nationalityId);
        }
    }
}
