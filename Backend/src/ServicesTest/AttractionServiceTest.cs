using DataAccess;
using DataAccess.Repository;
using Domain;
using DTO.Request;
using Exceptions;
using Microsoft.Data.Sqlite;
using Services;
using ServicesTest.Context;

namespace ServicesTest;

[TestClass]
public class AttractionServiceTest
{
    private SqliteConnection _connection = null!;
    private SqlContext _context = null!;
    private IAttractionRepository? _attractionRepo;
    private AttractionService? _attractionService;

    [TestInitialize]
    public void Setup()
    {
        (_context, _connection) = SqlContextFactory.CreateMemoryContext();
        _context.Database.EnsureCreated();
        _attractionRepo = new AttractionRepository(_context);
        _attractionService = new AttractionService(_attractionRepo);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
        _connection.Dispose();
        _attractionService = null;
    }

    [TestMethod]
    public void EmptyConstructor()
    {
        Assert.AreEqual(_attractionService!.Attractions.All().Count(), 0);
    }

    [TestMethod]
    public void AddAttraction_ShouldBeRetrievableAfterAdding()
    {
        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");

        var newAttractionId = _attractionService!.AddAttraction(attraction);
        var foundAttraction = _attractionService.Attractions.Find(att => att.Id == newAttractionId);

        Assert.IsNotNull(foundAttraction);
    }

    [TestMethod]
    public void DeleteAttraction_ShouldNotBeRetrievableAfterDeleting()
    {
        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");

        var newAttractionId = _attractionService!.AddAttraction(attraction);
        Assert.IsTrue(_attractionService.DeleteAttraction(newAttractionId));
    }

    [TestMethod]
    public void DeleteAttraction_ShouldReturnFalseWhenDeletingNonExistentAttraction()
    {
        var nonExistentId = Guid.NewGuid();

        Assert.ThrowsException<AttractionNotFoundException>(() => _attractionService!.DeleteAttraction(nonExistentId));
    }

    [TestMethod]
    public void GetAttractionById()
    {
        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");

        var id = _attractionService!.AddAttraction(attraction);
        var retrievedAttraction = _attractionService.GetAttractionById(id);
        Assert.AreEqual(id, retrievedAttraction.Id);
    }

    [TestMethod]
    public void GetAttractionById_ShouldReturnNullForNonExistentId()
    {
        var nonExistentId = Guid.NewGuid();
        Assert.ThrowsException<AttractionNotFoundException>(() => _attractionService!.GetAttractionById(nonExistentId));
    }

    [TestMethod]
    public void ModifyAttraction_ShouldBeUpdatedAfterModification()
    {
        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");

        var id = _attractionService!.AddAttraction(attraction);
        var att = _attractionService.GetAttractionById(id);

        var newName = "Updated Test";
        var newType = "Show";
        uint newMinAge = 12;
        uint newCapacity = 32;
        var newDescription = "Updated description.";

        var attrParams = new ModifyAttractionParamsRequest(
            newName,
            newType,
            newMinAge,
            newCapacity,
            newDescription);

        _attractionService.Modify(id, attrParams);

        Assert.AreEqual(newName, att.Name);
        Assert.AreEqual(newType, att.Type.ToString());
        Assert.AreEqual(newMinAge, att.MinAge);
        Assert.AreEqual(newCapacity, att.Capacity);
        Assert.AreEqual(newDescription, att.Description);
    }

    [TestMethod]
    public void ModifyAttraction_ShouldThrowWhenAttractionTypeIsInvalid()
    {
        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");

        var id = _attractionService!.AddAttraction(attraction);
        var att = _attractionService.GetAttractionById(id);

        var newName = "Updated Test";
        var newType = "InvalidType";
        uint newMinAge = 12;
        uint newCapacity = 8;
        var newDescription = "Updated description.";

        var attrParams = new ModifyAttractionParamsRequest(
            newName,
            newType,
            newMinAge,
            newCapacity,
            newDescription);

        Assert.ThrowsException<InvalidAttractionConditionsException>(() =>
                _attractionService.Modify(id, attrParams));
    }

    [TestMethod]
    public void ModifyAttraction_ShouldThrowWhenNewCapacityIsNotEnough()
    {
        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");
        attraction.VisitorCount++;

        var id = _attractionService!.AddAttraction(attraction);
        var att = _attractionService.GetAttractionById(id);

        var newName = "Updated Test";
        var newType = "Show";
        uint newMinAge = 12;
        uint newCapacity = 0;
        var newDescription = "Updated description.";

        var attrParams = new ModifyAttractionParamsRequest(
            newName,
            newType,
            newMinAge,
            newCapacity,
            newDescription);

        Assert.ThrowsException<InvalidAttractionConditionsException>(() =>
                _attractionService.Modify(id, attrParams));
    }

    [TestMethod]
    public void GetAttractions_ReturnsEmptyWhenNoAttractions()
    {
        var attractions = _attractionService!.GetAttractions(DateTime.Now);
        Assert.AreEqual(0, attractions.Count());
    }

