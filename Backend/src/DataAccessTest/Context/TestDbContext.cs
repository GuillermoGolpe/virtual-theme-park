using System.Reflection;
using DataAccessTest.Entities;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace DataAccessTest.Context;

// A context used only for testing purposes
public class TestDbContext(DbContextOptions<TestDbContext> options) : DbContext(options)
{
    public DbSet<TestEntity> TestEntitys { get; set; }
    public DbSet<SystemConfiguration> SystemConfiguration { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
