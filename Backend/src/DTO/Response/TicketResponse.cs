namespace DTO.Response;

public record TicketResponse(
    Guid QRCode,
    DateTime VisitDate,
    string? EventName);
