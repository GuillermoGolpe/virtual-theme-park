using DataAccess.Repository;
using Domain;
using DTO.Request;
using DTO.Response;
using Exceptions;
using Services.Interfaces;

namespace Services;

public class AttractionControlService(
    IUserRepository userRepository,
    IAttractionEntryRecordRepository entryRecordRepository,
    IAttractionRepository attractionRepository,
    ISpecialEventRepository specialEventRepository)
    : IAttractionControlService
{
    public IUserRepository Users { get; } = userRepository;
    public IAttractionEntryRecordRepository EntryRecords { get; } = entryRecordRepository;
    public IAttractionRepository Attractions { get; } = attractionRepository;
    public ISpecialEventRepository SpecialEvents { get; } = specialEventRepository;

    public void GetIntoAttractionWithoutTicket(
            Guid nfc,
            Guid attractionId,
            DateTime date)
    {
        var user = Users.FindAllVisitors(u => u.Nfc == nfc).FirstOrDefault();

        AssertUserIsNotNull(user!);

        AssertUserIsVisitor(user!);

        Users.LoadVisitorTickets(user!);
        Users.LoadVisitorCurrentAttraction(user!);

        var attraction = Attractions.Find(attractionId);

        AssertAttractionIsNotNull(attraction!, attractionId);

        var ticket = GetValidTicketForAttraction(user!, attraction!, date);

        GetIntoAttraction(user!, ticket, attraction!, date);
    }

    public Ticket GetValidTicketForAttraction(User visitor, Attraction attraction, DateTime date)
    {
        return visitor.VisitorProfile!.Tickets.Find(t =>
                TicketIsValid(t, attraction!, date)) ??
            throw new InvalidTicketException(
                "Visitor does not have a valid ticket for this attraction");
    }

    public void GetIntoAttractionWithTicket(
            Guid ticketQr,
            Guid attractionId,
            DateTime date)
    {
        var attraction = Attractions.Find(attractionId);
        AssertAttractionIsNotNull(attraction!, attractionId);

        var visitors = Users.FindAllVisitors(u =>
                u.VisitorProfile!.Tickets.Any(t => t.QRCode == ticketQr));
        if(!visitors.Any())
        {
            throw new TicketNotFoundException("Ticket does not belong to any visitor");
        }

        var visitor = visitors.First();
        var ticket = visitor.VisitorProfile!.Tickets.Find(t => t.QRCode == ticketQr)!;

        if(ticket.SpecialEvent is not null)
        {
            ticket.SpecialEvent = SpecialEvents.Find(ticket.SpecialEvent.Id);
        }

        if(!TicketIsValid(ticket, attraction!, date))
        {
            throw new InvalidTicketException($"Ticket is not valid for attraction {attraction!.Name}");
        }

        GetIntoAttraction(visitor, ticket, attraction!, date);
    }

    public void GetIntoAttraction(
            User user,
            Ticket ticket,
            Attraction attraction,
            DateTime date)
    {
        AssertUserIsVisitor(user);
        Users.LoadVisitorCurrentAttraction(user!);

        if(attraction!.Incidents.Any(i => i.IsActive(date)))
        {
            throw new AttractionUnavailableException(
                "Attraction has an active incident, Visitor can not enter");
        }

        ValidateIfVisitorIsEligibleForAttraction(user!, attraction);

        HandleEnterIntoAttractionSuccess(user!, ticket, attraction, date);
    }

    public void LeaveAttraction(Guid userNfc, Guid attractionId)
    {
        var attraction = Attractions.Find(attractionId);
        AssertAttractionIsNotNull(attraction!, attractionId);

        var user = Users.Find(u => u.Nfc == userNfc);

        AssertUserIsNotNull(user!);

        AssertUserIsVisitor(user!);

        Users.LoadVisitorCurrentAttraction(user!);

        if(user!.VisitorProfile!.CurrentAttraction is null || user.VisitorProfile!.CurrentAttraction.Id != attractionId)
        {
            throw new InvalidVisitorConditionsException(
                    "Visitor that is not inside the selected attraction cannot leave attraction");
        }

        HandleLeaveAttractionSuccess(user);
    }

    public Guid BuyTicket(Guid userId, BuyTicketRequest request)
    {
        if(request.SpecialEventId is not null)
        {
            var specialEvent = SpecialEvents.Find(request.SpecialEventId.Value);
            return BuyTicket(userId, request.TicketDate, specialEvent);
        }

        return BuyTicket(userId, request.TicketDate);
    }

    public Guid BuyTicket(Guid userId, DateTime date, SpecialEvent? @event = null)
    {
        var user = Users.Find(userId);
        AssertUserIsNotNull(user!);

        if(!user!.IsVisitor)
        {
            throw new InvalidRoleException("Non visitor cannot buy ticket");
        }

        if(@event is not null)
        {
            HandleSpecialEventCapacityBuyingTicket(@event);
        }

        var ticket = new Ticket(date);
        ticket.SpecialEvent = @event;
        user.VisitorProfile!.Tickets.Add(ticket);

        Users.SaveChanges();

        return ticket.QRCode;
    }

    public IEnumerable<IdResponse> GetVisitors(Guid attractionId)
    {
        var attraction = Attractions.Find(attractionId);
        AssertAttractionIsNotNull(attraction!, attractionId);

        var visitors = Users.FindAllVisitors(u =>
                u.VisitorProfile!.CurrentAttraction is not null &&
                u.VisitorProfile.CurrentAttraction.Id == attractionId);
        return visitors.Select(v => new IdResponse(v.Id));
    }

    public int UseReportBetweenTwoDates(Guid attractionId, DateTime from, DateTime to)
    {
        if(to < from)
        {
            throw new InvalidDateRangeException("from date must be earlier than to date");
        }

        return EntryRecords.FindAll(entry =>
                (entry.DateTime >= from && entry.DateTime <= to)
                && entry.Attraction!.Id == attractionId).Count();
    }

    public void EnterByTicketOrNotManagement(Guid idRequest, Guid attractionId, DateTime date, bool byTicket)
    {
        if(byTicket)
        {
            GetIntoAttractionWithTicket(idRequest, attractionId, date);
        }
        else
        {
            GetIntoAttractionWithoutTicket(idRequest, attractionId, date);
        }
    }

    public IEnumerable<TicketResponse> GetUserTickets(Guid userId)
    {
        var user = Users.Find(userId);
        AssertUserIsNotNull(user!);

        if(!user!.IsVisitor)
        {
            throw new InvalidRoleException("Non visitor cannot get tickets");
        }

        Users.LoadVisitorTickets(user);

        return user.VisitorProfile!.Tickets.Select(ticket => new TicketResponse(
                    ticket.QRCode,
                    ticket.VisitDate,
                    ticket.SpecialEvent?.Name));
    }

    private void HandleEnterIntoAttractionSuccess(
            User user,
            Ticket ticket,
            Attraction attraction,
            DateTime date)
    {
        var record = new AttractionEntryRecord(
            user,
            attraction,
            date);

        record.Event = ticket.SpecialEvent;

        EntryRecords.Add(record);
        EntryRecords.SaveChanges();

        user.VisitorProfile!.CurrentAttraction = attraction;
        Users.SaveChanges();

        attraction.VisitorCount++;
        Attractions.SaveChanges();
    }

    private void ValidateIfVisitorIsEligibleForAttraction(User user, Attraction attraction)
    {
        if(user.VisitorProfile!.CurrentAttraction is not null)
        {
            throw new InvalidVisitorConditionsException(
                "Visitor who is already visiting attraction cannot visit another one");
        }

        if(attraction.MinAge > user.VisitorProfile.GetAge())
        {
            throw new InvalidVisitorConditionsException(
                "Visitor does not meet the minimum age requirement for this attraction");
        }

        if(attraction.VisitorCount == attraction.Capacity)
        {
            throw new CapacityFullException("Attraction has no capacity remaining");
        }
    }

    private void HandleLeaveAttractionSuccess(User user)
    {
        user.VisitorProfile!.CurrentAttraction!.VisitorCount--;
        user.VisitorProfile!.CurrentAttraction = null;
        Users.SaveChanges();
    }

    private void HandleSpecialEventCapacityBuyingTicket(SpecialEvent @event)
    {
        if(@event.RemainingTickets <= 0)
        {
            throw new CapacityFullException("Event has no capacity remaining");
        }

        @event.RemainingTickets--;
    }

    private bool TicketIsValid(
            Ticket ticket,
            Attraction attraction,
            DateTime date)
    {
        return ticket.VisitDate.Date == date.Date && (
                ticket.SpecialEvent is null ||
                (ticket.SpecialEvent is not null
                 && date >= ticket.SpecialEvent.Date
                 && date <= ticket.SpecialEvent.Date.AddHours(4)
                 && ticket.SpecialEvent.Attractions.Contains(attraction)));
    }

    private void AssertUserIsNotNull(User user)
    {
        if(user is null)
        {
            throw new UserNotFoundException($"Unable to find user");
        }
    }

    private void AssertUserIsVisitor(User user)
    {
        if(!user.IsVisitor)
        {
            throw new InvalidRoleException("Non visitor cannot visit attraction");
        }
    }

    private void AssertAttractionIsNotNull(Attraction attraction, Guid attractionId)
    {
        if(attraction is null)
        {
            throw new AttractionNotFoundException($"Unable to find attraction with id {attractionId}");
        }
    }
}
