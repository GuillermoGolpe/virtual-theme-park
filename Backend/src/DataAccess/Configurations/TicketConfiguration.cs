using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations;

public class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.HasKey(e => e.QRCode);
        builder.Property(e => e.VisitDate).IsRequired(true);
        builder.HasOne(e => e.SpecialEvent)
            .WithMany()
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(e => e.SpecialEvent)
            .AutoInclude();
    }
}
