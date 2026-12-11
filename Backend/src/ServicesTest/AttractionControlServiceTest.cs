using DataAccess;
using DataAccess.Repository;
using Domain;
using DTO.Request;
using Exceptions;
using Microsoft.Data.Sqlite;
using Moq;
using Services;
using Services.Interfaces;
using ServicesTest.Context;

namespace ServicesTest;

[TestClass]
public class AttractionControlServiceTest
{
    private SqliteConnection _connection = null!;
    private SqlContext _context = null!;

    private IUserRepository? _userRepo;
    private IAttractionEntryRecordRepository? _entryRecordRepo;
    private IAttractionRepository? _attractionRepo;
    private ISpecialEventRepository? _specialEventRepo;

    private UserService? _userService;
    private AttractionService? _attractionService;
    private AttractionControlService? _attractionControlService;
    private ScoringService? _scoringService;
    private Mock<IStrategyPluginLoader>? _mockPluginLoader;

    [TestInitialize]
    public void Setup()
    {
        (_context, _connection) = SqlContextFactory.CreateMemoryContext();
        _context.Database.EnsureCreated();

        _userRepo = new UserRepository(_context);
        _entryRecordRepo = new AttractionEntryRecordRepository(_context);
        _attractionRepo = new AttractionRepository(_context);
        _specialEventRepo = new SpecialEventRepository(_context);

        var strategies = new List<IScoringStrategy>
        {
            new AttractionTypeScoringStrategy(),
            new ComboScoringStrategy(),
            new SpecialEventScoringStrategy()
        };

        _mockPluginLoader = new Mock<IStrategyPluginLoader>();
        _mockPluginLoader.Setup(loader => loader.GetStrategies())
            .Returns(Enumerable.Empty<IScoringStrategy>());

        _scoringService = new ScoringService(strategies, _mockPluginLoader.Object);

        _userService = new UserService(_userRepo, _entryRecordRepo, _scoringService);
        Assert.IsNotNull(_userService);

        _attractionService = new AttractionService(_attractionRepo);
        Assert.IsNotNull(_attractionRepo);

        _attractionControlService = new AttractionControlService(
                _userRepo,
                _entryRecordRepo,
                _attractionRepo,
                _specialEventRepo);
        Assert.IsNotNull(_attractionControlService);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
        _connection.Dispose();

        _attractionControlService = null;
    }

    [TestMethod]
    public void GetVisitorIntoAttractionWithTicketCreatesValidEntryRecord()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        var userId = _userService!.AddUser(user);
        user.VisitorProfile!.BirthDate = DateTime.Today.AddYears(-20);
        _attractionControlService!.BuyTicket(userId, DateTime.Today);
        var ticket = user.VisitorProfile!.Tickets.First();

        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");
        var attractionId = _attractionService!.AddAttraction(attraction);

        _attractionControlService.GetIntoAttractionWithTicket(
                ticket.QRCode,
                attractionId,
                DateTime.Today);

