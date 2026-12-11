namespace DTO.Request;

public record BuyTicketRequest(
        DateTime TicketDate,
        Guid? SpecialEventId = null);
