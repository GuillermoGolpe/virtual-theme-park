namespace DTO.Response;

public record GetEventResponse(
    Guid Id,
    string Name,
    decimal AdditionalCost,
    int Capacity,
    DateTime Date);
