namespace DTO.Request;

public record CreatePreventiveMaintenanceRequest(DateTime Date, uint Duration, string Description);
