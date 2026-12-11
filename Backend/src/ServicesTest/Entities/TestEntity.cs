using Domain;

namespace ServicesTest.Entities;

public class TestEntity : IBaseEntity
{
    public Guid Id { get; set; }
    public string? TestString { get; set; }
}
