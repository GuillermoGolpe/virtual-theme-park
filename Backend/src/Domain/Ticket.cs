namespace Domain;

public class Ticket(DateTime visitDate)
{
    public Guid QRCode { get; init; } = Guid.Empty;
    public DateTime VisitDate { get; init; } = visitDate;
    public SpecialEvent? SpecialEvent { get; set; } = null;

    public Ticket(DateTime visitDate, SpecialEvent specialEvent)
        : this(visitDate)
    {
        SpecialEvent = specialEvent;
    }
}
