using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations;

public class PurchaseRecordConfiguration : IEntityTypeConfiguration<PurchaseRecord>
{
    public void Configure(EntityTypeBuilder<PurchaseRecord> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.PurchaseTime).IsRequired();
        builder.HasOne(e => e.PurchasedReward)
            .WithMany()
            .IsRequired();
    }
}
