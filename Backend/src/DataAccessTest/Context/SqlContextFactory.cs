using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace DataAccessTest.Context;

public static class SqlContextFactory
{
    public static (TestDbContext Context, SqliteConnection Connection) CreateMemoryContext()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        var options = new DbContextOptionsBuilder<TestDbContext>()
            .UseSqlite(connection)
            .Options;
        var context = new TestDbContext(options);
        return (context, connection);
    }
}
