using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(e => e.Id);
        builder.HasAlternateKey(e => e.Nfc);
        builder.Property(e => e.Nfc)
            .ValueGeneratedOnAdd();
        builder.Property(e => e.Email).IsRequired(true);
        builder.HasAlternateKey(e => e.Email);
        builder.Property(e => e.Password).IsRequired(true);
        builder.Property(e => e.IsVisitor).IsRequired(true);
        builder.Property(e => e.IsOperator).IsRequired(true);
        builder.Property(e => e.IsAdmin).IsRequired(true);
        builder.HasOne(e => e.VisitorProfile)
            .WithOne()
            .HasForeignKey<VisitorProfile>("UserId")
            .IsRequired(false);
    }
}
