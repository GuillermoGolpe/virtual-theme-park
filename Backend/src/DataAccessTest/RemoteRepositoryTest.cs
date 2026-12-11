using DataAccess.Repository;
using DataAccessTest.Context;
using DataAccessTest.Entities;
using DataAccessTest.Repository;
using Microsoft.Data.Sqlite;

namespace DataAccessTest;

[TestClass]
public class RemoteRepositoryTest
{
    private SqliteConnection _connection = null!;
    private TestDbContext _context = null!;
    private IRepository<TestEntity> _repository = null!;

    [TestInitialize]
    public void Initialize()
    {
        (_context, _connection) = SqlContextFactory.CreateMemoryContext();
        _context.Database.EnsureCreated();
        _repository = new TestRepository(_context);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
        _connection.Dispose();
    }

    [TestMethod]
    public void FindNonPreloadedEntityInEmptyRepositoryReturnsNull()
    {
        var entity = _repository.Find(u => u.Id == Guid.NewGuid());
        Assert.IsNull(entity);
    }

    [TestMethod]
    public void FindNonPreloadedEntityByIdInEmptyRepositoryReturnsNull()
    {
        var entity = _repository.Find(Guid.NewGuid());
        Assert.IsNull(entity);
    }

    [TestMethod]
    public void AllEntitiesOfEmptyRepositoryReturnsEmpty()
    {
        var entities = _repository.All();
        Assert.AreEqual(entities.Count(), 0);
    }

    [TestMethod]
    public void FindAllEntitiesOfEmptyRepositoryReturnsEmpty()
    {
        var entities = _repository.FindAll(t => true);
        Assert.AreEqual(entities.Count(), 0);
    }

    [TestMethod]
    public void UpdateEntityOfEmptyRepositoryReturnsNull()
    {
        var entityToUpdate = new TestEntity();
        entityToUpdate.Id = Guid.NewGuid();

        var updatedEntity = _repository.Update(entityToUpdate);
        Assert.IsNull(updatedEntity);
    }

    [TestMethod]
    public void DeleteEntityOfEmptyRepositoryReturnsNull()
    {
        var deleted = _repository.Delete(Guid.NewGuid());
        Assert.IsFalse(deleted);
    }

    [TestMethod]
    public void DeleteAllEntitiesOfEmptyRepositoryReturnsNull()
    {
        var deleted = _repository.DeleteAll(t => true);
        Assert.AreEqual(deleted, 0);
    }

    [TestMethod]
    public void AddNewEntityCreatesGuidForIt()
    {
        var entity = new TestEntity();
        Assert.AreEqual(entity.Id, Guid.Empty);

        var newGuid = _repository.Add(entity);
        Assert.AreNotEqual(newGuid, Guid.Empty);
    }

    [TestMethod]
    public void AddNewEntityWithoutSavingDoesNotUpdateRepositorySize()
    {
        var entity = new TestEntity();
        _ = _repository.Add(entity);
        Assert.AreEqual(_repository.All().Count(), 0);
    }

    [TestMethod]
    public void AddNewEntityWithSavingUpdatesRepositorySize()
    {
        var entity = new TestEntity();
        _ = _repository.Add(entity);
        _repository.SaveChanges();
        Assert.AreEqual(_repository.All().Count(), 1);
    }

    [TestMethod]
    public void AddTwoNewEntityCreatesDifferentGuids()
    {
        var entity1 = new TestEntity();
        var entity2 = new TestEntity();
        Assert.AreEqual(entity1.Id, Guid.Empty);
        Assert.AreEqual(entity2.Id, Guid.Empty);

        var newGuid1 = _repository.Add(entity1);
        var newGuid2 = _repository.Add(entity2);
        Assert.AreNotEqual(newGuid1, newGuid2);
    }

    [TestMethod]
    public void AddedEntityIsFindableByGuid()
    {
        var entity = new TestEntity();
        entity.TestString = "test";
        var newGuid = _repository.Add(entity);

        _repository.SaveChanges();

        var foundEntity = _repository.Find(newGuid);
        Assert.IsNotNull(foundEntity);
        Assert.AreEqual(entity, foundEntity);
        Assert.AreEqual(entity.TestString, foundEntity.TestString);
    }

