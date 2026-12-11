namespace DTO.Response;

public record GetRewardResponse(
        Guid Id,
        string Name,
        string Description,
        uint Price,
        uint Stock,
        string? RequiredLevel);
