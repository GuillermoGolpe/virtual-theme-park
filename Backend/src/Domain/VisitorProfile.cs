using Exceptions;

namespace Domain;

public class VisitorProfile : IBaseEntity
{
    public Guid Id { get; set; }
    public DateTime? BirthDate { get; set; }
    public MembershipLevel Membership { get; set; } = MembershipLevel.Standard;
    public int DailyPoints { get; set; }
    public uint TotalPoints { get; set; }
    public Attraction? CurrentAttraction { get; set; }
    public List<Ticket> Tickets { get; init; } = [];

    public List<PurchaseRecord> PurchaseRecords { get; } = [];

    public void AddTicket(Ticket ticket)
    {
        Tickets.Add(ticket);
    }

    public void AddPurchase(DateTime purchaseTime, Reward reward)
    {
        PurchaseRecords.Add(new PurchaseRecord(purchaseTime, reward));
    }

    public int GetAge()
    {
        if(BirthDate is null)
        {
            throw new NullBirthDateException("Must set birth date to calculate age");
        }

        var age = DateTime.Today.Year - BirthDate.Value.Year;
        if(BirthDate.Value.Date > DateTime.Today.AddYears(-age))
        {
            age--;
        }

        return age;
    }
}
