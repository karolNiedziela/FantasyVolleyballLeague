using FantasyVolleyballLeague.VolleyballData.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FantasyVolleyballLeague.VolleyballData.Database.EntityTypeConfigurations
{
    internal sealed class MatchAwardServeEntityTypeConfiguration : IEntityTypeConfiguration<MatchAwardServe>
    {
        public void Configure(EntityTypeBuilder<MatchAwardServe> builder)
        {
            builder.HasKey(x => x.MatchAwardId);

            builder.Property(x => x.MatchAwardId)
                .ValueGeneratedNever();
        }
    }
}
