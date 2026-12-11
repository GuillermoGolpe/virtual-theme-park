namespace DTO.Request;

public record ModifyUserRequest(
        string FirstName,
        string LastName,
        string Password,
        DateTime? BirthDate);
