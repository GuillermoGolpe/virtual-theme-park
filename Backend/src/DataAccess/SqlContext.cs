using System.Diagnostics.CodeAnalysis;
using System.Reflection;

using Domain;
using Microsoft.EntityFrameworkCore;

namespace DataAccess;

[ExcludeFromCodeCoverage]
public class SqlContext(DbContextOptions<SqlContext> options) : DbContext(options)
{
    public DbSet<Attraction> Attractions { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<SystemConfiguration> SystemConfigurations { get; set; }
    public DbSet<AttractionEntryRecord> AttractionEntryRecords { get; set; }
    public DbSet<SpecialEvent> SpecialEvents { get; set; }
    public DbSet<Reward> Rewards { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // This single line scans the assembly for all classes that implement
        // IEntityTypeConfiguration and applies them automatically.
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
