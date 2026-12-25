using FantasyVolleyballLeague.Importer.Steps;

namespace FantasyVolleyballLeague.Importer.Tests.Steps
{
    public sealed class ImportedMatchTests
    {
        private static readonly DateTimeOffset ImportedAt = new(2026, 11, 20, 18, 0, 0, TimeSpan.Zero);

        [Theory]
        [InlineData(-1, true)]
        [InlineData(0, true)]
        [InlineData(1, false)]
        public void ShouldSkip_Should_SkipAFileThatIsNotNewer(int minutesAfterImport, bool expected)
        {
            var match = new ImportedMatch(Guid.Empty, ImportedAt);

            var shouldSkip = match.ShouldSkip(ImportedAt.AddMinutes(minutesAfterImport), force: false);

            shouldSkip.ShouldBe(expected);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(0)]
        [InlineData(1)]
        public void ShouldSkip_Should_SkipNothing_When_TheImportIsForced(int minutesAfterImport)
        {
            var match = new ImportedMatch(Guid.Empty, ImportedAt);

            var shouldSkip = match.ShouldSkip(ImportedAt.AddMinutes(minutesAfterImport), force: true);

            shouldSkip.ShouldBeFalse();
        }
    }
}
