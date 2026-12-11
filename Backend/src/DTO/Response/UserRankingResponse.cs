namespace DTO.Response;

public record UserRankingResponse(
        string FirstName,
        string LastName,
        string Email,
        int Points);
