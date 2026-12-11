using Exceptions;

namespace Domain;

public class Attraction(
        string name,
        AttractionType type,
        uint minAge,
        uint capacity,
        string description) : IBaseEntity
{
    public Guid Id { get; set; } = Guid.Empty;
    public string Name { get; set; } = name;
    public AttractionType Type { get; set; } = type;
    public uint MinAge { get; set; } = minAge;
    public uint Capacity { get; set; } = capacity;
    public uint VisitorCount { get; set; } = 0;
    public string? Description { get; set; } = description;
    public List<Incident> Incidents { get; } = [];
    public List<PreventiveMaintenance> Maintenances { get; } = [];

    public void AddIncident(string incident, DateTime start)
    {
        AssertIfIncidentIsInvalid(incident);

        Incidents.Add(new Incident(Id, incident, start, false));
    }

    public void AddIncidentWithEnd(string incident, DateTime start, DateTime end)
    {
        AssertIfIncidentIsInvalid(incident);

        var incidentWithEnd = new Incident(Id, incident, start, true);
        incidentWithEnd.Finish = end;
        Incidents.Add(incidentWithEnd);
    }

    public void ConcludeIncident(string incident, DateTime now)
    {
        var activeIncidents = Incidents.Where(i =>
                i.Value == incident
                && i.Finish == null)
            .ToList();
        if(!activeIncidents.Any())
        {
            throw new IncidentNotFoundException($"Active incident ({incident}) not found in this attraction.");
        }

        foreach(var i in activeIncidents)
        {
            i.Finish = now;
        }
    }

    public void AddMaintenance(PreventiveMaintenance request)
    {
        Maintenances.Add(request);
    }

    private void AssertIfIncidentIsInvalid(string incident)
    {
        if(incident.Trim().Length == 0)
        {
            throw new NullIncidentException("Empty incident Name");
        }
    }
}
