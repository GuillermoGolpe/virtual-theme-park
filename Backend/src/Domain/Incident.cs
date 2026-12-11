namespace Domain;

public class Incident(Guid attractionId, string value, DateTime start, bool isMaintenance)
{
    public Guid AttractionId { get; } = attractionId;
    public string Value { get; } = value;
    public DateTime Start { get; } = start;
    public DateTime? Finish { get; set; } = null;
    public bool IsMaintenance { get; } = isMaintenance;

    public bool IsActive(DateTime now)
    {
        return Finish is null || (Start <= now && now < Finish);
    }
}
