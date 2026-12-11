namespace DTO.Request;

public record CreateVisitorRequest(
    string Name,
    string LastName,
    string Email,
    string Password,
    DateTime DateOfBirth);
