using DataAccess;
using DataAccess.Repository;
using Domain;
using DTO.Request;
using DTO.Response;
using Exceptions;
using Microsoft.Data.Sqlite;
using Moq;
using Services;
using Services.Interfaces;
using ServicesTest.Context;

namespace ServicesTest;

[TestClass]
public class UserServiceTest
{
    private SqliteConnection _connection = null!;
    private SqlContext _context = null!;

    private IUserRepository? _userRepo;
    private IRewardRepository? _rewardRepo;
    private IAttractionEntryRecordRepository? _entryRecordRepo;
    private IAttractionRepository? _attractionRepo;
    private ISpecialEventRepository? _specialEventRepo;

    private ScoringService? _scoringService;
    private UserService? _userService;
    private AttractionService? _attractionService;
    private AttractionControlService? _attractionControlService;
    private Mock<IStrategyPluginLoader>? _mockPluginLoader;

    private readonly string _byComboName = "Segun combo";
    private readonly string _byAttractionTypeName = "Segun tipo de atraccion";

    [TestInitialize]
    public void Setup()
    {
        (_context, _connection) = SqlContextFactory.CreateMemoryContext();
        _context.Database.EnsureCreated();

        _userRepo = new UserRepository(_context);
        _rewardRepo = new RewardRepository(_context);
        _entryRecordRepo = new AttractionEntryRecordRepository(_context);
        _specialEventRepo = new SpecialEventRepository(_context);
        _attractionRepo = new AttractionRepository(_context);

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
        _attractionService = new AttractionService(_attractionRepo);
        _attractionControlService = new AttractionControlService(
            _userRepo,
            _entryRecordRepo,
            _attractionRepo,
            _specialEventRepo);

        Assert.IsNotNull(_userService);
        Assert.IsNotNull(_attractionService);
        Assert.IsNotNull(_attractionControlService);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
        _connection.Dispose();
    }