    [TestMethod]
    public void AddedEntityIsFindableByPredicate()
    {
        var entity = new TestEntity();
        entity.TestString = "test";
        var newGuid = _repository.Add(entity);

        _repository.SaveChanges();

        var foundEntity = _repository.Find(t => t.TestString == "test");
        Assert.IsNotNull(foundEntity);
        Assert.AreEqual(entity, foundEntity);
        Assert.AreEqual(entity.TestString, foundEntity.TestString);
    }

    [TestMethod]
    public void GettingAllEntitiesHaveAddedOnes()
    {
        var entity1 = new TestEntity();
        var entity2 = new TestEntity();
        var newGuid1 = _repository.Add(entity1);
        var newGuid2 = _repository.Add(entity2);

        _repository.SaveChanges();

        var allEntities = _repository.All();
        Assert.AreEqual(allEntities.Count(), 2);
        Assert.IsTrue(allEntities.Any(t => t.Id == newGuid1));
        Assert.IsTrue(allEntities.Any(t => t.Id == newGuid2));
    }

    [TestMethod]
    public void FindAllEntitiesGetsOnlyTheOnesThatMatch()
    {
        var entity1 = new TestEntity();
        entity1.TestString = "findable";
        var entity2 = new TestEntity();
        entity2.TestString = "findable";
        var entity3 = new TestEntity();
        entity3.TestString = "not findable";
        var newGuid1 = _repository.Add(entity1);
        var newGuid2 = _repository.Add(entity2);
        var newGuid3 = _repository.Add(entity3);

        _repository.SaveChanges();

        var allEntities = _repository.FindAll(t => t.TestString == "findable");
        Assert.AreEqual(allEntities.Count(), 2);
        Assert.IsTrue(allEntities.Any(t => t.Id == newGuid1));
        Assert.IsTrue(allEntities.Any(t => t.Id == newGuid2));
    }

    [TestMethod]
    public void UpdateEntityUpdatesOnlySpecifiedEntity()
    {
        var entity1 = new TestEntity();
        entity1.TestString = "hello";
        var entity2 = new TestEntity();
        entity2.TestString = "hello";
        var newGuid1 = _repository.Add(entity1);
        var newGuid2 = _repository.Add(entity2);

        _repository.SaveChanges();

        entity1.TestString = "updated hello";

        var updatedEntity1 = _repository.Update(entity1);
        Assert.AreEqual(updatedEntity1, entity1);

        var allEntities = _repository.FindAll(t => t.TestString == "updated hello");
        Assert.AreEqual(allEntities.Count(), 1);
        Assert.IsTrue(allEntities.Any(t => t.Id == newGuid1));
    }

    [TestMethod]
    public void DeleteEntityDeletesOnlySpecifiedEntity()
    {
        var entity1 = new TestEntity();
        var entity2 = new TestEntity();
        var newGuid1 = _repository.Add(entity1);
        var newGuid2 = _repository.Add(entity2);

        var deleted = _repository.Delete(entity1.Id);

        _repository.SaveChanges();

        Assert.IsTrue(deleted);
        var allEntities = _repository.All();
        Assert.AreEqual(allEntities.Count(), 1);
        Assert.IsTrue(allEntities.Any(t => t.Id == newGuid2));
    }

    [TestMethod]
    public void DeleteAllEntitiesDeletesOnlyTheOnesThatMatch()
    {
        var entity1 = new TestEntity();
        entity1.TestString = "deletable";
        var entity2 = new TestEntity();
        entity2.TestString = "deletable";
        var entity3 = new TestEntity();
        entity3.TestString = "not deletable";
        var newGuid1 = _repository.Add(entity1);
        var newGuid2 = _repository.Add(entity2);
        var newGuid3 = _repository.Add(entity3);

        _repository.SaveChanges();

        var deleted = _repository.DeleteAll(t => t.TestString == "deletable");

        _repository.SaveChanges();

        // Assert.AreEqual(deleted, 2);
        Assert.AreEqual(_repository.All().Count(), 1);
        Assert.IsTrue(_repository.All().Any(t => t.Id == newGuid3));
    }
}
