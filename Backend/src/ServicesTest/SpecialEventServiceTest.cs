using DataAccess;
using DataAccess.Repository;
using Domain;
using DTO.Request;
using DTO.Response;
using Exceptions;
using Microsoft.Data.Sqlite;
using Services;
using ServicesTest.Context;

namespace ServicesTest;

[TestClass]
public class SpecialEventServiceTest
{
    private SqliteConnection _connection = null!;
    private SqlContext _context = null!;
    private ISpecialEventRepository? _specialEventRepo;
    private IAttractionRepository? _attractionRepo;
    private SpecialEventService? _specialEventService;

    [TestInitialize]
    public void Setup()
    {
        (_context, _connection) = SqlContextFactory.CreateMemoryContext();
        _context.Database.EnsureCreated();
        _specialEventRepo = new SpecialEventRepository(_context);
        _attractionRepo = new AttractionRepository(_context);
        _specialEventService = new SpecialEventService(
            _specialEventRepo,
            _attractionRepo);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
        _connection.Dispose();
        _specialEventService = null;
    }

    [TestMethod]
    public void EmptyConstructor()
    {
        Assert.AreEqual(_specialEventService!.SpecialEvents.All().Count(), 0);
    }

    [TestMethod]
    public void AddSpecialEvent_ShouldBeRetrievableAfterAdding()
    {
        var specialEvent = new SpecialEvent(
            "Special Event",
            20,
            2,
            DateTime.Now);

        var newSpecialEventId = _specialEventService!.AddSpecialEvent(specialEvent);
        var foundSpecialEvent = _specialEventService.SpecialEvents.Find(se => se.Id == newSpecialEventId);

        Assert.IsNotNull(foundSpecialEvent);
    }

    [TestMethod]
    public void DeleteSpecialEvent_ShouldNotBeRetrievableAfterDeleting()
    {
        var specialEvent = new SpecialEvent(
            "Special Event",
            20,
            2,
            DateTime.Now);

        var newSpecialEventId = _specialEventService!.AddSpecialEvent(specialEvent);
        Assert.IsTrue(_specialEventService.DeleteSpecialEvent(newSpecialEventId));
    }

    [TestMethod]
    public void DeleteSpecialEvent_ShouldReturnAnExceptionWhenDeletingNonExistentSpecialEvent()
    {
        var nonExistentId = Guid.NewGuid();

        Assert.ThrowsException<SpecialEventNotFoundException>(() =>
            _specialEventService!.DeleteSpecialEvent(nonExistentId));
    }

    [TestMethod]
    public void GetSpecialEventById()
    {
        var specialEvent = new SpecialEvent(
            "Special Event",
            20,
            2,
            DateTime.Now);

        var newSpecialEventId = _specialEventService!.AddSpecialEvent(specialEvent);
        var retrievedSpecialEvent = _specialEventService.GetSpecialEventById(newSpecialEventId);
        Assert.AreEqual(newSpecialEventId, retrievedSpecialEvent.Id);
    }

    [TestMethod]
    public void GetSpecialEventById_ShouldReturnNullForNonExistentId()
    {
        var nonExistentId = Guid.NewGuid();
        Assert.ThrowsException<SpecialEventNotFoundException>(() =>
            _specialEventService!.GetSpecialEventById(nonExistentId));
    }

    [TestMethod]
    public void GetEventDTOById_GetsSpecialEvent()
    {
        var @event = new SpecialEvent("name", 10.0m, 10, DateTime.Today);
        _specialEventService!.AddSpecialEvent(@event);

        var response = _specialEventService.GetEventDTOById(@event.Id);
        Assert.IsInstanceOfType(response, typeof(GetEventResponse));
    }

    [TestMethod]
    public void GetEvents_ReturnsEmptyWhenNoSpecialEvents()
    {
        var events = _specialEventService!.GetEvents();
        Assert.AreEqual(events.Count(), 0);
    }

    [TestMethod]
    public void GetEvents_ReturnsSpecialEvents()
    {
        var event1 = new SpecialEvent("name1", 10.0m, 10, DateTime.Today);
        var event2 = new SpecialEvent("name2", 10.0m, 10, DateTime.Today);

        _specialEventService!.AddSpecialEvent(event1);
        _specialEventService!.AddSpecialEvent(event2);
        var response = _specialEventService.GetEvents();

        Assert.IsInstanceOfType(response, typeof(IEnumerable<GetEventResponse>));
    }

