using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations;

public class IncidentConfiguration : IEntityTypeConfiguration<Incident>
{
    public void Configure(EntityTypeBuilder<Incident> builder)
    {
        builder.HasKey(i => new { i.AttractionId, i.Value });
        builder.Property(i => i.Start)
            .IsRequired();
        builder.Property(i => i.Finish);
        builder.Property(i => i.IsMaintenance);
    }
}
