using FantasyVolleyballLeague.VolleyballData.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FantasyVolleyballLeague.VolleyballData.Database.EntityTypeConfigurations
{
    internal sealed class LeagueAwardEntityTypeConfiguration : IEntityTypeConfiguration<LeagueAward>
    {
        public void Configure(EntityTypeBuilder<LeagueAward> builder)
        {
            builder.HasKey(x => x.Id);

            builder.HasIndex(x => new { x.LeagueId, x.AwardId })
                .IsUnique();

            builder.HasOne(x => x.League)
                .WithMany()
                .HasForeignKey(x => x.LeagueId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Award)
                .WithMany()
                .HasForeignKey(x => x.AwardId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