    [TestMethod]
    public void AddSpecialEventDTO_AddsSpecialEvent()
    {
        var eventDto = new CreateSpecialEventRequest("name", 10.0m, 10, DateTime.Today);
        _specialEventService!.AddSpecialEvent(eventDto);

        Assert.AreEqual(1, _specialEventService!.GetEvents().Count());
    }

    [TestMethod]
    public void AddAttractionToSpecialEventWorksCorrectly()
    {
        var @event = new SpecialEvent("name", 10.0m, 10, DateTime.Today);
        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");
        var eventId = _specialEventService!.AddSpecialEvent(@event);
        var attractionId = _attractionRepo!.Add(attraction);
        _attractionRepo!.SaveChanges();

        _specialEventService!.AddAttractionToEvent(eventId, attractionId);

        Assert.AreEqual(
            attractionId,
            _specialEventService!
                .GetSpecialEventById(eventId)
                .Attractions.First().Id);
    }

    [TestMethod]
    public void AddAttractionToSpecialEventThrowsOnDuplicateAttraction()
    {
        var @event = new SpecialEvent("name", 10.0m, 10, DateTime.Today);
        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");
        var eventId = _specialEventService!.AddSpecialEvent(@event);
        var attractionId = _attractionRepo!.Add(attraction);
        _attractionRepo!.SaveChanges();

        _specialEventService!.AddAttractionToEvent(eventId, attractionId);

        Assert.ThrowsException<AttractionUnavailableException>(() =>
            _specialEventService!.AddAttractionToEvent(eventId, attractionId));
    }

    [TestMethod]
    public void AddAttractionToSpecialEventThrowsOnInvalidAttraction()
    {
        var @event = new SpecialEvent("name", 10.0m, 10, DateTime.Today);
        var eventId = _specialEventService!.AddSpecialEvent(@event);

        Assert.ThrowsException<AttractionNotFoundException>(() =>
            _specialEventService!.AddAttractionToEvent(eventId, Guid.NewGuid()));
    }

    [TestMethod]
    public void DeleteAttractionFromSpecialEventWorksCorrectly()
    {
        var @event = new SpecialEvent("name", 10.0m, 10, DateTime.Today);
        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");
        var eventId = _specialEventService!.AddSpecialEvent(@event);
        var attractionId = _attractionRepo!.Add(attraction);
        _attractionRepo!.SaveChanges();

        _specialEventService!.AddAttractionToEvent(eventId, attractionId);
        _specialEventService!.RemoveAttractionFromEvent(eventId, attractionId);

        Assert.IsFalse(_specialEventService!
            .GetSpecialEventById(eventId)
            .Attractions.Any());
    }

    [TestMethod]
    public void DeleteAttractionFromSpecialEventThrowsIfTheAttractionDoesNotExist()
    {
        var @event = new SpecialEvent("name", 10.0m, 10, DateTime.Today);
        var eventId = _specialEventService!.AddSpecialEvent(@event);
        var attractionId = Guid.NewGuid();

        Assert.ThrowsException<AttractionNotFoundException>(() =>
            _specialEventService!.RemoveAttractionFromEvent(eventId, attractionId));
    }

    [TestMethod]
    public void DeleteAttractionFromSpecialEventThrowsIfTheAttractionIsNotPresent()
    {
        var @event = new SpecialEvent("name", 10.0m, 10, DateTime.Today);
        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");
        var eventId = _specialEventService!.AddSpecialEvent(@event);
        var attractionId = _attractionRepo!.Add(attraction);
        _attractionRepo!.SaveChanges();

        Assert.ThrowsException<AttractionUnavailableException>(() =>
            _specialEventService!.RemoveAttractionFromEvent(eventId, attractionId));
    }

    [TestMethod]
    public void GetEventAttractionsReturnsOneElementListOfAttractionIds()
    {
        var @event = new SpecialEvent("name", 10.0m, 10, DateTime.Today);
        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");
        @event.AddAttraction(attraction);
        var eventId = _specialEventService!.AddSpecialEvent(@event);

        Assert.AreEqual(
            _specialEventService!
                .GetEventAttractions(eventId).Attractions.Count(),
            1);
    }

