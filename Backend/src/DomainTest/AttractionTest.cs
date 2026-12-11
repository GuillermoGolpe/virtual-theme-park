using Domain;
using Exceptions;

namespace DomainTest;
[TestClass]
public class AttractionTest
{
    [TestMethod]
    public void BasicConstructor()
    {
        var attraction = new Attraction(
                "name",
                AttractionType.Rollercoaster,
                18,
                100,
                "description");

        Assert.AreEqual(attraction.Id, Guid.Empty);
        Assert.AreEqual(attraction.Name, "name");
        Assert.AreEqual(attraction.Type, AttractionType.Rollercoaster);
        Assert.AreEqual(attraction.MinAge, 18u);
        Assert.AreEqual(attraction.Capacity, 100u);
    }

    [TestMethod]
    public void HasListOfIncidents()
    {
        var attraction = new Attraction(
            "name",
            AttractionType.Rollercoaster,
            18,
            100,
            "description");

        Assert.AreEqual(0, attraction.Incidents.Count);
    }

    [TestMethod]
    public void PossibleToAddIncident()
    {
        var attraction = new Attraction(
            "name",
            AttractionType.Rollercoaster,
            18,
            100,
            "description");

        var incident = "fuera de servicio";
        attraction.AddIncident(incident, DateTime.Today);
        Assert.AreEqual(incident, attraction.Incidents[0].Value);
    }

    [TestMethod]
    public void PossibleToAddIncidentWithEnd()
    {
        var attraction = new Attraction(
            "name",
            AttractionType.Rollercoaster,
            18,
            100,
            "description");

        var incident = "fuera de servicio";
        attraction.AddIncidentWithEnd(incident, DateTime.Today, DateTime.Today.AddHours(1));
        Assert.AreEqual(incident, attraction.Incidents[0].Value);
    }

    [TestMethod]
    public void AddAEmptyStringThrowsException()
    {
        var attraction = new Attraction(
            "name",
            AttractionType.Rollercoaster,
            18,
            100,
            "description");

        var incident = string.Empty;
        Assert.ThrowsException<NullIncidentException>(() => attraction.AddIncident(incident, DateTime.Today));
    }

    [TestMethod]
    public void PossibleToDeleteAnIncident()
    {
        var attraction = new Attraction(
            "name",
            AttractionType.Rollercoaster,
            18,
            100,
            "description");

        var incident = "fuera de servicio";
        attraction.AddIncident(incident, DateTime.Today);
        attraction.ConcludeIncident(incident, DateTime.Today.AddDays(1));

        Assert.IsTrue(attraction.Incidents.All(i => i.Finish != null));
    }

    [TestMethod]
    public void ConcludeIncident_ThrowsException_WhenIncidentNotFound()
    {
        var attraction = new Attraction(
            "name",
            AttractionType.Rollercoaster,
            18, 100, "description");

        var nonExistentIncident = "test";
        var now = DateTime.Today;

        Assert.ThrowsException<IncidentNotFoundException>(() =>
        {
            attraction.ConcludeIncident(nonExistentIncident, now);
        });
    }

    [TestMethod]
    public void ConcludeIncident_ThrowsException_WhenIncidentAlreadyConcluded()
    {
        var attraction = new Attraction(
            "name",
            AttractionType.Rollercoaster,
            18,
            100,
            "description");

        var incident = "fuera de servicio";
        attraction.AddIncident(incident, DateTime.Today);
        attraction.ConcludeIncident(incident, DateTime.Today.AddDays(1));

        Assert.ThrowsException<IncidentNotFoundException>(() =>
        {
            attraction.ConcludeIncident(incident, DateTime.Today);
        });
    }

    [TestMethod]
    public void AddPreventiveMaintenanceShouldGrowList()
    {
        var attraction = new Attraction(
            "name",
            AttractionType.Rollercoaster,
            18, 100, "description");
        var request = new PreventiveMaintenance(DateTime.Today, 10, "description", Guid.Empty);
        attraction.AddMaintenance(request);
        Assert.AreEqual(1, attraction.Maintenances.Count);
    }

    [TestMethod]
    public void AddIncidentWithEnd_ThrowsException_WhenIncidentIsEmpty()
    {
        var attraction = new Attraction(
            "name",
            AttractionType.Rollercoaster,
            18, 100, "description");
        var incident = string.Empty;

        Assert.ThrowsException<NullIncidentException>(() =>
            attraction.AddIncidentWithEnd(incident, DateTime.Today, DateTime.Today.AddHours(1)));
    }

    [TestMethod]
    public void AddIncidentWithEnd_ThrowsException_WhenIncidentIsWhitespace()
    {
        var attraction = new Attraction(
            "name",
            AttractionType.Rollercoaster,
            18, 100, "description");
        var incident = "    ";

        Assert.ThrowsException<NullIncidentException>(() =>
            attraction.AddIncidentWithEnd(incident, DateTime.Today, DateTime.Today.AddHours(1)));
    }
}
