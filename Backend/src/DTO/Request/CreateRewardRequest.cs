namespace DTO.Request;

public record CreateRewardRequest(
        string Name,
        string Description,
        uint Price,
        uint Stock,
        string? RequiredLevel);