    [TestMethod]
    public void AddAttractionToSpecialEvent_IfAttractionHasMaintenance_Throws()
    {
        var @event = new SpecialEvent("name", 10.0m, 10, DateTime.Today);
        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");

        var eventId = _specialEventService!.AddSpecialEvent(@event);
        var attractionId = _attractionRepo!.Add(attraction);
        _attractionRepo!.SaveChanges();
        var pm = new PreventiveMaintenance(DateTime.Today.AddHours(3), 4, "description", attractionId);
        attraction.AddMaintenance(pm);

        Assert.ThrowsException<AttractionUnavailableException>(() => _specialEventService!.AddAttractionToEvent(eventId, attractionId));
    }

    [TestMethod]
    public void AddAttractionToSpecialEvent_ShouldSucceed_WhenMaintenanceDoesNotConflict()
    {
        var eventDate = DateTime.Today.AddHours(10);
        var @event = new SpecialEvent("Morning Event", 10.0m, 10, eventDate);

        var attraction = new Attraction(
            "Test Ride",
            AttractionType.Rollercoaster,
            8,
            16,
            "Safe ride.");

        var eventId = _specialEventService!.AddSpecialEvent(@event);
        var attractionId = _attractionRepo!.Add(attraction);
        _attractionRepo!.SaveChanges();

        var pm = new PreventiveMaintenance(eventDate.AddHours(6), 2, "Evening Check", attractionId);
        attraction.AddMaintenance(pm);

        _specialEventService!.AddAttractionToEvent(eventId, attractionId);

        var retrievedEvent = _specialEventService.GetSpecialEventById(eventId);
        Assert.IsTrue(retrievedEvent.Attractions.Any(a => a.Id == attractionId));
    }

    [TestMethod]
    public void AddAttractionToSpecialEvent_ShouldIgnoreMaintenanceWithNullStartDate()
    {
        var @event = new SpecialEvent("Any Event", 10.0m, 10, DateTime.Today);
        var attraction = new Attraction(
            "Test Ride",
            AttractionType.Rollercoaster,
            8,
            16,
            "Safe ride.");

        var eventId = _specialEventService!.AddSpecialEvent(@event);
        var attractionId = _attractionRepo!.Add(attraction);
        _attractionRepo!.SaveChanges();

        var pm = new PreventiveMaintenance(DateTime.Today, 2, "Pending Check", attractionId);

        var backingField = typeof(PreventiveMaintenance).GetField("<StartDate>k__BackingField",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);

        if(backingField != null)
        {
            backingField.SetValue(pm, null);
        }
        else
        {
            Assert.Inconclusive("No se pudo forzar StartDate a null para la prueba.");
        }

        attraction.AddMaintenance(pm);

        _specialEventService!.AddAttractionToEvent(eventId, attractionId);

        var retrievedEvent = _specialEventService.GetSpecialEventById(eventId);
        Assert.IsTrue(retrievedEvent.Attractions.Any(a => a.Id == attractionId));
    }

    [TestMethod]
    public void GetEventAttractions_ShouldMapIncidentsInsideAttractions()
    {
        var @event = new SpecialEvent("Incident Test Event", 10.0m, 100, DateTime.Today);
        var attraction = new Attraction(
            "Broken Ride",
            AttractionType.Rollercoaster,
            10,
            20,
            "Has issues");

        var eventId = _specialEventService!.AddSpecialEvent(@event);
        var attractionId = _attractionRepo!.Add(attraction);
        _attractionRepo!.SaveChanges();

        _specialEventService.AddAttractionToEvent(eventId, attractionId);

        var tempAttractionService = new AttractionService(_attractionRepo);
        var incidentDesc = "Power failure";
        tempAttractionService.AddIncident(attractionId, incidentDesc, DateTime.Today);

        var response = _specialEventService.GetEventAttractions(eventId);

        var attractionDto = response.Attractions.First();
        Assert.IsTrue(attractionDto.ActiveIncidents.Any());
        Assert.IsFalse(attractionDto.ActiveIncidents.First().IsMaintenance);
    }
}
