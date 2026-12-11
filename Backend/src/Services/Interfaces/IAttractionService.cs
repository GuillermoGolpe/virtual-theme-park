using DTO.Request;
using DTO.Response;

namespace Services.Interfaces;

public interface IAttractionService
{
    Guid AddAttraction(CreateAttractionRequest attraction);

    bool DeleteAttraction(Guid id);

    AttractionResponse GetAttractionResponseById(Guid id);

    AttractionResponse Modify(Guid id, ModifyAttractionParamsRequest request);

    IEnumerable<AttractionResponse> GetAttractions(DateTime systemTime);

    void AddIncident(Guid id, string incident, DateTime start);

    void ConcludeIncident(Guid id, string incident, DateTime now);

    public void AddMaintenance(Guid id, CreatePreventiveMaintenanceRequest request);
}
