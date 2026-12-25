using FantasyVolleyballLeague.VolleyballData.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FantasyVolleyballLeague.VolleyballData.Database.EntityTypeConfigurations
{
    internal sealed class MatchAwardEntityTypeConfiguration : IEntityTypeConfiguration<MatchAward>
    {
        public void Configure(EntityTypeBuilder<MatchAward> builder)
        {
            builder.HasKey(x => x.Id);

            // The player is part of the key because tied players all win the award.
            builder.HasIndex(x => new { x.MatchId, x.AwardId, x.PlayerId })
                .IsUnique();

            builder.HasOne(x => x.Match)
                .WithMany(x => x.Awards)
                .HasForeignKey(x => x.MatchId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Award)
                .WithMany()
                .HasForeignKey(x => x.AwardId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Player)
                .WithMany()
                .HasForeignKey(x => x.PlayerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Serve)
                .WithOne()
                .HasForeignKey<MatchAwardServe>(x => x.MatchAwardId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
