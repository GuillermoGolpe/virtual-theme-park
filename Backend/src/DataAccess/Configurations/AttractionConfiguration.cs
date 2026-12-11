using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace DataAccess.Configurations;

public class AttractionConfiguration : IEntityTypeConfiguration<Attraction>
{
    public void Configure(EntityTypeBuilder<Attraction> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Name).IsRequired();
        builder.Property(e => e.Type)
            .IsRequired()
            .HasConversion(new EnumToStringConverter<AttractionType>());
        builder.Property(e => e.MinAge).IsRequired();
        builder.Property(e => e.Capacity).IsRequired();
        builder.Property(e => e.VisitorCount).IsRequired();
        builder.Property(e => e.Description).IsRequired(false);
        builder.HasMany(e => e.Incidents)
            .WithOne();
        builder.HasMany(e => e.Maintenances)
            .WithOne();
    }
}
