using DTO.Request;
using DTO.Response;

namespace Services.Interfaces;

public interface ISpecialEventService
{
    Guid AddSpecialEvent(CreateSpecialEventRequest request);

    bool DeleteSpecialEvent(Guid id);

    public GetEventResponse GetEventDTOById(Guid id);

    public IEnumerable<GetEventResponse> GetEvents();

    public void AddAttractionToEvent(Guid eventId, Guid attractionId);

    public void RemoveAttractionFromEvent(Guid eventId, Guid attractionId);

    public AttractionListResponse GetEventAttractions(Guid eventId);
}
