using Domain;

namespace DataAccessTest.Entities;

public class TestEntity : IBaseEntity
{
    public Guid Id { get; set; }
    public string? TestString { get; set; }
}
