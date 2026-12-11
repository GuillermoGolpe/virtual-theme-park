using DataAccess.Repository;
using Domain;
using DTO.Request;
using DTO.Response;
using Exceptions;
using Services.Interfaces;

namespace Services;

public class AttractionService(IAttractionRepository repository) : IAttractionService
{
    public IAttractionRepository Attractions { get; } = repository;

    public Guid AddAttraction(Attraction attraction)
    {
        attraction.Id = Attractions.Add(attraction);
        Attractions.SaveChanges();
        return attraction.Id;
    }

    public bool DeleteAttraction(Guid id)
    {
        var deleted = Attractions.Delete(id);
        if(!deleted)
        {
            throw new AttractionNotFoundException($"Unable to delete attraction with id {id}");
        }

        Attractions.SaveChanges();

        return deleted;
    }

    public AttractionResponse GetAttractionResponseById(Guid id)
    {
        var attraction = GetAttractionById(id);
        return new AttractionResponse(
                attraction.Id,
                attraction.Name,
                attraction.Type.ToString(),
                attraction.MinAge,
                attraction.Capacity,
                attraction.VisitorCount,
                attraction.Description,
                attraction.Incidents.Select(i => new IncidentResponse(i.Value, i.IsMaintenance)));
    }

    public Attraction GetAttractionById(Guid id)
    {
        var attraction = Attractions.Find(id);
        if(attraction == null)
        {
            throw new AttractionNotFoundException($"Unable to find attraction with id {id}");
        }

        return attraction;
    }

    public AttractionResponse Modify(Guid id, ModifyAttractionParamsRequest request)
    {
        var attraction = GetAttractionById(id);

        if(attraction.VisitorCount > request.Capacity)
        {
            throw new InvalidAttractionConditionsException("Cannot modify attraction, actual visitor count exceeds new capacity");
        }

        var parsedAttractionType = MapStringToAttractionType(request.Type);

        attraction.Name = request.Name;
        attraction.Type = (AttractionType)parsedAttractionType!;
        attraction.MinAge = request.MinAge;
        attraction.Capacity = request.Capacity;
        attraction.Description = request.Description;

        Attractions.Update(attraction);
        Attractions.SaveChanges();

        return GetAttractionResponseById(attraction.Id);
    }

    public IEnumerable<AttractionResponse> GetAttractions(DateTime systemTime)
    {
        return Attractions.All().Select(attraction => new AttractionResponse(
            attraction.Id,
            attraction.Name,
            attraction.Type.ToString(),
            attraction.MinAge,
            attraction.Capacity,
            attraction.VisitorCount,
            attraction.Description,
            attraction.Incidents
                .Where(i => i.IsActive(systemTime))
                .Select(i => new IncidentResponse(i.Value, i.IsMaintenance))));
    }

    public Guid AddAttraction(CreateAttractionRequest attraction)
    {
        var parsedAttractionType = MapStringToAttractionType(attraction.Type);

        var newAttraction = new Attraction(
                attraction.Name,
                parsedAttractionType,
                attraction.MinAge,
                attraction.Capacity,
                attraction.Description);
        return AddAttraction(newAttraction);
    }

    public void AddIncident(Guid id, string incident, DateTime start)
    {
        var attraction = GetAttractionById(id);
        if(attraction.Incidents.Any(i => i.Value == incident))
        {
            throw new DuplicateIncidentException($"Incident ({incident}) already exists in attraction");
        }

        attraction.AddIncident(incident, start);
        Attractions.SaveChanges();
    }

    public void ConcludeIncident(Guid id, string incident, DateTime now)
    {
        var attraction = GetAttractionById(id);
        attraction.ConcludeIncident(incident, now);

        Attractions.SaveChanges();
    }

    public uint GetVisitCountById(Guid id)
    {
        var attraction = GetAttractionById(id);
        return attraction.VisitorCount;
    }

    public uint GetRemainingCapacityById(Guid id)
    {
        var attraction = GetAttractionById(id);
        return attraction.Capacity - attraction.VisitorCount;
    }

    public void AddMaintenance(Guid id, CreatePreventiveMaintenanceRequest request)
    {
        var attraction = GetAttractionById(id);
        var pm = new PreventiveMaintenance(request.Date, request.Duration, request.Description, id);
        attraction.AddMaintenance(pm);

        attraction.AddIncidentWithEnd("Mantenimiento Preventivo: " + request.Description, request.Date, request.Date.AddHours(request.Duration));

        Attractions.SaveChanges();
    }

    private AttractionType MapStringToAttractionType(string type)
    {
        if(!Enum.TryParse<AttractionType>(type, out var formattedType))
        {
            throw new InvalidAttractionConditionsException($"{type} is not a valid attraction type.");
        }

        return formattedType;
    }
}