        Assert.AreEqual(_entryRecordRepo!.All().Count(), 1);
        Assert.IsNotNull(_entryRecordRepo!.Find(r =>
                    r.User!.Id == userId &&
                    r.Attraction!.Id == attractionId &&
                    r.DateTime == DateTime.Today));
    }

    [TestMethod]
    public void GetNonVisitorIntoAttractionWithTicketThrows()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        var userId = _userService!.AddUser(user);
        user.VisitorProfile!.BirthDate = DateTime.Today.AddYears(-20);
        _attractionControlService!.BuyTicket(userId, DateTime.Today);
        var ticket = user.VisitorProfile!.Tickets.First();

        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");
        var attractionId = _attractionService!.AddAttraction(attraction);

        user.IsVisitor = false;

        Assert.ThrowsException<TicketNotFoundException>(() =>
        {
            _attractionControlService.GetIntoAttractionWithTicket(
                    ticket.QRCode,
                    attractionId,
                    DateTime.Today);
        });
    }

    [TestMethod]
    public void GetVisitorIntoAttractionCreatesValidEntryRecord()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        var userId = _userService!.AddUser(user);
        _attractionControlService!.BuyTicket(userId, DateTime.Today);
        var ticket = user.VisitorProfile!.Tickets.First();
        user.VisitorProfile!.BirthDate = DateTime.Today.AddYears(-20);

        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");
        var attractionId = _attractionService!.AddAttraction(attraction);

        _attractionControlService.GetIntoAttraction(
                user,
                ticket,
                attraction,
                DateTime.Today);

        Assert.AreEqual(_entryRecordRepo!.All().Count(), 1);
        Assert.IsNotNull(_entryRecordRepo!.Find(r =>
                    r.User!.Id == userId &&
                    r.Attraction!.Id == attractionId &&
                    r.DateTime == DateTime.Today));
    }

    [TestMethod]
    public void GetNonVisitorIntoAttractionThrows()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        var userId = _userService!.AddUser(user);

        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");
        var attractionId = _attractionService!.AddAttraction(attraction);

        Assert.ThrowsException<InvalidRoleException>(() =>
                {
                    _attractionControlService!.GetIntoAttraction(
                        user,
                        new Ticket(DateTime.Today),
                        attraction,
                        DateTime.Today);
                });
    }

    [TestMethod]
    public void GetVisitorIntoAttractionTwiceThrows()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        var userId = _userService!.AddUser(user);
        _attractionControlService!.BuyTicket(userId, DateTime.Today);
        var ticket = user.VisitorProfile!.Tickets.First();
        user.VisitorProfile!.BirthDate = DateTime.Today.AddYears(-20);

        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");
        var attractionId = _attractionService!.AddAttraction(attraction);

        _attractionControlService.GetIntoAttraction(
            user,
            ticket,
            attraction,
            DateTime.Today);

        Assert.ThrowsException<InvalidVisitorConditionsException>(() =>
                {
                    _attractionControlService.GetIntoAttraction(
                        user,
                        ticket,
                        attraction,
                        DateTime.Today);
                });
    }

    [TestMethod]
    public void GetVisitorIntoAttractionChangesVisitorProfileState()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        var userId = _userService!.AddUser(user);
        _attractionControlService!.BuyTicket(userId, DateTime.Today);
        var ticket = user.VisitorProfile!.Tickets.First();
        user.VisitorProfile!.BirthDate = DateTime.Today.AddYears(-20);

        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");
        _ = _attractionService!.AddAttraction(attraction);

        _attractionControlService.GetIntoAttraction(
                user,
                ticket,
                attraction,
                DateTime.Today);

        Assert.IsNotNull(user.VisitorProfile!.CurrentAttraction);
    }

    [TestMethod]
    public void RemoveVisitorFromAttractionChangesVisitorProfileState()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        var userId = _userService!.AddUser(user);
        _attractionControlService!.BuyTicket(userId, DateTime.Today);
        var ticket = user.VisitorProfile!.Tickets.First();
        user.VisitorProfile!.BirthDate = DateTime.Today.AddYears(-20);

        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");
        var attractionId = _attractionService!.AddAttraction(attraction);

        _attractionControlService.GetIntoAttraction(
                user,
                ticket,
                attraction,
                DateTime.Today);

        _attractionControlService!.LeaveAttraction(user.Nfc, attractionId);

        Assert.IsNull(user.VisitorProfile!.CurrentAttraction);
    }

    [TestMethod]
    public void RemoveNonVisitorFromAttractionThrows()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        var userId = _userService!.AddUser(user);

        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");
        var attractionId = _attractionService!.AddAttraction(attraction);

        Assert.AreNotEqual(user.Nfc, Guid.Empty);

        Assert.ThrowsException<InvalidRoleException>(() =>
                {
                    _attractionControlService!.LeaveAttraction(
                            user.Nfc,
                            attractionId);
                });
    }

    [TestMethod]
    public void RemoveVisitorFromInvalidAttractionThrows()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        var userId = _userService!.AddUser(user);

        var attractionId = Guid.NewGuid();

        Assert.ThrowsException<AttractionNotFoundException>(() =>
                {
                    _attractionControlService!.LeaveAttraction(
                            user.Nfc,
                            attractionId);
                });
    }

    [TestMethod]
    public void RemoveInvalidUserFromAttractionThrows()
    {
        var userNfc = Guid.NewGuid();

        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");
        var attractionId = _attractionService!.AddAttraction(attraction);

        Assert.ThrowsException<UserNotFoundException>(() =>
                {
                    _attractionControlService!.LeaveAttraction(
                            userNfc,
                            attractionId);
                });
    }

    [TestMethod]
    public void RemoveVisitorThatIsNotInAttractionFromAttractionThrows()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        var userId = _userService!.AddUser(user);

        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");
        var attractionId = _attractionService!.AddAttraction(attraction);

        Assert.ThrowsException<InvalidVisitorConditionsException>(() =>
                {
                    _attractionControlService!.LeaveAttraction(
                            user.Nfc,
                            attractionId);
                });
    }

    [TestMethod]
    public void RemoveVisitorThatIsNotInSelectedAttractionFromAttractionThrows()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        var userId = _userService!.AddUser(user);
        _attractionControlService!.BuyTicket(userId, DateTime.Today);
        var ticket = user.VisitorProfile!.Tickets.First();
        user.VisitorProfile!.BirthDate = DateTime.Today.AddYears(-20);

        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");
        var attractionId = _attractionService!.AddAttraction(attraction);

        var attraction2 = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");
        var attractionId2 = _attractionService!.AddAttraction(attraction2);

        _attractionControlService!.GetIntoAttraction(
                user,
                ticket,
                attraction,
                DateTime.Today);

        Assert.ThrowsException<InvalidVisitorConditionsException>(() =>
                {
                    _attractionControlService!.LeaveAttraction(
                            user.Nfc,
                            attractionId2);
                });
    }

    [TestMethod]
    public void GetVisitorIntoAttractionUpdatesAttractionVisitorCount()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        var userId = _userService!.AddUser(user);
        _attractionControlService!.BuyTicket(userId, DateTime.Today);
        var ticket = user.VisitorProfile!.Tickets.First();
        user.VisitorProfile!.BirthDate = DateTime.Today.AddYears(-20);

        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");
        _ = _attractionService!.AddAttraction(attraction);

        _attractionControlService.GetIntoAttraction(
                user,
                ticket,
                attraction,
                DateTime.Today);

        Assert.AreEqual(attraction.VisitorCount, 1u);
    }

    [TestMethod]
    public void RemoveVisitorFromAttractionUpdatesAttractionVisitorCount()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        var userId = _userService!.AddUser(user);
        _attractionControlService!.BuyTicket(userId, DateTime.Today);
        var ticket = user.VisitorProfile!.Tickets.First();
        user.VisitorProfile!.BirthDate = DateTime.Today.AddYears(-20);

        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");
        var attractionId = _attractionService!.AddAttraction(attraction);

        _attractionControlService!.GetIntoAttraction(
                user,
                ticket,
                attraction,
                DateTime.Today);

        _attractionControlService!.LeaveAttraction(user.Nfc, attractionId);

        Assert.AreEqual(attraction.VisitorCount, 0u);
    }

    [TestMethod]
    public void BuyGeneralTicketAddsToVisitorProfile()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        var userId = _userService!.AddUser(user);

        var date = DateTime.Today.Date;

        _attractionControlService!.BuyTicket(userId, date);

        Assert.IsTrue(user.VisitorProfile!.Tickets.Count == 1);
    }

    [TestMethod]
    public void NonVisitorShouldNotBuyTicket()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = false;
        var userId = _userService!.AddUser(user);
        var date = DateTime.Today.Date;

        Assert.ThrowsException<InvalidRoleException>(() =>
                _attractionControlService!.BuyTicket(userId, date));
    }

    [TestMethod]
    public void NonUserShouldNotBuyTicket()
    {
        var userId = Guid.NewGuid();
        var date = DateTime.Today.Date;

        Assert.ThrowsException<UserNotFoundException>(() =>
                _attractionControlService!.BuyTicket(userId, date));
    }

    [TestMethod]
    public void BuySpecialEventTicket()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        var userId = _userService!.AddUser(user);

        var date = DateTime.Today.AddHours(10);
        var specialEvent = new SpecialEvent("name", 10.0m, 10, date);

        _attractionControlService!.BuyTicket(userId, date, specialEvent);

        Assert.IsNotNull(user.VisitorProfile!.Tickets.FirstOrDefault()!.SpecialEvent);
    }

    [TestMethod]
    public void BuySpecialEventTicketDTO()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        var userId = _userService!.AddUser(user);

        var date = DateTime.Today.AddHours(10);
        var specialEvent = new SpecialEvent("name", 10.0m, 10, date);

        var specialEventId = _specialEventRepo!.Add(specialEvent);
        _specialEventRepo.SaveChanges();

        var request = new BuyTicketRequest(date, specialEventId);

        _attractionControlService!.BuyTicket(userId, request);

        Assert.IsNotNull(user.VisitorProfile!.Tickets.FirstOrDefault()!.SpecialEvent);
    }

    [TestMethod]
    public void CantBuySpecialEventTicketIfCapacityIsFull()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        var userId = _userService!.AddUser(user);

        var date = DateTime.Today.AddHours(10);
        var specialEvent = new SpecialEvent("name", 10.0m, 0, date);

        Assert.ThrowsException<CapacityFullException>(() =>
                _attractionControlService!.BuyTicket(userId, date, specialEvent));
    }

    [TestMethod]
    public void GetGeneralValidTicket()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        _ = _userService!.AddUser(user);

        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");
        _ = _attractionService!.AddAttraction(attraction);

        var ticket = new Ticket(DateTime.Today);
        user.VisitorProfile!.Tickets.Add(ticket);
        Assert.AreEqual(ticket,
                _attractionControlService!.GetValidTicketForAttraction(
                    user, attraction, DateTime.Today));
    }

    [TestMethod]
    public void InvalidDateForTicketThrows()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        _ = _userService!.AddUser(user);

        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");
        _ = _attractionService!.AddAttraction(attraction);

        var ticket = new Ticket(DateTime.Today);
        user.VisitorProfile!.Tickets.Add(ticket);
        Assert.ThrowsException<InvalidTicketException>(() =>
                _attractionControlService!.GetValidTicketForAttraction(
                    user,
                    attraction,
                    DateTime.Now.AddDays(-1)));
    }

    [TestMethod]
    public void SpecialEventTicketDoesntHaveTheAttraction()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        _ = _userService!.AddUser(user);

        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");
        _ = _attractionService!.AddAttraction(attraction);
        var specialEvent = new SpecialEvent("name", 10.0m, 10, DateTime.Today.AddHours(10));

        var ticket = new Ticket(DateTime.Today, specialEvent);
        user.VisitorProfile!.Tickets.Add(ticket);

        Assert.ThrowsException<InvalidTicketException>(() =>
                _attractionControlService!.GetValidTicketForAttraction(
                    user,
                    attraction,
                    DateTime.Today));
    }

    [TestMethod]
    public void SpecialEventTicketDoesntHaveRightDate()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        _ = _userService!.AddUser(user);

        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");
        _ = _attractionService!.AddAttraction(attraction);
        var specialEvent = new SpecialEvent("name", 10.0m, 10, DateTime.Today.AddHours(10));
        specialEvent.AddAttraction(attraction);

        var ticket = new Ticket(DateTime.Today.AddDays(-1), specialEvent);
        user.VisitorProfile!.Tickets.Add(ticket);
        _userRepo!.SaveChanges();

        Assert.ThrowsException<InvalidTicketException>(() =>
                _attractionControlService!.GetValidTicketForAttraction(
                    user,
                    attraction,
                    DateTime.Today));
    }

    [TestMethod]
    public void SpecialEventTicketHasRightDateButIsBeingUsedBeforeEvent()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        _ = _userService!.AddUser(user);

        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");
        _ = _attractionService!.AddAttraction(attraction);
        var specialEvent = new SpecialEvent("name", 10.0m, 10, DateTime.Today.AddHours(10));
        specialEvent.AddAttraction(attraction);

        var ticket = new Ticket(DateTime.Today, specialEvent);
        user.VisitorProfile!.Tickets.Add(ticket);
        _userRepo!.SaveChanges();

        Assert.ThrowsException<InvalidTicketException>(() =>
                _attractionControlService!.GetValidTicketForAttraction(
                    user,
                    attraction,
                    DateTime.Today));
    }

    [TestMethod]
    public void SpecialEventTicketHasRightDateButIsBeingUsedAfterEvent()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        _ = _userService!.AddUser(user);

        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");
        _ = _attractionService!.AddAttraction(attraction);
        var specialEvent = new SpecialEvent("name", 10.0m, 10, DateTime.Today.AddHours(10));
        specialEvent.AddAttraction(attraction);

        var ticket = new Ticket(DateTime.Today, specialEvent);
        user.VisitorProfile!.Tickets.Add(ticket);
        _userRepo!.SaveChanges();

        Assert.ThrowsException<InvalidTicketException>(() =>
                _attractionControlService!.GetValidTicketForAttraction(
                    user,
                    attraction,
                    DateTime.Today.AddHours(5)));
    }

    [TestMethod]
    public void EnterAttractionWithoutValidTicketThrows()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        _userService!.AddUser(user);

        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");
        var attractionId = _attractionService!.AddAttraction(attraction);
        Assert.ThrowsException<InvalidTicketException>(() =>
        {
            _attractionControlService!.GetIntoAttractionWithoutTicket(
                user.Nfc,
                attractionId,
                DateTime.Today);
        });
    }

    [TestMethod]
    public void EnterAttractionWithoutValidSpecialEventTicketThrows()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        var userId = _userService!.AddUser(user);
        user.VisitorProfile!.BirthDate = DateTime.Today.AddYears(-20);

        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");
        var attractionId = _attractionService!.AddAttraction(attraction);
        var specialEvent = new SpecialEvent("name", 10.0m, 10, DateTime.Today.AddHours(10));
        specialEvent.AddAttraction(attraction);
        var specialEventId = _specialEventRepo!.Add(specialEvent);
        _specialEventRepo!.SaveChanges();

        _attractionControlService!.BuyTicket(
                userId, new BuyTicketRequest(DateTime.Today, specialEventId));
        var ticket = user.VisitorProfile!.Tickets.First();

        var attraction2 = new Attraction(
            "Test2",
            AttractionType.InteractiveZone,
            8,
            16,
            "Test description.");
        var attractionId2 = _attractionService!.AddAttraction(attraction2);

        Assert.ThrowsException<InvalidTicketException>(() =>
        {
            _attractionControlService!.GetIntoAttractionWithTicket(
                ticket.QRCode,
                attractionId2,
                DateTime.Today.AddHours(10));
        });
    }

    [TestMethod]
    public void EnterAttractionAsAnInvalidUserThrows()
    {
        var userId = Guid.NewGuid();

        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");
        var attractionId = _attractionService!.AddAttraction(attraction);
        Assert.ThrowsException<UserNotFoundException>(() =>
        {
            _attractionControlService!.GetIntoAttractionWithoutTicket(
                userId,
                attractionId,
                DateTime.Today);
        });
    }

    [TestMethod]
    public void EnterIntoInvalidAttractionThrows()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        user.Nfc = Guid.NewGuid();
        _userService!.AddUser(user);

        var attractionId = Guid.NewGuid();
        Assert.ThrowsException<AttractionNotFoundException>(() =>
        {
            _attractionControlService!.GetIntoAttractionWithoutTicket(
                user.Nfc,
                attractionId,
                DateTime.Today);
        });
    }

    [TestMethod]
    public void EnteringAttractionWithoutRequiredAgeThrows()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        user.VisitorProfile!.BirthDate = DateTime.Today.AddYears(-5);
        var userId = _userService!.AddUser(user);

        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");
        var attractionId = _attractionService!.AddAttraction(attraction);
        var ticket = new Ticket(DateTime.Today);
        user.VisitorProfile.Tickets.Add(ticket);
        Assert.ThrowsException<InvalidVisitorConditionsException>(() =>
        {
            _attractionControlService!.GetIntoAttraction(
                user,
                ticket,
                attraction,
                DateTime.Today);
        });
    }

    [TestMethod]
    public void OutOfCapacityAttractionThrows()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        user.VisitorProfile!.BirthDate = DateTime.Today.AddYears(-20);
        var userId = _userService!.AddUser(user);

        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            0,
            "Test description.");
        var attractionId = _attractionService!.AddAttraction(attraction);

        var ticket = new Ticket(DateTime.Today);
        user.VisitorProfile.Tickets.Add(ticket);
        Assert.ThrowsException<CapacityFullException>(() =>
        {
            _attractionControlService!.GetIntoAttraction(
                user,
                ticket,
                attraction,
                DateTime.Today);
        });
    }

    [TestMethod]
    public void EnterAttractionWithActiveIncidentsThrows()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        var userId = _userService!.AddUser(user);
        _attractionControlService!.BuyTicket(userId, DateTime.Today);
        var ticket = user.VisitorProfile!.Tickets.First();
        user.VisitorProfile!.BirthDate = DateTime.Today.AddYears(-20);

        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");
        var attractionId = _attractionService!.AddAttraction(attraction);
        var incident = "fuera de servicio";
        _attractionService.AddIncident(attractionId, incident, DateTime.Today);

        Assert.ThrowsException<AttractionUnavailableException>(() =>
        {
            _attractionControlService!.GetIntoAttraction(
                user,
                ticket,
                attraction,
                DateTime.Today);
        });
    }

    [TestMethod]
    public void BuyTicketDTO_ReturnsGuidOfNewTicket()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        var userId = _userService!.AddUser(user);
        var request = new BuyTicketRequest(DateTime.Now);

        var response = _attractionControlService!.BuyTicket(userId, request);
        Assert.IsInstanceOfType(response, typeof(Guid));
    }

    [TestMethod]
    public void GetReportOfVistorBetweenTwoDaysReturn()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        user.Nfc = Guid.NewGuid();
        var userId = _userService!.AddUser(user);
        user.VisitorProfile!.BirthDate = DateTime.Today.AddYears(-20);
        _attractionControlService!.BuyTicket(userId, DateTime.Today);

        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");
        var attractionId = _attractionService!.AddAttraction(attraction);

        _attractionControlService!.GetIntoAttractionWithoutTicket(
            user.Nfc,
            attractionId,
            DateTime.Today);

        Assert.AreEqual(1, _attractionControlService.UseReportBetweenTwoDates(attractionId, DateTime.Today.AddDays(-1), DateTime.Today));
    }

    [TestMethod]
    public void GetReportOfVistorBetweenTwoDaysDoesNotReturnIfNotInDateSpan()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        user.Nfc = Guid.NewGuid();
        var userId = _userService!.AddUser(user);
        user.VisitorProfile!.BirthDate = DateTime.Today.AddYears(-20);
        _attractionControlService!.BuyTicket(userId, DateTime.Today);

        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");
        var attractionId = _attractionService!.AddAttraction(attraction);

        _attractionControlService!.GetIntoAttractionWithoutTicket(
            user.Nfc,
            attractionId,
            DateTime.Today);

        Assert.AreEqual(0, _attractionControlService.UseReportBetweenTwoDates(
            attractionId,
            DateTime.Today.AddDays(-2),
            DateTime.Today.AddDays(-1)));
    }

    [TestMethod]
    public void GetVisitorsFromAttractionWithNoVisitorsReturnsEmptyList()
    {
        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");
        var attractionId = _attractionService!.AddAttraction(attraction);

        var visitorIds = _attractionControlService!.GetVisitors(attractionId);
        Assert.AreEqual(visitorIds.Count(), 0);
    }

    [TestMethod]
    public void GetVisitorsFromInvalidAttractionThrows()
    {
        var attractionId = Guid.NewGuid();

        Assert.ThrowsException<AttractionNotFoundException>(() =>
            _attractionControlService!.GetVisitors(attractionId));
    }

    [TestMethod]
    public void GetVisitors_WhenAttractionHasVisitors_ReturnsCorrectVisitorIds()
    {
        var attraction = new Attraction(
            "Carrusel Mágico",
            AttractionType.Rollercoaster,
            3,
            20,
            "Un clásico para toda la familia.");
        var attractionId = _attractionService!.AddAttraction(attraction);

        var visitor = new User(
            "Juan",
            "Perez",
            "juan.perez@email.com",
            "password");
        visitor.IsVisitor = true;
        visitor.Nfc = Guid.NewGuid();
        visitor.VisitorProfile!.BirthDate = DateTime.Today.AddYears(-10);
        var visitorId = _userService!.AddUser(visitor);

        _attractionControlService!.BuyTicket(visitorId, DateTime.Today);
        _attractionControlService!.GetIntoAttractionWithoutTicket(
            visitor.Nfc,
            attractionId,
            DateTime.Today);

        var visitorsInAttraction = _attractionControlService!.GetVisitors(attractionId);

        Assert.AreEqual(visitorId, visitorsInAttraction.First().Id);
    }

    [TestMethod]
    public void EnterByTicketOrNotManagement_WhenByTicketIsTrue_CallsWithTicketMethod()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        var userId = _userService!.AddUser(user);
        user.VisitorProfile!.BirthDate = DateTime.Today.AddYears(-20);
        _attractionControlService!.BuyTicket(userId, DateTime.Today);
        var ticket = user.VisitorProfile!.Tickets.First();

        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");
        var attractionId = _attractionService!.AddAttraction(attraction);

        _attractionControlService.EnterByTicketOrNotManagement(
                ticket.QRCode,
                attractionId,
                DateTime.Today,
                true);

        Assert.IsNotNull(_entryRecordRepo!.Find(r =>
                    r.User!.Id == userId &&
                    r.Attraction!.Id == attractionId &&
                    r.DateTime == DateTime.Today));
    }

    [TestMethod]
    public void EnterByTicketOrNotManagement_WhenByTicketIsFalse_CallsWithoutTicketMethod()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        user.Nfc = Guid.NewGuid();
        var userId = _userService!.AddUser(user);
        user.VisitorProfile!.BirthDate = DateTime.Today.AddYears(-20);
        _attractionControlService!.BuyTicket(userId, DateTime.Today);

        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");
        var attractionId = _attractionService!.AddAttraction(attraction);

        _attractionControlService.EnterByTicketOrNotManagement(
            user.Nfc,
            attractionId,
            DateTime.Today,
            false);

        Assert.IsNotNull(_entryRecordRepo!.Find(r =>
            r.User!.Id == userId &&
            r.Attraction!.Id == attractionId));
    }

    [TestMethod]
    public void WhwnFromDateIsAfterToDate_ThrowsException()
    {
        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");
        var attractionId = _attractionService!.AddAttraction(attraction);

        Assert.ThrowsException<InvalidDateRangeException>(() =>
        {
            _attractionControlService!.UseReportBetweenTwoDates(
                attractionId,
                DateTime.Today,
                DateTime.Today.AddDays(-1));
        });
    }

    [TestMethod]
    public void GetUserTickets_OfNonUser_Throws()
    {
        Assert.ThrowsException<UserNotFoundException>(() =>
        {
            _attractionControlService!.GetUserTickets(Guid.NewGuid());
        });
    }

    [TestMethod]
    public void GetUserTickets_OfNonVisitor_Throws()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        var userId = _userService!.AddUser(user);

        Assert.ThrowsException<InvalidRoleException>(() =>
        {
            _attractionControlService!.GetUserTickets(userId);
        });
    }

    [TestMethod]
    public void GetUserTickets_ReturnsUserTickets()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        var userId = _userService!.AddUser(user);
        user.VisitorProfile!.BirthDate = DateTime.Today.AddYears(-20);
        _attractionControlService!.BuyTicket(userId, DateTime.Today);
        var ticket = user.VisitorProfile!.Tickets.First();

        var tickets = _attractionControlService!.GetUserTickets(userId);
        Assert.AreEqual(tickets.Count(), 1);
        Assert.AreEqual(tickets.First().QRCode, ticket.QRCode);
    }

    [TestMethod]
    public void GetUserTickets_ReturnsUserTickets_WithCorrectSpecialEvent()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        var userId = _userService!.AddUser(user);
        user.VisitorProfile!.BirthDate = DateTime.Today.AddYears(-20);

        var @event = new SpecialEvent("event", 5, 1, DateTime.Today);
        _ = _specialEventRepo!.Add(@event);

        _attractionControlService!.BuyTicket(userId, DateTime.Today, @event);

        var tickets = _attractionControlService!.GetUserTickets(userId);
        Assert.AreEqual(tickets.Count(), 1);
        Assert.AreEqual(tickets.First().EventName, @event.Name);
    }

    [TestMethod]
    public void GetVisitors_WhenVisitorExistsButIsNotInAnyAttraction_ReturnsEmptyList()
    {
        var attraction = new Attraction(
            "Test Attraction",
            AttractionType.Rollercoaster,
            8,
            16,
            "Description");
        var attractionId = _attractionService!.AddAttraction(attraction);
        var user = new User("Idle", "Visitor", "idle@gmail.com", "password");
        user.IsVisitor = true;
        _userService!.AddUser(user);

        var result = _attractionControlService!.GetVisitors(attractionId);
        Assert.AreEqual(0, result.Count());
    }
}
