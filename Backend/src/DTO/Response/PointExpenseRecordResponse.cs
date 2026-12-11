namespace DTO.Response;

public record PointExpenseRecordResponse(
        DateTime Time,
        int Points,
        Guid RewardId,
        string RewardName) : PointRecordResponse(Time, Points);
