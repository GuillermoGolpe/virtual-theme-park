namespace DTO.Request;

public record CreateSpecialEventRequest(
    string Name,
    decimal AdditionalCost,
    int Capacity,
    DateTime Date);
