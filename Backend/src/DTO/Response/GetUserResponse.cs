namespace DTO.Response;

public record GetUserResponse(
    Guid Id,
    Guid Nfc,
    string Email,
    string FirstName,
    string LastName,
    bool IsVisitor,
    bool IsOperator,
    bool IsAdmin,
    VisitorProfileResponse? VisitorProfile);

public record VisitorProfileResponse(
        Guid Id,
        DateTime? BirthDate,
        string Membership,
        Guid? CurrentAttractionId,
        uint TotalPoints);
