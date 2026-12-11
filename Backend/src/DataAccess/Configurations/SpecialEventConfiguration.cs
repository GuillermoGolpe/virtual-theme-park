using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations;

public class SpecialEventConfiguration : IEntityTypeConfiguration<SpecialEvent>
{
    public void Configure(EntityTypeBuilder<SpecialEvent> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Name).IsRequired(true);
        builder.Property(e => e.AdditionalCost).IsRequired(true);
        builder.Property(e => e.RemainingTickets).IsRequired(true);
        builder.Property(e => e.Date).IsRequired(true);
        builder.HasMany(e => e.Attractions)
            .WithMany();
    }
}
