namespace Domain;

public class Reward(
        string name,
        string description,
        uint price,
        uint stock,
        MembershipLevel? requiredLevel = null) : IBaseEntity
{
    public Guid Id { get; set; } = Guid.Empty;
    public string Name { get; } = name;
    public string Description { get; } = description;
    public uint Price { get; } = price;
    public uint Stock { get; set; } = stock;
    public MembershipLevel? RequiredLevel { get; } = requiredLevel;
}
