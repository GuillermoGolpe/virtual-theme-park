namespace Domain;

public class SpecialEvent(string name, decimal additionalCost, int remainingTickets, DateTime date) : IBaseEntity
{
    public Guid Id { get; set; } = Guid.Empty;
    public string Name { get; init; } = name;
    public decimal AdditionalCost { get; init; } = additionalCost;
    public int RemainingTickets { get; set; } = remainingTickets;
    public DateTime Date { get; init; } = date;
    public IEnumerable<Attraction> Attractions => _attractions.AsReadOnly();

    private readonly List<Attraction> _attractions = [];

    public void AddAttraction(Attraction attraction)
    {
        _attractions.Add(attraction);
    }

    public void RemoveAttraction(Guid attractionId)
    {
        _attractions.RemoveAll(a => a.Id == attractionId);
    }
}
