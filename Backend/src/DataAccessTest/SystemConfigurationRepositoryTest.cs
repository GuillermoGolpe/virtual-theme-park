using DataAccess.Repository;
using DataAccessTest.Context;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace DataAccessTest;

[TestClass]
public class SystemConfigurationRepositoryTest
{
    private SqliteConnection _connection = null!;
    private TestDbContext _context = null!;
    private ISystemConfigurationRepository _repository = null!;
    public const string SystemTime = "SystemTime";

    [TestInitialize]
    public void Initialize()
    {
        (_context, _connection) = SqlContextFactory.CreateMemoryContext();
        _context.Database.EnsureCreated();
        _repository = new SystemConfigurationRepository(_context);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
        _connection.Dispose();
    }

    [TestMethod]
    public void GetTime_WhenDatabaseIsEmpty_ShouldReturnNull()
    {
        var time = _repository.GetConfig(SystemTime);

        Assert.IsNull(time);
    }

    [TestMethod]
    public void SetConfig_ShouldPersistCorrectly()
    {
        var testDate = new DateTime(2025, 10, 20, 15, 30, 0).ToString();

        _repository.SetConfig(SystemTime, testDate);

        var options = new DbContextOptionsBuilder<TestDbContext>().UseSqlite(_connection).Options;
        using var assertContext = new TestDbContext(options);
        var assertRepository = new SystemConfigurationRepository(assertContext);
        var persistedTime = assertRepository.GetConfig(SystemTime);
        Assert.AreEqual(testDate, persistedTime);
    }

    [TestMethod]
    public void GetConfig_ShouldReturnPersistedValue()
    {
        var testDate = new DateTime(2025, 10, 20, 15, 30, 0).ToString();
        _repository.SetConfig(SystemTime, testDate);

        var retrievedDate = _repository.GetConfig(SystemTime);

        Assert.AreEqual(testDate, retrievedDate);
    }

    [TestMethod]
    public void SetConfig_WhenKeyExists_ShouldUpdateValue()
    {
        var initialDate = new DateTime(2025, 10, 20, 15, 30, 0).ToString();
        _repository.SetConfig(SystemTime, initialDate);

        var updatedDate = new DateTime(2026, 11, 21, 16, 45, 0).ToString();
        _repository.SetConfig(SystemTime, updatedDate);

        var retrievedDate = _repository.GetConfig(SystemTime);
        Assert.AreEqual(updatedDate, retrievedDate);
    }
}
