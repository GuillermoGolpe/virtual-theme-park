namespace DTO.Request;

public record ModifyAttractionParamsRequest(
    string Name,
    string Type,
    uint MinAge,
    uint Capacity,
    string Description);
