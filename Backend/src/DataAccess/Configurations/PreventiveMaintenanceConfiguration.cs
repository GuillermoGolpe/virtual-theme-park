using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations;

public class PreventiveMaintenanceConfiguration : IEntityTypeConfiguration<PreventiveMaintenance>
{
    public void Configure(EntityTypeBuilder<PreventiveMaintenance> builder)
    {
        builder.HasKey(i => new { i.AttractionId, i.Description });
        builder.HasKey(e => e.Description);
        builder.Property(e => e.Description).IsRequired();
        builder.Property(e => e.Duration);
        builder.Property(e => e.StartDate);
    }
}
