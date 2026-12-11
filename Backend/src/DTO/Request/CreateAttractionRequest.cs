namespace DTO.Request;

public record CreateAttractionRequest(
    string Name,
    string Type,
    uint MinAge,
    uint Capacity,
    string Description);
