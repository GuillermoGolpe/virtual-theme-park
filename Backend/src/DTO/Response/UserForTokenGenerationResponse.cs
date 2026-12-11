namespace DTO.Response;

public record UserForTokenGenerationResponse(
    Guid Id,
    string Email,
    bool IsVisitor,
    bool IsOperator,
    bool IsAdmin);
