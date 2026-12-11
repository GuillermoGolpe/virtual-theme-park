using DataAccess;
using DataAccess.Repository;
using Domain;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace DataAccessTest;

[TestClass]
public class UserRepositoryTest
{
    private SqliteConnection _connection = null!;
    private SqlContext _context = null!;
    private IUserRepository _repository = null!;

    [TestInitialize]
    public void Initialize()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();
        var options = new DbContextOptionsBuilder<SqlContext>()
            .UseSqlite(_connection)
            .Options;
        _context = new SqlContext(options);

        _context.Database.EnsureCreated();
        _repository = new UserRepository(_context);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
        _connection.Dispose();
    }

    [TestMethod]
    public void FindNonPreloadedEntityByIdInEmptyRepositoryReturnsNull()
    {
        var entity = _repository.Find(Guid.NewGuid());
        Assert.IsNull(entity);
    }

    [TestMethod]
    public void FindNonVisitorGivesNullVisitorProfile()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        var id = _repository.Add(user);
        _repository.SaveChanges();

        var userFound = _repository.Find(id);
        Assert.IsNotNull(userFound);
        Assert.IsNull(userFound.VisitorProfile);
    }

    [TestMethod]
    public void FindVisitorGivesNotNullVisitorProfile()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        var id = _repository.Add(user);
        _repository.SaveChanges();

        var userFound = _repository.Find(id);
        Assert.IsNotNull(userFound);
        Assert.IsNotNull(userFound.VisitorProfile);
    }
}
