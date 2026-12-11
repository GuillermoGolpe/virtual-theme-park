namespace Domain;

public class AttractionEntryRecord : IBaseEntity
{
    public Guid Id { get; set; }
    public User? User { get; init; }
    public Attraction? Attraction { get; init; }
    public DateTime DateTime { get; init; }
    public SpecialEvent? Event { get; set; }

    public bool PendingForRanking { get; set; } = true;
    public int? PointsAdded { get; set; }
    public string? StrategyUsed { get; set; }

    public AttractionEntryRecord()
    {
    }

    public AttractionEntryRecord(User user, Attraction attraction, DateTime date)
    {
        User = user;
        Attraction = attraction;
        DateTime = date;
    }
}
