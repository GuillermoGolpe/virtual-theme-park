namespace DTO.Response;

public record AttractionListResponse(
        IEnumerable<AttractionResponse> Attractions);
