namespace DTO.Response;

public record GetUserPersonalProfileResponse(
    Guid Id,
    Guid Nfc,
    string Email,
    string FirstName,
    string LastName,
    string Password,
    bool IsVisitor,
    bool IsOperator,
    bool IsAdmin,
    VisitorProfileResponse? VisitorProfile);
