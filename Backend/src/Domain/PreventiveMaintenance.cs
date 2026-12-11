namespace Domain;

public class PreventiveMaintenance
{
    public DateTime? StartDate { get; }
    public uint Duration { get; }
    public string? Description { get; }
    public Guid AttractionId { get; }

    public PreventiveMaintenance()
    {
    }

    public PreventiveMaintenance(DateTime date, uint duration, string description, Guid attractionId)
    {
        AttractionId = attractionId;
        StartDate = date;
        Duration = duration;
        Description = description;
    }
}
