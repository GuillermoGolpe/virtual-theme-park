using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace DataAccess.Configurations;

public class VisitorProfileConfiguration : IEntityTypeConfiguration<VisitorProfile>
{
    public void Configure(EntityTypeBuilder<VisitorProfile> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.BirthDate).IsRequired(false);
        builder.Property(e => e.Membership)
                .HasConversion(new EnumToStringConverter<MembershipLevel>());
        builder.Property(e => e.TotalPoints).IsRequired(true);
        builder.Property(e => e.DailyPoints).IsRequired(true);
        builder.HasOne(e => e.CurrentAttraction)
            .WithMany()
            .IsRequired(false);
        builder.HasMany(e => e.Tickets)
            .WithOne()
            .IsRequired();
        builder.HasMany(e => e.PurchaseRecords)
            .WithOne();
    }
}