    [TestMethod]
    public void GetAttractions_ReturnsAllAddedAttractions()
    {
        var attraction1 = new Attraction(
            "Test1",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description 1.");
        var attraction2 = new Attraction(
            "Test2",
            AttractionType.Show,
            5,
            50,
            "Test description 2.");

        _attractionService!.AddAttraction(attraction1);
        _attractionService.AddAttraction(attraction2);

        var attractions = _attractionService.GetAttractions(DateTime.Now).ToList();
        Assert.AreEqual(2, attractions.Count);
        Assert.IsTrue(attractions.Any(a => a.Name == "Test1"));
        Assert.IsTrue(attractions.Any(a => a.Name == "Test2"));
    }

    [TestMethod]
    public void AddingAttractionViaDTO_ShouldAddAttraction()
    {
        var attractionDTO = new CreateAttractionRequest("name", "Rollercoaster", 10, 10, "description");
        _attractionService!.AddAttraction(attractionDTO);

        Assert.AreEqual(1, _attractionService!.GetAttractions(DateTime.Now).Count());
    }

    [TestMethod]
    public void AddingAttractionViaDTOWithInvalidType_ShouldThrow()
    {
        var attractionDTO = new CreateAttractionRequest(
                "name",
                "invalid type",
                10,
                10,
                "description");
        Assert.ThrowsException<InvalidAttractionConditionsException>(() =>
                _attractionService!.AddAttraction(attractionDTO));
    }

    [TestMethod]
    public void PossibleToAddIncidentToAAttraction()
    {
        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");

        var id = _attractionService!.AddAttraction(attraction);

        var incident = "fuera de servicio";
        _attractionService.AddIncident(id, incident, DateTime.Today);
        Assert.AreEqual(incident, attraction.Incidents[0].Value);
    }

    [TestMethod]
    public void AddingDuplicateIncidentToAttractionThrows()
    {
        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");

        var id = _attractionService!.AddAttraction(attraction);

        var incident = "fuera de servicio";
        _attractionService.AddIncident(id, incident, DateTime.Today);
        Assert.ThrowsException<DuplicateIncidentException>(() =>
                _attractionService.AddIncident(id, incident, DateTime.Today));
        Assert.AreEqual(incident, attraction.Incidents[0].Value);
    }

    [TestMethod]
    public void PossibleToDeleteAnIncident()
    {
        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");

        var id = _attractionService!.AddAttraction(attraction);
        var incident = "fuera de servicio";

        _attractionService.AddIncident(id, incident, DateTime.Today);
        _attractionService.ConcludeIncident(id, incident, DateTime.Today.AddDays(1));

        Assert.AreEqual(0, attraction.Incidents.Where(i => i.Finish == null).Count());
    }

    [TestMethod]
    public void GetVisitCountById()
    {
        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");

        var id = _attractionService!.AddAttraction(attraction);
        const uint c = 1;
        attraction.VisitorCount = 1;
        Assert.AreEqual(_attractionService!.GetVisitCountById(id), c);
    }

    [TestMethod]
    public void GetRemainingCapacityById()
    {
        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");

        var id = _attractionService!.AddAttraction(attraction);
        const uint c = 15;
        attraction.VisitorCount = 1;
        Assert.AreEqual(_attractionService!.GetRemainingCapacityById(id), c);
    }

    [TestMethod]
    public void AddMaintenanceShouldPersist()
    {
        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");

        var id = _attractionService!.AddAttraction(attraction);
        var pm = new CreatePreventiveMaintenanceRequest(DateTime.Today, 10, "desc");

        _attractionService.AddMaintenance(id, pm);

        var updatedAttraction = _attractionService.GetAttractionById(id);

        Assert.AreEqual(1, updatedAttraction.Maintenances.Count);
    }

    [TestMethod]
    public void AddMaintenanceShouldCreateTemporalIncident()
    {
        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");

        var id = _attractionService!.AddAttraction(attraction);
        var pm = new CreatePreventiveMaintenanceRequest(DateTime.Today, 10, "desc");

        _attractionService.AddMaintenance(id, pm);

        var updatedAttraction = _attractionService.GetAttractionById(id);

        Assert.AreEqual(1, updatedAttraction.Incidents.Count);
    }

    [TestMethod]
    public void GetAttractionResponseById_ShouldReturnCorrectDtoWithIncidents()
    {
        var attraction = new Attraction(
            "DTO Test Ride",
            AttractionType.Simulator,
            10,
            20,
            "Testing DTO mapping.");

        var id = _attractionService!.AddAttraction(attraction);

        var incidentDescription = "Sensor glitch";
        _attractionService.AddIncident(id, incidentDescription, DateTime.Today);

        var response = _attractionService.GetAttractionResponseById(id);

        Assert.AreEqual(1, response.ActiveIncidents.Count());
    }

    [TestMethod]
    public void GetAttractions_ShouldReturnMappedDtosWithOnlyActiveIncidents()
    {
        var systemTime = new DateTime(2025, 9, 2, 14, 0, 0);

        var attraction = new Attraction(
            "Haunted House",
            AttractionType.Rollercoaster,
            12,
            10,
            "Spooky experience");

        var id = _attractionService!.AddAttraction(attraction);

        var activeIncidentDesc = "Ghost loose";
        _attractionService.AddIncident(id, activeIncidentDesc, systemTime.AddHours(-1));

        var solvedIncidentDesc = "Broken door";
        _attractionService.AddIncident(id, solvedIncidentDesc, systemTime.AddHours(-5));
        _attractionService.ConcludeIncident(id, solvedIncidentDesc, systemTime.AddHours(-2));

        var results = _attractionService.GetAttractions(systemTime).ToList();

        Assert.AreEqual(1, results.Count);
        var dto = results.First();

        Assert.IsNotNull(dto.ActiveIncidents);
        Assert.AreEqual(1, dto.ActiveIncidents.Count(), "Debería haber solo 1 incidente activo.");
    }
}
