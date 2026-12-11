using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations;

public class AttractionEntryRecordConfiguration
    : IEntityTypeConfiguration<AttractionEntryRecord>
{
    public void Configure(EntityTypeBuilder<AttractionEntryRecord> builder)
    {
        builder.HasKey(e => e.Id);
        builder.HasOne(e => e.Attraction)
            .WithMany()
            .IsRequired(true);
        builder.HasOne(e => e.User)
            .WithMany()
            .IsRequired(true);
        builder.HasOne(e => e.Event)
            .WithMany()
            .IsRequired(false);
        builder.Property(e => e.PendingForRanking)
            .HasDefaultValue(true);

        builder.Property(e => e.PointsAdded).IsRequired(false);
        builder.Property(e => e.StrategyUsed).IsRequired(false);
    }
}