    [TestMethod]
    public void AddUser_ThrowsOnRepeatedEmail()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        _userService!.AddUser(user);
        var user2 = new User("name2", "lastName2", "email@gmail.com", "password2");
        Assert.ThrowsException<DuplicateUserException>(() => _userService!.AddUser(user2));
    }

    [TestMethod]
    public void AddUser_ShouldSetNfc()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        var newUserId = _userService!.AddUser(user);
        var foundUser = _userService.GetUserById(newUserId);
        Assert.AreNotEqual(foundUser!.Nfc, Guid.Empty);
    }

    [TestMethod]
    public void DeleteUser_ShouldNotBeRetrievableAfterDeleting()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        var newUserId = _userService!.AddUser(user);
        _userService!.DeleteUser(newUserId);
        Assert.ThrowsException<UserNotFoundException>(() => _userService.GetUserById(newUserId));
    }

    [TestMethod]
    public void DeleteUser_ShouldThrowWhenDeletingNonExistentUser()
    {
        var nonExistentId = Guid.NewGuid();
        Assert.ThrowsException<UserNotFoundException>(() => _userService!.DeleteUser(nonExistentId));
    }

    [TestMethod]
    public void GetUserById()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        var id = _userService!.AddUser(user);
        var retrievedUser = _userService.GetUserById(id);
        Assert.AreEqual(id, retrievedUser.Id);
    }

    [TestMethod]
    public void GetUserById_ShouldThrowForNonExistentId()
    {
        var nonExistentId = Guid.NewGuid();
        Assert.ThrowsException<UserNotFoundException>(() => _userService!.GetUserById(nonExistentId));
    }

    [TestMethod]
    public void GetUserResponseById()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        var id = _userService!.AddUser(user);
        var retrievedUser = _userService.GetUserResponseById(id);
        Assert.AreEqual(id, retrievedUser.Id);
    }

    [TestMethod]
    public void GetUserPersonalInfoById()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        var id = _userService!.AddUser(user);
        var retrievedUser = _userService.GetUserPersonalProfileResponseById(id);
        Assert.AreEqual("password", retrievedUser.Password);
        Assert.AreEqual("lastName", retrievedUser.LastName);
        Assert.AreEqual(false, retrievedUser.IsAdmin);
        Assert.AreEqual(false, retrievedUser.IsOperator);
        Assert.AreEqual(false, retrievedUser.IsVisitor);
        Assert.IsNull(retrievedUser.VisitorProfile);
    }

    [TestMethod]
    public void GetVisitorPersonalInfoById()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password") { IsVisitor = true };
        user.VisitorProfile!.BirthDate = DateTime.Today.AddYears(-20);
        var id = _userService!.AddUser(user);
        var retrievedUser = _userService.GetUserPersonalProfileResponseById(id);
        Assert.AreEqual(true, retrievedUser.IsVisitor);
        Assert.IsNotNull(retrievedUser.VisitorProfile);
    }

    [TestMethod]
    public void GetUsersResponse()
    {
        _userService!.AddUser(new User("name1", "lastName", "email1@gmail.com", "password"));
        _userService!.AddUser(new User("name2", "lastName", "email2@gmail.com", "password"));
        var retrievedUsers = _userService.GetUsersResponse();
        Assert.AreEqual(2, retrievedUsers.Count());
    }

    [TestMethod]
    public void GetUserByEmailPassword_ShouldThrowForNonExistentEmail()
    {
        Assert.ThrowsException<UnauthorizedException>(() => _userService!.GetUserByEmailPassword("fakeEmail", "fakePassword"));
    }

    [TestMethod]
    public void GetUserByEmailPassword_ShouldThrowForInvalidPassword()
    {
        var user = new User("firstName", "lastName", "email", "password");
        _userService!.AddUser(user);
        Assert.ThrowsException<UnauthorizedException>(() => _userService!.GetUserByEmailPassword("email", "incorrect"));
    }

    [TestMethod]
    public void GetUserByEmailPassword()
    {
        var user = new User("firstName", "lastName", "email", "password");
        var id = _userService!.AddUser(user);
        var foundUser = _userService!.GetUserByEmailPassword("email", "password");
        Assert.AreEqual(id, foundUser.Id);
    }

    [TestMethod]
    public void ModifyUser_ShouldBeUpdatedAfterModification()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        var id = _userService!.AddUser(user);
        var param = new ModifyUserRequest("newFirstName", "newLastName", "newPassword", null);
        _userService.Modify(id, param);
        var updatedUser = _userService.GetUserById(id);
        Assert.IsTrue(updatedUser.CheckPassword("newPassword"));
        Assert.AreEqual("newFirstName", updatedUser.FirstName);
        Assert.AreEqual("newLastName", updatedUser.LastName);
    }

    [TestMethod]
    public void UpdatePointsOfOneRecordForOneVisitor()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password") { IsVisitor = true };
        user.VisitorProfile!.BirthDate = DateTime.Today.AddYears(-20);
        var userId = _userService!.AddUser(user);
        var attraction = new Attraction("Test", AttractionType.Rollercoaster, 8, 16, "Test description.");
        var attractionId = _attractionService!.AddAttraction(attraction);
        _attractionControlService!.BuyTicket(userId, DateTime.Today);
        _attractionControlService!.GetIntoAttractionWithoutTicket(
                user.Nfc,
                attractionId,
                DateTime.Today);
        _userService!.UpdatePoints(DateTime.Today, _byAttractionTypeName);
        var updatedUser = _userService.GetUserById(userId);
        Assert.AreEqual(1, updatedUser.VisitorProfile!.DailyPoints);
    }

    [TestMethod]
    public void UpdatePointsOfOneRecordForOneVisitorUpdatesTotalPoints()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password") { IsVisitor = true };
        user.VisitorProfile!.BirthDate = DateTime.Today.AddYears(-20);
        var userId = _userService!.AddUser(user);
        var attraction = new Attraction("Test", AttractionType.Rollercoaster, 8, 16, "Test description.");
        var attractionId = _attractionService!.AddAttraction(attraction);
        _attractionControlService!.BuyTicket(userId, DateTime.Today);
        _attractionControlService!.GetIntoAttractionWithoutTicket(
                user.Nfc,
                attractionId,
                DateTime.Today);
        _userService!.UpdatePoints(DateTime.Today, _byAttractionTypeName);
        var updatedUser = _userService.GetUserById(userId);
        Assert.AreEqual(1u, updatedUser.VisitorProfile!.TotalPoints);
    }

    [TestMethod]
    public void UpdatePointsShouldMarkRecordsAsNoLongerPending()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password") { IsVisitor = true };
        user.VisitorProfile!.BirthDate = DateTime.Today.AddYears(-20);
        var userId = _userService!.AddUser(user);
        var attraction = new Attraction("Test", AttractionType.Rollercoaster, 8, 16, "Test description.");
        var attractionId = _attractionService!.AddAttraction(attraction);

        _attractionControlService!.BuyTicket(userId, DateTime.Today);
        _attractionControlService!.GetIntoAttractionWithoutTicket(
                user.Nfc,
                attractionId,
                DateTime.Today);

        _userService!.UpdatePoints(DateTime.Today, _byAttractionTypeName);

        var pendingRecords = _entryRecordRepo!.FindAll(r => r.PendingForRanking);

        Assert.IsFalse(pendingRecords.Any());
    }

    [TestMethod]
    public void UpdatePointsShouldUpdateRecords()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password") { IsVisitor = true };
        user.VisitorProfile!.BirthDate = DateTime.Today.AddYears(-20);
        var userId = _userService!.AddUser(user);
        var attraction = new Attraction("Test", AttractionType.Rollercoaster, 8, 16, "Test description.");
        var attractionId = _attractionService!.AddAttraction(attraction);

        _attractionControlService!.BuyTicket(userId, DateTime.Today);
        _attractionControlService!.GetIntoAttractionWithoutTicket(
                user.Nfc,
                attractionId,
                DateTime.Today);

        _userService!.UpdatePoints(DateTime.Today, _byAttractionTypeName);

        var record = _entryRecordRepo!.All().First();

        Assert.AreEqual(record.PointsAdded, user.VisitorProfile!.DailyPoints);
        Assert.AreEqual(record.StrategyUsed, _byAttractionTypeName);
    }

    [TestMethod]
    public void UpdatePointsShouldKeepPreviousPointsFromToday()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password") { IsVisitor = true };
        user.VisitorProfile!.BirthDate = DateTime.Today.AddYears(-20);
        var userId = _userService!.AddUser(user);
        var attraction1 = new Attraction("Test", AttractionType.Rollercoaster, 8, 16, "Test description.");
        var attractionId1 = _attractionService!.AddAttraction(attraction1);
        var attraction2 = new Attraction("Test 2", AttractionType.Simulator, 8, 16, "Test description.");
        var attractionId2 = _attractionService!.AddAttraction(attraction2);
        _attractionControlService!.BuyTicket(userId, DateTime.Today);
        _attractionControlService!.GetIntoAttractionWithoutTicket(
                user.Nfc,
                attractionId1,
                DateTime.Today);
        _userService!.UpdatePoints(DateTime.Today, _byAttractionTypeName);
        _attractionControlService!.LeaveAttraction(user.Nfc, attractionId1);
        _attractionControlService!.GetIntoAttractionWithoutTicket(
                user.Nfc,
                attractionId2,
                DateTime.Today);
        _userService!.UpdatePoints(DateTime.Today, _byAttractionTypeName);
        var updatedUser = _userService.GetUserById(userId);
        var expectedPoints = 1 + 2;
        Assert.AreEqual(expectedPoints, updatedUser.VisitorProfile!.DailyPoints);
    }

    [TestMethod]
    public void UpdatePointsShouldRemovePreviousPointsFromYesterday()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password") { IsVisitor = true };
        user.VisitorProfile!.BirthDate = DateTime.Today.AddYears(-20);
        var userId = _userService!.AddUser(user);
        var attraction1 = new Attraction("Test", AttractionType.Rollercoaster, 8, 16, "Test description.");
        var attractionId1 = _attractionService!.AddAttraction(attraction1);
        _attractionControlService!.BuyTicket(userId, DateTime.Today.AddDays(-1));
        _attractionControlService!.GetIntoAttractionWithoutTicket(
                user.Nfc,
                attractionId1,
                DateTime.Today.AddDays(-1));
        _userService!.UpdatePoints(DateTime.Today.AddDays(-1), _byAttractionTypeName);
        _attractionControlService!.LeaveAttraction(user.Nfc, attractionId1);
        _userService!.UpdatePoints(DateTime.Today, _byAttractionTypeName);
        var updatedUser = _userService.GetUserById(userId);
        var expectedPoints = 0;
        Assert.AreEqual(expectedPoints, updatedUser.VisitorProfile!.DailyPoints);
    }

    [TestMethod]
    public void GetPointRankingOfSomeActivityReturnsVisitorsSorted()
    {
        var user1 = new User("user", "1", "e1@m.com", "p") { IsVisitor = true };
        user1.VisitorProfile!.BirthDate = DateTime.Today.AddYears(-20);
        var user1Id = _userService!.AddUser(user1);
        var user2 = new User("user", "2", "e2@m.com", "p") { IsVisitor = true };
        user2.VisitorProfile!.BirthDate = DateTime.Today.AddYears(-20);
        var user2Id = _userService!.AddUser(user2);
        var attraction = new Attraction("Test", AttractionType.Show, 8, 16, "Test description.");
        var attractionId = _attractionService!.AddAttraction(attraction);
        _attractionControlService!.BuyTicket(user1Id, DateTime.Today);
        _attractionControlService!.BuyTicket(user2Id, DateTime.Today);
        _attractionControlService!.GetIntoAttractionWithoutTicket(
                user2.Nfc,
                attractionId,
                DateTime.Today);
        var ranking = _userService!.GetPointRanking(DateTime.Today, _byAttractionTypeName);
        Assert.AreEqual(1, ranking.Count());
        Assert.AreEqual(user2.Email, ranking.First().Email);
    }

    [TestMethod]
    public void GetPointRankingOf15VisitorsReturnsMaximumOf10()
    {
        for(var i = 0; i < 15; i++)
        {
            var user = new User($"name{i}", "lastName", $"email{i}@gmail.com", "p") { IsVisitor = true };
            user.Nfc = Guid.NewGuid();
            user.VisitorProfile!.BirthDate = DateTime.Today.AddYears(-20);
            var userId = _userService!.AddUser(user);
            _attractionControlService!.BuyTicket(userId, DateTime.Today);
            var attraction = new Attraction("Test", AttractionType.Show, 8, 16, "Test description.");
            var attractionId = _attractionService!.AddAttraction(attraction);
            _attractionControlService!.GetIntoAttractionWithoutTicket(
                user.Nfc,
                attractionId,
                DateTime.Today);
        }

        var ranking = _userService!.GetPointRanking(DateTime.Today, _byAttractionTypeName);
        Assert.AreEqual(10, ranking.Count());
    }

    [TestMethod]
    public void GetPointRanking_ReturnsCorrectFormat()
    {
        var ranking = _userService!.GetPointRanking(DateTime.Today, _byAttractionTypeName);
        Assert.IsInstanceOfType(ranking, typeof(IEnumerable<UserRankingResponse>));
    }

    [TestMethod]
    public void CreateVisitor_SetsFirstUserAsAdmin()
    {
        var request = new CreateVisitorRequest("name", "lastname", "mail@gmail.com", "password", DateTime.Now);
        var userId = _userService!.CreateVisitor(request, out var firstUser);
        Assert.IsTrue(firstUser);
        var user = _userService.GetUserById(userId);
        Assert.IsTrue(user.IsAdmin);
    }

    [TestMethod]
    public void GetUserResponseById_ForVisitor_ReturnsVisitorProfile()
    {
        var birthDate = DateTime.Today.AddYears(-25);
        var user = new User("name", "lastName", "visitor@email.com", "password")
        {
            IsVisitor = true
        };
        user.VisitorProfile!.BirthDate = birthDate;
        user.VisitorProfile!.Membership = MembershipLevel.Premium;

        var userId = _userService!.AddUser(user);

        var response = _userService.GetUserResponseById(userId);

        Assert.IsTrue(response.IsVisitor);
        Assert.IsNotNull(response.VisitorProfile);
        Assert.AreEqual(birthDate, response.VisitorProfile.BirthDate);
        Assert.AreEqual(MembershipLevel.Premium.ToString(), response.VisitorProfile.Membership);
    }

    [TestMethod]
    public void Modify_VisitorWithNullBirthDate_ThrowsInvalidVisitorConditionsException()
    {
        var user = new User("name", "lastName", "visitor@email.com", "password")
        {
            IsVisitor = true
        };
        var userId = _userService!.AddUser(user);

        var modifyRequest = new ModifyUserRequest(
            "newName",
            "newLastName",
            "newPassword",
            null);

        Assert.ThrowsException<InvalidVisitorConditionsException>(() =>
        {
            _userService.Modify(userId, modifyRequest);
        });
    }

    [TestMethod]
    public void Modify_VisitorWithValidBirthDate_UpdatesVisitorProfile()
    {
        var user = new User("name", "lastName", "visitor@email.com", "password")
        {
            IsVisitor = true
        };
        var userId = _userService!.AddUser(user);

        var newBirthDate = DateTime.Today.AddYears(-30);
        var modifyRequest = new ModifyUserRequest(
            "newName",
            "newLastName",
            "newPassword",
            newBirthDate);

        _userService.Modify(userId, modifyRequest);

        var updatedUser = _userService.GetUserById(userId);
        Assert.IsNotNull(updatedUser.VisitorProfile);
        Assert.AreEqual(newBirthDate, updatedUser.VisitorProfile.BirthDate);
    }

    [TestMethod]
    public void CreateUserAsAdmin_WithAdminRequest_CreatesAdminSuccessfully()
    {
        var request = new AdminCreateUserRequest(
            "Admin", "User", "admin@test.com", "password",
            IsVisitor: false, IsOperator: false, IsAdmin: true,
            DateOfBirth: null, MembrshipType: null);

        var newUserId = _userService!.CreateUserAsAdmin(request);
        var createdUser = _userService.GetUserById(newUserId);

        Assert.IsNotNull(createdUser);
        Assert.IsTrue(createdUser.IsAdmin);
        Assert.IsFalse(createdUser.IsVisitor);
    }

    [TestMethod]
    public void CreateUserAsAdmin_WithOperatorRequest_CreatesOperatorSuccessfully()
    {
        var request = new AdminCreateUserRequest(
            "Operator", "User", "operator@test.com", "password",
            IsVisitor: false, IsOperator: true, IsAdmin: false,
            DateOfBirth: null, MembrshipType: null);

        var newUserId = _userService!.CreateUserAsAdmin(request);
        var createdUser = _userService.GetUserById(newUserId);

        Assert.IsNotNull(createdUser);
        Assert.IsTrue(createdUser.IsOperator);
        Assert.IsFalse(createdUser.IsVisitor);
    }

    [TestMethod]
    public void CreateUserAsAdmin_WithValidVisitorRequest_CreatesVisitorSuccessfully()
    {
        var request = new AdminCreateUserRequest(
            "Visitor", "User", "visitor@test.com", "password",
            IsVisitor: true, IsOperator: false, IsAdmin: false,
            DateOfBirth: new DateTime(2000, 1, 1), MembrshipType: "Premium");

        var newUserId = _userService!.CreateUserAsAdmin(request);
        var createdUser = _userService.GetUserById(newUserId);

        Assert.IsNotNull(createdUser);
        Assert.IsTrue(createdUser.IsVisitor);
        Assert.AreEqual(new DateTime(2000, 1, 1), createdUser.VisitorProfile!.BirthDate);
        Assert.AreEqual(MembershipLevel.Premium, createdUser.VisitorProfile.Membership);
    }

    [TestMethod]
    public void CreateUserAsAdmin_VisitorWithNullMembership_DefaultsToStandard()
    {
        var request = new AdminCreateUserRequest(
            "Visitor", "Standard", "standard@test.com", "password",
            IsVisitor: true, IsOperator: false, IsAdmin: false,
            DateOfBirth: new DateTime(2000, 1, 1), MembrshipType: null);

        var newUserId = _userService!.CreateUserAsAdmin(request);
        var createdUser = _userService.GetUserById(newUserId);

        Assert.AreEqual(MembershipLevel.Standard, createdUser.VisitorProfile!.Membership);
    }

    [TestMethod]
    public void CreateUserAsAdmin_VisitorWithNullBirthDate_ThrowsNullBirthDateException()
    {
        var request = new AdminCreateUserRequest(
            "Visitor", "Error", "error1@test.com", "password",
            IsVisitor: true, IsOperator: false, IsAdmin: false,
            DateOfBirth: null, MembrshipType: "Standard");

        Assert.ThrowsException<NullBirthDateException>(() =>
        {
            _userService!.CreateUserAsAdmin(request);
        });
    }

    [TestMethod]
    public void CreateUserAsAdmin_VisitorWithInvalidMembership_ThrowsInvalidVisitorConditionsException()
    {
        var request = new AdminCreateUserRequest(
            "Visitor", "Error", "error2@test.com", "password",
            IsVisitor: true, IsOperator: false, IsAdmin: false,
            DateOfBirth: new DateTime(2000, 1, 1), MembrshipType: "InvalidMembershipType");

        Assert.ThrowsException<InvalidVisitorConditionsException>(() =>
        {
            _userService!.CreateUserAsAdmin(request);
        });
    }

    [TestMethod]
    public void GetUserPointRecords_WithoutRecords_ReturnsEmpty()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        var userId = _userService!.AddUser(user);

        Assert.IsFalse(_userService!.GetUserPointRecords(
                    userId,
                    DateTime.Today,
                    _byAttractionTypeName).Any());
    }

    [TestMethod]
    public void GetUserPointRecords_WithOneIncomeRecord_ReturnsOneRecord()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        var userId = _userService!.AddUser(user);

        var attraction = new Attraction("Test", AttractionType.Rollercoaster, 8, 16, "Test description.");
        var attractionId = _attractionService!.AddAttraction(attraction);

        var now = DateTime.Now;

        var entryRecord = new AttractionEntryRecord()
        {
            User = user,
            Attraction = attraction,
            DateTime = now,
            PendingForRanking = false,
            PointsAdded = 5,
            StrategyUsed = _byComboName,
        };

        _attractionControlService!.EntryRecords.Add(entryRecord);
        _attractionControlService!.EntryRecords.SaveChanges();

        var pointRecords = _userService!.GetUserPointRecords(
                    userId,
                    DateTime.Today,
                    _byAttractionTypeName);

        Assert.AreEqual(pointRecords.Count(), 1);
        Assert.IsInstanceOfType(pointRecords.First(), typeof(PointIncomeRecordResponse));

        var incomeRecord = (PointIncomeRecordResponse)pointRecords.First();
        Assert.AreEqual(incomeRecord.Time, now);
        Assert.AreEqual(incomeRecord.Points, 5);
        Assert.AreEqual(incomeRecord.AttractionId, attractionId);
        Assert.AreEqual(incomeRecord.AttractionName, attraction.Name);
        Assert.AreEqual(incomeRecord.SpecialEventId, null);
        Assert.AreEqual(incomeRecord.SpecialEventName, null);
        Assert.AreEqual(incomeRecord.ActiveStrategy, _byComboName);
    }

    [TestMethod]
    public void GetUserPointRecords_WithOneIncomeRecordOfAnotherUser_ReturnsEmpty()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        var userId = _userService!.AddUser(user);

        var user2 = new User("name", "lastName", "email2@gmail.com", "password");
        user2.IsVisitor = true;
        _ = _userService!.AddUser(user2);

        var attraction = new Attraction("Test", AttractionType.Rollercoaster, 8, 16, "Test description.");
        _ = _attractionService!.AddAttraction(attraction);

        var now = DateTime.Now;

        var entryRecord = new AttractionEntryRecord()
        {
            User = user2,
            Attraction = attraction,
            DateTime = now,
            PendingForRanking = false,
            PointsAdded = 5,
            StrategyUsed = _byComboName,
        };

        _attractionControlService!.EntryRecords.Add(entryRecord);
        _attractionControlService!.EntryRecords.SaveChanges();

        var pointRecords = _userService!.GetUserPointRecords(
                    userId,
                    DateTime.Today,
                    _byAttractionTypeName);

        Assert.IsFalse(pointRecords.Any());
    }

    [TestMethod]
    public void GetUserPointRecords_WithOneExpenseRecord_ReturnsOneRecord()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        var userId = _userService!.AddUser(user);

        var name = "reward";
        var description = "desc";
        var price = 10u;
        var stock = 5u;
        var reward = new Reward(name, description, price, stock);
        reward.Id = _rewardRepo!.Add(reward);
        _context.SaveChanges();

        var now = DateTime.Now;

        var purchaseRecord = new PurchaseRecord()
        {
            PurchaseTime = now,
            PurchasedReward = reward,
        };

        user.VisitorProfile!.PurchaseRecords.Add(purchaseRecord);
        _context.SaveChanges();

        var pointRecords = _userService!.GetUserPointRecords(
                    userId,
                    now,
                    _byAttractionTypeName);

        Assert.AreEqual(pointRecords.Count(), 1);
        Assert.IsInstanceOfType(pointRecords.First(), typeof(PointExpenseRecordResponse));

        var expenseRecord = (PointExpenseRecordResponse)pointRecords.First();
        Assert.AreEqual(expenseRecord.Time, now);
        Assert.AreEqual(expenseRecord.Points, -price);
        Assert.AreEqual(expenseRecord.RewardId, reward.Id);
        Assert.AreEqual(expenseRecord.RewardName, reward.Name);
    }

    [TestMethod]
    public void GetUserPointRecords_WithOneIncomeRecordAndOneExpenseRecord_ReturnsTwoRecordsInCorrectOrder()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        var userId = _userService!.AddUser(user);

        var attraction = new Attraction("Test", AttractionType.Rollercoaster, 8, 16, "Test description.");
        _ = _attractionService!.AddAttraction(attraction);

        var now = DateTime.Now;

        var entryRecord = new AttractionEntryRecord()
        {
            User = user,
            Attraction = attraction,
            DateTime = now.AddDays(1),
            PendingForRanking = false,
            PointsAdded = 5,
            StrategyUsed = _byComboName,
        };

        _attractionControlService!.EntryRecords.Add(entryRecord);
        _attractionControlService!.EntryRecords.SaveChanges();

        var name = "reward";
        var description = "desc";
        var price = 10u;
        var stock = 5u;
        var reward = new Reward(name, description, price, stock);
        reward.Id = _rewardRepo!.Add(reward);

        var purchaseRecord = new PurchaseRecord()
        {
            PurchaseTime = now,
            PurchasedReward = reward,
        };

        user.VisitorProfile!.PurchaseRecords.Add(purchaseRecord);

        var pointRecords = _userService!.GetUserPointRecords(
                    userId,
                    DateTime.Today,
                    _byAttractionTypeName);

        Assert.AreEqual(pointRecords.Count(), 2);
        Assert.IsInstanceOfType(pointRecords.ElementAt(0), typeof(PointExpenseRecordResponse));
        Assert.IsInstanceOfType(pointRecords.ElementAt(1), typeof(PointIncomeRecordResponse));
        Assert.AreEqual(pointRecords.ElementAt(0).Points, -price);
        Assert.AreEqual(pointRecords.ElementAt(1).Points, 5);
    }
}
