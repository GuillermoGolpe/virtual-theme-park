using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations;

public class SystemConfigurationConfiguration
    : IEntityTypeConfiguration<SystemConfiguration>
{
    public void Configure(EntityTypeBuilder<SystemConfiguration> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Key)
            .IsRequired(true);
        builder.Property(e => e.Value)
            .IsRequired(false);
    }
}
