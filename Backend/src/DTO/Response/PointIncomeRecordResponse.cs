namespace DTO.Response;

public record PointIncomeRecordResponse(
        DateTime Time,
        int Points,
        Guid AttractionId,
        string AttractionName,
        Guid? SpecialEventId,
        string? SpecialEventName,
        string ActiveStrategy) : PointRecordResponse(Time, Points);
