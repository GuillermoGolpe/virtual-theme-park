namespace DTO.Response;

public record AttractionResponse(
    Guid Id,
    string Name,
    string Type,
    uint MinAge,
    uint Capacity,
    uint VisitorCount,
    string? Description,
    IEnumerable<IncidentResponse> ActiveIncidents);

public record IncidentResponse(string Description, bool IsMaintenance);
