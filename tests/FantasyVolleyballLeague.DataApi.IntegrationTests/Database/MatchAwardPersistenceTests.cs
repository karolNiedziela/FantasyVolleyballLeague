using FantasyVolleyballLeague.DataApi.IntegrationTests.Fixtures;
using FantasyVolleyballLeague.DataApi.IntegrationTests.Seeds;
using FantasyVolleyballLeague.VolleyballData.Domain;
using FantasyVolleyballLeague.VolleyballData.Domain.Lookups;
using Microsoft.EntityFrameworkCore;

namespace FantasyVolleyballLeague.DataApi.IntegrationTests.Database
{
    public sealed class MatchAwardPersistenceTests : IntegrationTestBase
    {
        public MatchAwardPersistenceTests(DataApiFactory factory)
            : base(factory)
        {
        }

        // The Importer replaces the winners on every run, so the same player is deleted and inserted in one save.
        [Fact]
        public async Task ReplaceServeAward_Should_StoreTheNewSpeed_When_TheSamePlayerWinsAgain()
        {
            var league = new League("Men's league", 1, Country.Poland.Id, LeagueGender.Men.Id);
            var arena = new MatchArena(league);
            var player = new Player(LeagueGender.Men.Id, "Jan Kowalski", externalId: 77);
            var match = arena.Match(sets: [(25, 20), (25, 20), (25, 20)]);
            match.ReplaceServeAward(Award.RedBullSuperAce.Id, [(player.Id, 110)]);
            await SeedAsync([league, .. arena.Entities, player, match]);

            await ExecuteDbContextAsync(async dbContext =>
            {
                var stored = await dbContext.Set<Match>()
                    .Include(m => m.Awards)
                    .SingleAsync(m => m.Id == match.Id, TestContext.Current.CancellationToken);
                stored.ReplaceServeAward(Award.RedBullSuperAce.Id,[(player.Id, 126)]);
                await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);
            });

            var speeds = await ExecuteDbContextAsync(dbContext => dbContext.Set<MatchAwardServe>()
                .Select(serve => serve.SpeedKmh)
                .ToListAsync(TestContext.Current.CancellationToken));
            speeds.ShouldBe([126]);
        }
    }
}
