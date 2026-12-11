using DataAccess;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ServicesTest.Context;

public static class SqlContextFactory
{
    public static (SqlContext Context, SqliteConnection Connection) CreateMemoryContext()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        var options = new DbContextOptionsBuilder<SqlContext>()
            .UseSqlite(connection)
            .Options;
        var context = new SqlContext(options);
        return (context, connection);
    }
}
