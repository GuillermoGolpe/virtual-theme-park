namespace DTO.Request;

public record AdminCreateUserRequest(
    string Name,
    string LastName,
    string Email,
    string Password,
    bool? IsVisitor,
    bool? IsOperator,
    bool? IsAdmin,
    DateTime? DateOfBirth,
    string? MembrshipType);
