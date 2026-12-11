using DataAccess.Repository;
using Domain;
using DTO.Request;
using DTO.Response;
using Exceptions;
using Services.Interfaces;

namespace Services;

public class SpecialEventService(
        ISpecialEventRepository eventRepository,
        IAttractionRepository attractionRepository)
    : ISpecialEventService
{
    public ISpecialEventRepository SpecialEvents { get; } = eventRepository;
    public IAttractionRepository Attractions { get; } = attractionRepository;

    public Guid AddSpecialEvent(SpecialEvent specialEvent)
    {
        specialEvent.Id = SpecialEvents.Add(specialEvent);
        SpecialEvents.SaveChanges();
        return specialEvent.Id;
    }

    public Guid AddSpecialEvent(CreateSpecialEventRequest request)
    {
        var @event = new SpecialEvent(request.Name, request.AdditionalCost, request.Capacity, request.Date);
        return AddSpecialEvent(@event);
    }

    public bool DeleteSpecialEvent(Guid id)
    {
        var deleted = SpecialEvents.Delete(id);
        if(!deleted)
        {
            throw new SpecialEventNotFoundException($"Unable to delete special event with id {id}");
        }

        SpecialEvents.SaveChanges();

        return deleted;
    }

    public SpecialEvent GetSpecialEventById(Guid id)
    {
        var specialEvent = SpecialEvents.Find(id);
        if(specialEvent == null)
        {
            throw new SpecialEventNotFoundException($"Unable to find special event with id {id}");
        }

        return specialEvent;
    }

    public GetEventResponse GetEventDTOById(Guid id)
    {
        var @event = GetSpecialEventById(id);
        var response = new GetEventResponse(
                @event.Id,
                @event.Name,
                @event.AdditionalCost,
                @event.RemainingTickets,
                @event.Date);
        return response;
    }

    public IEnumerable<GetEventResponse> GetEvents()
    {
        return SpecialEvents.All().Select(@event => new GetEventResponse(
            @event.Id,
            @event.Name,
            @event.AdditionalCost,
            @event.RemainingTickets,
            @event.Date));
    }

    public void AddAttractionToEvent(Guid eventId, Guid attractionId)
    {
        var @event = GetSpecialEventById(eventId);
        var attraction = Attractions
            .All()
            .FirstOrDefault(a => a.Id == attractionId);

        AssertAttractionIsNotNull(attraction!, attractionId);

        var eventStart = @event.Date;
        var eventEnd = eventStart.AddHours(4);

        var hasMaintenanceConflict = HasMaintenanceConflict(attraction!.Maintenances, eventStart, eventEnd);

        if(hasMaintenanceConflict)
        {
            throw new AttractionUnavailableException(
                $"Attraction {attractionId} has a scheduled maintenance that conflicts with the event time.");
        }

        if(@event.Attractions.Any(a => a.Id == attractionId))
        {
            throw new AttractionUnavailableException(
                $"Attraction with id {attractionId} is already added to special event");
        }

        @event.AddAttraction(attraction!);
        SpecialEvents.SaveChanges();
    }

    public void RemoveAttractionFromEvent(Guid eventId, Guid attractionId)
    {
        var @event = GetSpecialEventById(eventId);
        var attraction = Attractions.Find(attractionId);
        AssertAttractionIsNotNull(attraction!, attractionId);

        if(!@event.Attractions.Any(a => a.Id == attractionId))
        {
            throw new AttractionUnavailableException($"Attraction with id {attractionId} is not added to special event");
        }

        @event.RemoveAttraction(attractionId);
        SpecialEvents.SaveChanges();
    }

    public AttractionListResponse GetEventAttractions(Guid eventId)
    {
        var @event = GetSpecialEventById(eventId);
        return new AttractionListResponse(
                @event.Attractions.Select(a =>
                    new AttractionResponse(
                        a.Id,
                        a.Name,
                        a.Type.ToString(),
                        a.MinAge,
                        a.Capacity,
                        a.VisitorCount,
                        a.Description,
                        a.Incidents.Select(i => new IncidentResponse(i.Value, i.IsMaintenance)))));
    }

    private void AssertAttractionIsNotNull(Attraction attraction, Guid attractionId)
    {
        if(attraction is null)
        {
            throw new AttractionNotFoundException($"Unable to find attraction with id {attractionId}");
        }
    }

    private bool HasMaintenanceConflict(IEnumerable<PreventiveMaintenance> maintenances, DateTime eventStart,
        DateTime eventEnd)
    {
        return maintenances.Any(maint =>
        {
            if(!maint.StartDate.HasValue)
            {
                return false;
            }

            var maintStart = maint.StartDate.Value;
            var maintEnd = maintStart.AddHours(maint.Duration);

            return (eventStart < maintEnd) && (eventEnd > maintStart);
        });
    }
}
